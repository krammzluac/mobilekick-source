// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3998 | Namespace: GooglePlayGames.Android | Type: AndroidClient
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.Android
{
public class AndroidClient : IPlayGamesClient
{
	// Fields
	private readonly object GameServicesLock; // 0x10
	private readonly object AuthStateLock; // 0x18
	private readonly PlayGamesClientConfiguration mConfiguration; // 0x20
	private AndroidTurnBasedMultiplayerClient mTurnBasedClient; // 0x50
	private IRealTimeMultiplayerClient mRealTimeClient; // 0x58
	private ISavedGameClient mSavedGameClient; // 0x60
	private IEventsClient mEventsClient; // 0x68
	private IVideoClient mVideoClient; // 0x70
	private AndroidTokenClient mTokenClient; // 0x78
	private Action<Invitation, bool> mInvitationDelegate; // 0x80
	private Player mUser; // 0x88
	private AndroidClient.AuthState mAuthState; // 0x90
	private AndroidJavaClass mGamesClass; // 0x98
	private static string TasksClassName; // 0x0
	private AndroidJavaObject mInvitationCallback; // 0xA0
	private readonly int mLeaderboardMaxResults; // 0xA8

	// Methods

	// RVA: 0x743BDC
	internal void .ctor(PlayGamesClientConfiguration configuration) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$.ctor @ 0x743BDC
		// // internal void .ctor(PlayGamesClientConfiguration configuration) { }
		//
		// long FUN_00743bdc(ulong param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   ulong uVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if ((param_1 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_01438a50;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar4 = FUN_00908a54();
		//     if ((uVar4 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_0144ba00;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar4 = FUN_00908a54();
		//       if ((uVar4 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_014287e0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar4 = FUN_00908a54();
		//         if ((uVar4 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar4 = FUN_00908a54();
		//           if ((uVar4 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_01437fb8;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar4 = FUN_00908a54();
		//             if ((uVar4 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_0143ab30;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar4 = FUN_00908a54();
		//               if ((uVar4 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 uVar4 = FUN_00908a54();
		//                 if ((uVar4 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar2,0);
		//                   uVar4 = FUN_00908a54();
		//                   if ((uVar4 & 1) == 0) {
		//                     uVar2 = *(undefined8 *)PTR_DAT_01451ff0;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar2,0);
		//                     uVar4 = FUN_00908a54();
		//                     if ((uVar4 & 1) == 0) {
		//                       uVar2 = *(undefined8 *)PTR_DAT_014578e8;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar4 = FUN_00908a54();
		//                       if ((uVar4 & 1) == 0) {
		//                         uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         uVar4 = FUN_00908a54();
		//                         if ((uVar4 & 1) == 0) {
		//                           uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar2,0);
		//                           uVar4 = FUN_00908a54();
		//                           if ((uVar4 & 1) == 0) {
		//                             uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             uVar4 = FUN_00908a54();
		//                             if ((uVar4 & 1) == 0) {
		//                               uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar2,0);
		//                               uVar4 = FUN_00908a54();
		//                               if ((uVar4 & 1) == 0) {
		//                                 uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar2,0);
		//                                 uVar4 = FUN_00908a54();
		//                                 if ((uVar4 & 1) == 0) {
		//                                   uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//                                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                     FUN_005013d0();
		//                                   }
		//                                   FUN_008f1c98(uVar2,0);
		//                                   uVar4 = FUN_00908a54();
		//                                   if ((uVar4 & 1) == 0) {
		//                                     uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar2,0);
		//                                     lVar8 = *unaff_x24;
		//                                     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                       FUN_005013d0(lVar8);
		//                                     }
		//                                     uVar4 = FUN_007ca538();
		//                                     if ((uVar4 & 1) == 0) {
		//                                       uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//                                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                         FUN_005013d0();
		//                                       }
		//                                       FUN_008f1c98(uVar2,0);
		//                                       lVar8 = *unaff_x24;
		//                                       if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                         FUN_005013d0(lVar8);
		//                                       }
		//                                       uVar4 = FUN_007ca538();
		//                                       lVar8 = *unaff_x24;
		//                                       if ((uVar4 & 1) == 0) {
		//                                         if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                            (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                           FUN_005013d0(lVar8);
		//                                         }
		//                                         lVar8 = FUN_007ca298();
		//                                         lVar1 = *unaff_x23;
		//                                         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                            (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                           FUN_005013d0(lVar1);
		//                                         }
		//                                         uVar4 = FUN_008f1d38(lVar8,0,0);
		//                                         if ((uVar4 & 1) == 0) {
		//                                           uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                           FUN_004e25e0();
		//                                           uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//                                           FUN_004e25e0(uVar2,0);
		//                                           FUN_004e26cc(uVar2,uVar7);
		//                                           FUN_004e2a50(uVar2,0,uVar7);
		//                                           uVar2 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2
		//                                                                ,0);
		//                                           uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8
		//                                                                     );
		//                                           FUN_009de5b8(uVar7,uVar2,0);
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_014442a0);
		//                                         }
		//                                         uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//                                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                           FUN_005013d0();
		//                                         }
		//                                         plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                                         plVar3 = (long *)FUN_005331c4(*(undefined8 *)
		//                                                                        PTR_DAT_01444778,2);
		//                                         if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051ea2c();
		//                                         }
		//                                         if ((unaff_x21 != (long *)0x0) &&
		//                                            (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                                           uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051e99c(uVar2,0,0);
		//                                         }
		//                                         if ((int)plVar3[3] == 0) {
		//                                           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051e99c(uVar2,0,0);
		//                                         }
		//                                         plVar3[4] = (long)unaff_x21;
		//                                         if ((lVar8 != 0) &&
		//                                            (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)
		//                                                                         (*plVar3 + 0x40)),
		//                                            lVar1 == 0)) {
		//                                           uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051e99c(uVar2,0,0);
		//                                         }
		//                                         if (*(uint *)(plVar3 + 3) < 2) {
		//                                           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051e99c(uVar2,0,0);
		//                                         }
		//                                         plVar3[5] = lVar8;
		//                                         if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051ea2c(0);
		//                                         }
		//                                         uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                                           (plVar5,plVar3,
		//                                                            *(undefined8 *)(*plVar5 + 0x740));
		//                                         plVar5 = (long *)FUN_005331c4(*(undefined8 *)
		//                                                                        PTR_DAT_0144ca88,1);
		//                                         lVar1 = *unaff_x24;
		//                                         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                            (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                           FUN_005013d0(lVar1);
		//                                         }
		//                                         lVar8 = FUN_007ca688(lVar8);
		//                                         if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051ea2c(0);
		//                                         }
		//                                         if ((lVar8 != 0) &&
		//                                            (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)
		//                                                                         (*plVar5 + 0x40)),
		//                                            lVar1 == 0)) {
		//                                           uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051e99c(uVar2,0,0);
		//                                         }
		//                                         if ((int)plVar5[3] == 0) {
		//                                           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051e99c(uVar2,0,0);
		//                                         }
		//                                         plVar5[4] = lVar8;
		//                                         plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//                                         lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                         if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                           FUN_004eafa0(lVar8);
		//                                         }
		//                                         if (plVar5 != (long *)0x0) {
		//                                           plVar3 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                                           if (plVar3 == (long *)0x0) {
		//                                             FUN_005555dc(&stack0x00000008,
		//                                                          *(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 007450d0 to 007450d3 has its CatchHandler @ 00745250 */
		//                                             uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007450d4 to 007450df has its CatchHandler @ 0074524c */
		//                     /* WARNING: Subroutine does not return */
		//                                             FUN_0051e99c(uVar2,0,0);
		//                                           }
		//                                           goto LAB_0074346c;
		//                                         }
		//                                       }
		//                                       else {
		//                                         if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                            (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                           FUN_005013d0(lVar8);
		//                                         }
		//                                         lVar8 = FUN_007ca264();
		//                                         lVar1 = *unaff_x23;
		//                                         uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//                                         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                            (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                           FUN_005013d0(lVar1);
		//                                         }
		//                                         plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                                         plVar3 = (long *)FUN_005331c4(*(undefined8 *)
		//                                                                        PTR_DAT_01444778,1);
		//                                         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051ea2c(0);
		//                                         }
		//                                         if (*(int *)(lVar8 + 0x18) == 0) {
		//                                           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051e99c(uVar2,0,0);
		//                                         }
		//                                         lVar8 = *(long *)(lVar8 + 0x20);
		//                                         if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051ea2c(0);
		//                                         }
		//                                         if ((lVar8 != 0) &&
		//                                            (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)
		//                                                                         (*plVar3 + 0x40)),
		//                                            lVar1 == 0)) {
		//                                           uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051e99c(uVar2,0,0);
		//                                         }
		//                                         if ((int)plVar3[3] == 0) {
		//                                           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051e99c(uVar2,0,0);
		//                                         }
		//                                         plVar3[4] = lVar8;
		//                                         if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051ea2c(0);
		//                                         }
		//                                         uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                                           (plVar5,plVar3,
		//                                                            *(undefined8 *)(*plVar5 + 0x740));
		//                                         lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051ea2c();
		//                                         }
		//                                         if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)
		//                                            ) {
		//                                           uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051e99c(uVar2,0,0);
		//                                         }
		//                                         if (*(int *)(lVar8 + 0x18) == 0) {
		//                                           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051e99c(uVar2,0,0);
		//                                         }
		//                                         *(long *)(lVar8 + 0x20) = unaff_x20;
		//                                         plVar5 = (long *)FUN_007ca114(uVar2,lVar8,0);
		//                                         lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                         if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                           FUN_004eafa0(lVar8);
		//                                         }
		//                                         if (plVar5 != (long *)0x0) {
		//                                           plVar3 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                                           if (plVar3 == (long *)0x0) {
		//                                             FUN_005555dc(&stack0x00000008,
		//                                                          *(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 00744e64 to 00744e67 has its CatchHandler @ 00745268 */
		//                                             uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00744e68 to 00744e73 has its CatchHandler @ 00745264 */
		//                     /* WARNING: Subroutine does not return */
		//                                             FUN_0051e99c(uVar2,0,0);
		//                                           }
		//                                           goto LAB_0074346c;
		//                                         }
		//                                       }
		//                                     }
		//                                     else {
		//                                       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                                         FUN_005013d0();
		//                                       }
		//                                       lVar8 = FUN_007ca264();
		//                                       lVar1 = *unaff_x23;
		//                                       uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//                                       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                         FUN_005013d0(lVar1);
		//                                       }
		//                                       plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                                       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,
		//                                                                     2);
		//                                       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051ea2c(0);
		//                                       }
		//                                       if (*(int *)(lVar8 + 0x18) == 0) {
		//                                         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       lVar1 = *(long *)(lVar8 + 0x20);
		//                                       if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051ea2c(0);
		//                                       }
		//                                       if ((lVar1 != 0) &&
		//                                          (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar3 + 0x40)
		//                                                               ), lVar6 == 0)) {
		//                                         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       if ((int)plVar3[3] == 0) {
		//                                         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       plVar3[4] = lVar1;
		//                                       if (*(uint *)(lVar8 + 0x18) < 2) {
		//                                         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       lVar8 = *(long *)(lVar8 + 0x28);
		//                                       if ((lVar8 != 0) &&
		//                                          (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar3 + 0x40)
		//                                                               ), lVar1 == 0)) {
		//                                         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       if (*(uint *)(plVar3 + 3) < 2) {
		//                                         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       plVar3[5] = lVar8;
		//                                       if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051ea2c(0);
		//                                       }
		//                                       uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                                         (plVar5,plVar3,
		//                                                          *(undefined8 *)(*plVar5 + 0x740));
		//                                       lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051ea2c();
		//                                       }
		//                                       if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0))
		//                                       {
		//                                         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       if (*(int *)(lVar8 + 0x18) == 0) {
		//                                         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       *(long *)(lVar8 + 0x20) = unaff_x20;
		//                                       plVar5 = (long *)FUN_007ca114(uVar2,lVar8,0);
		//                                       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                         FUN_004eafa0(lVar8);
		//                                       }
		//                                       if (plVar5 != (long *)0x0) {
		//                                         plVar3 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                                         if (plVar3 == (long *)0x0) {
		//                                           FUN_005555dc(&stack0x00000008,
		//                                                        *(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 00744c08 to 00744c0b has its CatchHandler @ 00745280 */
		//                                           uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00744c0c to 00744c17 has its CatchHandler @ 0074527c */
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051e99c(uVar2,0,0);
		//                                         }
		//                                         goto LAB_0074346c;
		//                                       }
		//                                     }
		//                                     plVar3 = (long *)0x0;
		//                                   }
		//                                   else {
		//                                     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)
		//                                                                          PTR_DAT_01455258);
		//                                     FUN_00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//                                   }
		//                                 }
		//                                 else {
		//                                   plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)
		//                                                                        PTR_DAT_014344c8);
		//                                   FUN_0078a310(plVar3,0);
		//                                 }
		//                               }
		//                               else {
		//                                 plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01449690)
		//                                 ;
		//                                 FUN_007cae90(plVar3,0);
		//                               }
		//                             }
		//                             else {
		//                               plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01434f00);
		//                               FUN_007c276c(plVar3,0);
		//                             }
		//                           }
		//                           else {
		//                             plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014233a8);
		//                             FUN_007cdd90(plVar3,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144d128);
		//                           FUN_007c364c(plVar3,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144a238);
		//                         FUN_0078a5f8(plVar3,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143e180);
		//                       FUN_0078a464(plVar3,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143ec20);
		//                     FUN_007ca044(plVar3,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01425768);
		//                   FUN_0078a850(plVar3,0);
		//                 }
		//               }
		//               else {
		//                 plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143e8c0);
		//                 FUN_007896d0(plVar3,0);
		//               }
		//             }
		//             else {
		//               plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01429ff0);
		//               FUN_007cdb58(plVar3,0);
		//             }
		//           }
		//           else {
		//             plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01459058);
		//             FUN_007c3260(plVar3,0);
		//           }
		//         }
		//         else {
		//           plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01438238);
		//           FUN_007cd930(plVar3,0);
		//         }
		//       }
		//       else {
		//         plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01445090);
		//         FUN_007c2ecc(plVar3,0);
		//       }
		//     }
		//     else {
		//       plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144bf00);
		//       FUN_007cd708(plVar3,0);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014524c8);
		//     FUN_007c2b10(plVar3,0);
		//   }
		// LAB_0074346c:
		//   lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar8);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar3,lVar8);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar8);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x743E54
	public void Authenticate(bool silent, Action<SignInStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$Authenticate @ 0x743E54
		// // public void Authenticate(bool silent, Action<SignInStatus> callback) { }
		//
		// long FUN_00743e54(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)thunk_FUN_0052cc84(**(undefined8 **)(param_1 + 0x90));
		//   FUN_007c2ecc(plVar3,0);
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar3,lVar4);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar4);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: -1
	private static Action<T> AsOnGameThreadCallback<T>(Action<T> callback) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: 0x744560
	private static void InvokeCallbackOnGameThread(Action callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$InvokeCallbackOnGameThread @ 0x744560
		// // private static void InvokeCallbackOnGameThread(Action callback) { }
		//
		// long FUN_00744560(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long unaff_x19;
		//   long *unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   lVar1 = FUN_007ca688();
		//   if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x23 + 0x40)), lVar2 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if ((int)unaff_x23[3] == 0) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x23[4] = lVar1;
		//   plVar4 = (long *)FUN_007ca114();
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     plVar5 = (long *)0x0;
		//   }
		//   else {
		//     plVar5 = (long *)FUN_0052cb94(plVar4,lVar1);
		//     if (plVar5 == (long *)0x0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar1);
		//                     /* try { // try from 00744620 to 00744623 has its CatchHandler @ 00745298 */
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00744624 to 0074462f has its CatchHandler @ 00745294 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//   }
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar5 == (long *)0x0) {
		//     lVar2 = 0;
		//   }
		//   else {
		//     lVar2 = FUN_0052cb94(plVar5,lVar1);
		//     if (lVar2 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar1);
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//   }
		//   return lVar2;
		// }
	}

	// RVA: -1
	private static void InvokeCallbackOnGameThread<T>(Action<T> callback, T data) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: -1
	private static Action<T1, T2> AsOnGameThreadCallback<T1, T2>(Action<T1, T2> toInvokeOnGameThread) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: -1
	private static void InvokeCallbackOnGameThread<T1, T2>(Action<T1, T2> callback, T1 t1, T2 t2) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: 0x74465C
	private void InitializeGameServices() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$InitializeGameServices @ 0x74465C
		// // private void InitializeGameServices() { }
		//
		// long FUN_0074465c(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   int in_w8;
		//   long lVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if (in_w8 == 0) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98();
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar3 = FUN_00908a54();
		//               if ((uVar3 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 lVar8 = *unaff_x24;
		//                 if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//                   FUN_005013d0(lVar8);
		//                 }
		//                 uVar3 = FUN_007ca538();
		//                 if ((uVar3 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar2,0);
		//                   lVar8 = *unaff_x24;
		//                   if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//                     FUN_005013d0(lVar8);
		//                   }
		//                   uVar3 = FUN_007ca538();
		//                   lVar8 = *unaff_x24;
		//                   if ((uVar3 & 1) == 0) {
		//                     if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                        (*(int *)(lVar8 + 0xd8) == 0)) {
		//                       FUN_005013d0(lVar8);
		//                     }
		//                     lVar8 = FUN_007ca298();
		//                     lVar1 = *unaff_x23;
		//                     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     uVar3 = FUN_008f1d38(lVar8,0,0);
		//                     if ((uVar3 & 1) == 0) {
		//                       uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       FUN_004e25e0();
		//                       uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//                       FUN_004e25e0(uVar2,0);
		//                       FUN_004e26cc(uVar2,uVar7);
		//                       FUN_004e2a50(uVar2,0,uVar7);
		//                       uVar2 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//                       uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//                       FUN_009de5b8(uVar7,uVar2,0);
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_014442a0);
		//                     }
		//                     uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                     plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                     if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051ea2c();
		//                     }
		//                     if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     if ((int)plVar4[3] == 0) {
		//                       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     plVar4[4] = (long)unaff_x21;
		//                     if ((lVar8 != 0) &&
		//                        (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//                       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     if (*(uint *)(plVar4 + 3) < 2) {
		//                       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     plVar4[5] = lVar8;
		//                     if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051ea2c(0);
		//                     }
		//                     uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                       (plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740));
		//                     plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                     lVar1 = *unaff_x24;
		//                     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     lVar8 = FUN_007ca688(lVar8);
		//                     if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051ea2c(0);
		//                     }
		//                     if ((lVar8 != 0) &&
		//                        (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//                       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     if ((int)plVar5[3] == 0) {
		//                       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     plVar5[4] = lVar8;
		//                     plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//                     lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                     if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                       FUN_004eafa0(lVar8);
		//                     }
		//                     if (plVar5 != (long *)0x0) {
		//                       plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 007450d0 to 007450d3 has its CatchHandler @ 00745250 */
		//                         uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007450d4 to 007450df has its CatchHandler @ 0074524c */
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       goto LAB_0074346c;
		//                     }
		//                   }
		//                   else {
		//                     if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                        (*(int *)(lVar8 + 0xd8) == 0)) {
		//                       FUN_005013d0(lVar8);
		//                     }
		//                     lVar8 = FUN_007ca264();
		//                     lVar1 = *unaff_x23;
		//                     uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//                     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                     plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051ea2c(0);
		//                     }
		//                     if (*(int *)(lVar8 + 0x18) == 0) {
		//                       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     lVar8 = *(long *)(lVar8 + 0x20);
		//                     if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051ea2c(0);
		//                     }
		//                     if ((lVar8 != 0) &&
		//                        (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//                       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     if ((int)plVar4[3] == 0) {
		//                       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     plVar4[4] = lVar8;
		//                     if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051ea2c(0);
		//                     }
		//                     uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                       (plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740));
		//                     lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051ea2c();
		//                     }
		//                     if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     if (*(int *)(lVar8 + 0x18) == 0) {
		//                       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     *(long *)(lVar8 + 0x20) = unaff_x20;
		//                     plVar5 = (long *)FUN_007ca114(uVar2,lVar8,0);
		//                     lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                     if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                       FUN_004eafa0(lVar8);
		//                     }
		//                     if (plVar5 != (long *)0x0) {
		//                       plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 00744e64 to 00744e67 has its CatchHandler @ 00745268 */
		//                         uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00744e68 to 00744e73 has its CatchHandler @ 00745264 */
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       goto LAB_0074346c;
		//                     }
		//                   }
		//                 }
		//                 else {
		//                   if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   lVar8 = FUN_007ca264();
		//                   lVar1 = *unaff_x23;
		//                   uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//                   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//                     FUN_005013d0(lVar1);
		//                   }
		//                   plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                   if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051ea2c(0);
		//                   }
		//                   if (*(int *)(lVar8 + 0x18) == 0) {
		//                     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar2,0,0);
		//                   }
		//                   lVar1 = *(long *)(lVar8 + 0x20);
		//                   if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051ea2c(0);
		//                   }
		//                   if ((lVar1 != 0) &&
		//                      (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0)) {
		//                     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar2,0,0);
		//                   }
		//                   if ((int)plVar4[3] == 0) {
		//                     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar2,0,0);
		//                   }
		//                   plVar4[4] = lVar1;
		//                   if (*(uint *)(lVar8 + 0x18) < 2) {
		//                     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar2,0,0);
		//                   }
		//                   lVar8 = *(long *)(lVar8 + 0x28);
		//                   if ((lVar8 != 0) &&
		//                      (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//                     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar2,0,0);
		//                   }
		//                   if (*(uint *)(plVar4 + 3) < 2) {
		//                     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar2,0,0);
		//                   }
		//                   plVar4[5] = lVar8;
		//                   if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051ea2c(0);
		//                   }
		//                   uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                     (plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740));
		//                   lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                   if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051ea2c();
		//                   }
		//                   if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar2,0,0);
		//                   }
		//                   if (*(int *)(lVar8 + 0x18) == 0) {
		//                     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar2,0,0);
		//                   }
		//                   *(long *)(lVar8 + 0x20) = unaff_x20;
		//                   plVar5 = (long *)FUN_007ca114(uVar2,lVar8,0);
		//                   lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                   if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar8);
		//                   }
		//                   if (plVar5 != (long *)0x0) {
		//                     plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                     if (plVar4 == (long *)0x0) {
		//                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 00744c08 to 00744c0b has its CatchHandler @ 00745280 */
		//                       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00744c0c to 00744c17 has its CatchHandler @ 0074527c */
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     goto LAB_0074346c;
		//                   }
		//                 }
		//                 plVar4 = (long *)0x0;
		//               }
		//               else {
		//                 plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01455258);
		//                 FUN_00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014344c8);
		//               FUN_0078a310(plVar4,0);
		//             }
		//           }
		//           else {
		//             plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01449690);
		//             FUN_007cae90(plVar4,0);
		//           }
		//         }
		//         else {
		//           plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01434f00);
		//           FUN_007c276c(plVar4,0);
		//         }
		//       }
		//       else {
		//         plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014233a8);
		//         FUN_007cdd90(plVar4,0);
		//       }
		//     }
		//     else {
		//       plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144d128);
		//       FUN_007c364c(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144a238);
		//     FUN_0078a5f8(plVar4,0);
		//   }
		// LAB_0074346c:
		//   lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar8);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar4,lVar8);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar8);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x7440C8
	private void InitializeTokenClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$InitializeTokenClient @ 0x7440C8
		// // private void InitializeTokenClient() { }
		//
		// long FUN_007440c8(undefined8 *param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)thunk_FUN_0052cc84(*param_1);
		//   FUN_0078a720(plVar3,0);
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar3,lVar4);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar4);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x744694
	public string GetUserEmail() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetUserEmail @ 0x744694
		// // public string GetUserEmail() { }
		//
		// long FUN_00744694(long *param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_0078a5f8(param_1,0);
		//   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar3);
		//   }
		//   if (param_1 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(param_1,lVar3);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*param_1 + 0x40),lVar3);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x7447E0
	public string GetIdToken() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetIdToken @ 0x7447E0
		// // public string GetIdToken() { }
		//
		// long FUN_007447e0(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   int in_w8;
		//   long lVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if (in_w8 == 0) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98();
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           lVar8 = *unaff_x24;
		//           if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar8);
		//           }
		//           uVar3 = FUN_007ca538();
		//           if ((uVar3 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             lVar8 = *unaff_x24;
		//             if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar8);
		//             }
		//             uVar3 = FUN_007ca538();
		//             lVar8 = *unaff_x24;
		//             if ((uVar3 & 1) == 0) {
		//               if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//                 FUN_005013d0(lVar8);
		//               }
		//               lVar8 = FUN_007ca298();
		//               lVar1 = *unaff_x23;
		//               if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//                 FUN_005013d0(lVar1);
		//               }
		//               uVar3 = FUN_008f1d38(lVar8,0,0);
		//               if ((uVar3 & 1) == 0) {
		//                 uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                 FUN_004e25e0();
		//                 uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//                 FUN_004e25e0(uVar2,0);
		//                 FUN_004e26cc(uVar2,uVar7);
		//                 FUN_004e2a50(uVar2,0,uVar7);
		//                 uVar2 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//                 uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//                 FUN_009de5b8(uVar7,uVar2,0);
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_014442a0);
		//               }
		//               uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//               plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//               if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c();
		//               }
		//               if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                 uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               if ((int)plVar4[3] == 0) {
		//                 uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               plVar4[4] = (long)unaff_x21;
		//               if ((lVar8 != 0) &&
		//                  (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//                 uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               if (*(uint *)(plVar4 + 3) < 2) {
		//                 uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               plVar4[5] = lVar8;
		//               if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               uVar2 = (**(code **)(*plVar5 + 0x738))(plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740))
		//               ;
		//               plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//               lVar1 = *unaff_x24;
		//               if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//                 FUN_005013d0(lVar1);
		//               }
		//               lVar8 = FUN_007ca688(lVar8);
		//               if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               if ((lVar8 != 0) &&
		//                  (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//                 uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               if ((int)plVar5[3] == 0) {
		//                 uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               plVar5[4] = lVar8;
		//               plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//               lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//               if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar8);
		//               }
		//               if (plVar5 != (long *)0x0) {
		//                 plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                 if (plVar4 == (long *)0x0) {
		//                   FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 007450d0 to 007450d3 has its CatchHandler @ 00745250 */
		//                   uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007450d4 to 007450df has its CatchHandler @ 0074524c */
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051e99c(uVar2,0,0);
		//                 }
		//                 goto LAB_0074346c;
		//               }
		//             }
		//             else {
		//               if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//                 FUN_005013d0(lVar8);
		//               }
		//               lVar8 = FUN_007ca264();
		//               lVar1 = *unaff_x23;
		//               uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//               if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//                 FUN_005013d0(lVar1);
		//               }
		//               plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//               plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//               if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               if (*(int *)(lVar8 + 0x18) == 0) {
		//                 uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               lVar8 = *(long *)(lVar8 + 0x20);
		//               if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               if ((lVar8 != 0) &&
		//                  (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//                 uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               if ((int)plVar4[3] == 0) {
		//                 uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               plVar4[4] = lVar8;
		//               if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               uVar2 = (**(code **)(*plVar5 + 0x738))(plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740))
		//               ;
		//               lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//               if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c();
		//               }
		//               if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                 uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               if (*(int *)(lVar8 + 0x18) == 0) {
		//                 uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               *(long *)(lVar8 + 0x20) = unaff_x20;
		//               plVar5 = (long *)FUN_007ca114(uVar2,lVar8,0);
		//               lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//               if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar8);
		//               }
		//               if (plVar5 != (long *)0x0) {
		//                 plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                 if (plVar4 == (long *)0x0) {
		//                   FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 00744e64 to 00744e67 has its CatchHandler @ 00745268 */
		//                   uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00744e68 to 00744e73 has its CatchHandler @ 00745264 */
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051e99c(uVar2,0,0);
		//                 }
		//                 goto LAB_0074346c;
		//               }
		//             }
		//           }
		//           else {
		//             if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             lVar8 = FUN_007ca264();
		//             lVar1 = *unaff_x23;
		//             uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar1);
		//             }
		//             plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//             if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar8 + 0x18) == 0) {
		//               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             lVar1 = *(long *)(lVar8 + 0x20);
		//             if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if ((lVar1 != 0) &&
		//                (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0)) {
		//               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             if ((int)plVar4[3] == 0) {
		//               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             plVar4[4] = lVar1;
		//             if (*(uint *)(lVar8 + 0x18) < 2) {
		//               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             lVar8 = *(long *)(lVar8 + 0x28);
		//             if ((lVar8 != 0) &&
		//                (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             if (*(uint *)(plVar4 + 3) < 2) {
		//               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             plVar4[5] = lVar8;
		//             if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             uVar2 = (**(code **)(*plVar5 + 0x738))(plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740));
		//             lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//             if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c();
		//             }
		//             if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             if (*(int *)(lVar8 + 0x18) == 0) {
		//               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             *(long *)(lVar8 + 0x20) = unaff_x20;
		//             plVar5 = (long *)FUN_007ca114(uVar2,lVar8,0);
		//             lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//             if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar8);
		//             }
		//             if (plVar5 != (long *)0x0) {
		//               plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//               if (plVar4 == (long *)0x0) {
		//                 FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 00744c08 to 00744c0b has its CatchHandler @ 00745280 */
		//                 uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00744c0c to 00744c17 has its CatchHandler @ 0074527c */
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               goto LAB_0074346c;
		//             }
		//           }
		//           plVar4 = (long *)0x0;
		//         }
		//         else {
		//           plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01455258);
		//           FUN_00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//         }
		//       }
		//       else {
		//         plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014344c8);
		//         FUN_0078a310(plVar4,0);
		//       }
		//     }
		//     else {
		//       plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01449690);
		//       FUN_007cae90(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01434f00);
		//     FUN_007c276c(plVar4,0);
		//   }
		// LAB_0074346c:
		//   lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar8);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar4,lVar8);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar8);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x74488C
	public string GetServerAuthCode() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetServerAuthCode @ 0x74488C
		// // public string GetServerAuthCode() { }
		//
		// long FUN_0074488c(void)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   undefined8 uVar8;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar8 = *(undefined8 *)PTR_DAT_0144f9d0;
		//   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar8,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar8 = *(undefined8 *)PTR_DAT_01457c58;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar8 = *(undefined8 *)PTR_DAT_0143ae30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar8,0);
		//       lVar7 = *unaff_x24;
		//       if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar7);
		//       }
		//       uVar2 = FUN_007ca538();
		//       if ((uVar2 & 1) == 0) {
		//         uVar8 = *(undefined8 *)PTR_DAT_01454a30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar8,0);
		//         lVar7 = *unaff_x24;
		//         if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar7);
		//         }
		//         uVar2 = FUN_007ca538();
		//         lVar7 = *unaff_x24;
		//         if ((uVar2 & 1) == 0) {
		//           if (((*(ushort *)(lVar7 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar7);
		//           }
		//           lVar7 = FUN_007ca298();
		//           lVar1 = *unaff_x23;
		//           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar1);
		//           }
		//           uVar2 = FUN_008f1d38(lVar7,0,0);
		//           if ((uVar2 & 1) == 0) {
		//             uVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//             FUN_004e25e0();
		//             uVar6 = (**(code **)(*unaff_x21 + 0x198))();
		//             FUN_004e25e0(uVar8,0);
		//             FUN_004e26cc(uVar8,uVar6);
		//             FUN_004e2a50(uVar8,0,uVar6);
		//             uVar8 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar8,0);
		//             uVar6 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//             FUN_009de5b8(uVar6,uVar8,0);
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar6,0,*(undefined8 *)PTR_DAT_014442a0);
		//           }
		//           uVar8 = *(undefined8 *)PTR_DAT_01430df8;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           plVar4 = (long *)FUN_008f1c98(uVar8,0);
		//           plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//           if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//             uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           if ((int)plVar3[3] == 0) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           plVar3[4] = (long)unaff_x21;
		//           if ((lVar7 != 0) &&
		//              (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//             uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           if (*(uint *)(plVar3 + 3) < 2) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           plVar3[5] = lVar7;
		//           if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar8 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar3,*(undefined8 *)(*plVar4 + 0x740));
		//           plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//           lVar1 = *unaff_x24;
		//           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar1);
		//           }
		//           lVar7 = FUN_007ca688(lVar7);
		//           if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if ((lVar7 != 0) &&
		//              (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//             uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           if ((int)plVar4[3] == 0) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           plVar4[4] = lVar7;
		//           plVar4 = (long *)FUN_007ca114(uVar8,plVar4,0);
		//           lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//           if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//             FUN_004eafa0(lVar7);
		//           }
		//           if (plVar4 != (long *)0x0) {
		//             plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//             if (plVar3 == (long *)0x0) {
		//               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//                     /* try { // try from 007450d0 to 007450d3 has its CatchHandler @ 00745250 */
		//               uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007450d4 to 007450df has its CatchHandler @ 0074524c */
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar8,0,0);
		//             }
		//             goto LAB_0074346c;
		//           }
		//         }
		//         else {
		//           if (((*(ushort *)(lVar7 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar7);
		//           }
		//           lVar7 = FUN_007ca264();
		//           lVar1 = *unaff_x23;
		//           uVar8 = *(undefined8 *)PTR_DAT_01460398;
		//           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar1);
		//           }
		//           plVar4 = (long *)FUN_008f1c98(uVar8,0);
		//           plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar7 + 0x18) == 0) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           lVar7 = *(long *)(lVar7 + 0x20);
		//           if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if ((lVar7 != 0) &&
		//              (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//             uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           if ((int)plVar3[3] == 0) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           plVar3[4] = lVar7;
		//           if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar8 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar3,*(undefined8 *)(*plVar4 + 0x740));
		//           lVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//             uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           if (*(int *)(lVar7 + 0x18) == 0) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           *(long *)(lVar7 + 0x20) = unaff_x20;
		//           plVar4 = (long *)FUN_007ca114(uVar8,lVar7,0);
		//           lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//           if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//             FUN_004eafa0(lVar7);
		//           }
		//           if (plVar4 != (long *)0x0) {
		//             plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//             if (plVar3 == (long *)0x0) {
		//               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//                     /* try { // try from 00744e64 to 00744e67 has its CatchHandler @ 00745268 */
		//               uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00744e68 to 00744e73 has its CatchHandler @ 00745264 */
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar8,0,0);
		//             }
		//             goto LAB_0074346c;
		//           }
		//         }
		//       }
		//       else {
		//         if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar7 = FUN_007ca264();
		//         lVar1 = *unaff_x23;
		//         uVar8 = *(undefined8 *)PTR_DAT_0143eba0;
		//         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar1);
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar8,0);
		//         plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar7 + 0x18) == 0) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         lVar1 = *(long *)(lVar7 + 0x20);
		//         if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar1 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar3 + 0x40)), lVar5 == 0)) {
		//           uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if ((int)plVar3[3] == 0) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         plVar3[4] = lVar1;
		//         if (*(uint *)(lVar7 + 0x18) < 2) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         lVar7 = *(long *)(lVar7 + 0x28);
		//         if ((lVar7 != 0) &&
		//            (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//           uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if (*(uint *)(plVar3 + 3) < 2) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         plVar3[5] = lVar7;
		//         if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar8 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar3,*(undefined8 *)(*plVar4 + 0x740));
		//         lVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//           uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if (*(int *)(lVar7 + 0x18) == 0) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         *(long *)(lVar7 + 0x20) = unaff_x20;
		//         plVar4 = (long *)FUN_007ca114(uVar8,lVar7,0);
		//         lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar7);
		//         }
		//         if (plVar4 != (long *)0x0) {
		//           plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//           if (plVar3 == (long *)0x0) {
		//             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//                     /* try { // try from 00744c08 to 00744c0b has its CatchHandler @ 00745280 */
		//             uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00744c0c to 00744c17 has its CatchHandler @ 0074527c */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           goto LAB_0074346c;
		//         }
		//       }
		//       plVar3 = (long *)0x0;
		//     }
		//     else {
		//       plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01455258);
		//       FUN_00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014344c8);
		//     FUN_0078a310(plVar3,0);
		//   }
		// LAB_0074346c:
		//   lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar7);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar3,lVar7);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar7);
		//       uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x744938
	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetAnotherServerAuthCode @ 0x744938
		// // public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) { }
		//
		// long FUN_00744938(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)thunk_FUN_0052cc84(**(undefined8 **)(param_1 + 600));
		//   FUN_00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar3,lVar4);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar4);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x744740
	public bool IsAuthenticated() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$IsAuthenticated @ 0x744740
		// // public bool IsAuthenticated() { }
		//
		// void FUN_00744740(void)
		//
		// {
		//   FUN_0093b0a4();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0x7449E4
	public void LoadFriends(Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$LoadFriends @ 0x7449E4
		// // public void LoadFriends(Action<bool> callback) { }
		//
		// long FUN_007449e4(long param_1)
		//
		// {
		//   long *plVar1;
		//   long *plVar2;
		//   long lVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 uVar5;
		//   long *unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   lVar4 = *unaff_x23;
		//   uVar5 = *(undefined8 *)PTR_DAT_0143eba0;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar4);
		//   }
		//   plVar1 = (long *)FUN_008f1c98(uVar5,0);
		//   plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//   if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(param_1 + 0x18) == 0) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   lVar4 = *(long *)(param_1 + 0x20);
		//   if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar4 != 0) && (lVar3 = FUN_0052cb94(lVar4,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) {
		//     uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if ((int)plVar2[3] == 0) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   plVar2[4] = lVar4;
		//   if (*(uint *)(param_1 + 0x18) < 2) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   lVar4 = *(long *)(param_1 + 0x28);
		//   if ((lVar4 != 0) && (lVar3 = FUN_0052cb94(lVar4,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) {
		//     uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(uint *)(plVar2 + 3) < 2) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   plVar2[5] = lVar4;
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = (**(code **)(*plVar1 + 0x738))(plVar1,plVar2,*(undefined8 *)(*plVar1 + 0x740));
		//   lVar4 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar3 = FUN_0052cb94(), lVar3 == 0)) {
		//     uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(int *)(lVar4 + 0x18) == 0) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   *(long *)(lVar4 + 0x20) = unaff_x20;
		//   plVar1 = (long *)FUN_007ca114(uVar5,lVar4,0);
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar1 == (long *)0x0) {
		//     plVar2 = (long *)0x0;
		//   }
		//   else {
		//     plVar2 = (long *)FUN_0052cb94(plVar1,lVar4);
		//     if (plVar2 == (long *)0x0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40),lVar4);
		//                     /* try { // try from 00744c08 to 00744c0b has its CatchHandler @ 00745280 */
		//       uVar5 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00744c0c to 00744c17 has its CatchHandler @ 0074527c */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//   }
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar2 == (long *)0x0) {
		//     lVar3 = 0;
		//   }
		//   else {
		//     lVar3 = FUN_0052cb94(plVar2,lVar4);
		//     if (lVar3 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar4);
		//       uVar5 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//   }
		//   return lVar3;
		// }
	}

	// RVA: 0x744AD8
	public IUserProfile[] GetFriends() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetFriends @ 0x744AD8
		// // public IUserProfile[] GetFriends() { }
		//
		// long FUN_00744ad8(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   undefined8 unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   lVar1 = FUN_0052cb94();
		//   if (lVar1 == 0) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(unaff_x22 + 0x18) < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   *(undefined8 *)(unaff_x22 + 0x28) = unaff_x23;
		//   if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = (**(code **)(*unaff_x21 + 0x738))();
		//   lVar1 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar3 = FUN_0052cb94(), lVar3 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(int *)(lVar1 + 0x18) == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   *(long *)(lVar1 + 0x20) = unaff_x20;
		//   plVar4 = (long *)FUN_007ca114(uVar2,lVar1,0);
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     plVar5 = (long *)0x0;
		//   }
		//   else {
		//     plVar5 = (long *)FUN_0052cb94(plVar4,lVar1);
		//     if (plVar5 == (long *)0x0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar1);
		//                     /* try { // try from 00744c08 to 00744c0b has its CatchHandler @ 00745280 */
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00744c0c to 00744c17 has its CatchHandler @ 0074527c */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar5 == (long *)0x0) {
		//     lVar3 = 0;
		//   }
		//   else {
		//     lVar3 = FUN_0052cb94(plVar5,lVar1);
		//     if (lVar3 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar1);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar3;
		// }
	}

	// RVA: 0x744B24
	public void SignOut() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$SignOut @ 0x744B24
		// // public void SignOut() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x744B2C
	public void SignOut(Action uiCallback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$SignOut @ 0x744B2C
		// // public void SignOut(Action uiCallback) { }
		//
		// long FUN_00744b2c(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long lVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   uVar1 = (**(code **)(param_1 + 0x738))();
		//   lVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar3 = FUN_0052cb94(), lVar3 == 0)) {
		//     uVar1 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   if (*(int *)(lVar2 + 0x18) == 0) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   *(long *)(lVar2 + 0x20) = unaff_x20;
		//   plVar4 = (long *)FUN_007ca114(uVar1,lVar2,0);
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     plVar5 = (long *)0x0;
		//   }
		//   else {
		//     plVar5 = (long *)FUN_0052cb94(plVar4,lVar2);
		//     if (plVar5 == (long *)0x0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar2);
		//                     /* try { // try from 00744c08 to 00744c0b has its CatchHandler @ 00745280 */
		//       uVar1 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00744c0c to 00744c17 has its CatchHandler @ 0074527c */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//   }
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar5 == (long *)0x0) {
		//     lVar3 = 0;
		//   }
		//   else {
		//     lVar3 = FUN_0052cb94(plVar5,lVar2);
		//     if (lVar3 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar2);
		//       uVar1 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//   }
		//   return lVar3;
		// }
	}

	// RVA: 0x745118
	public string GetUserId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetUserId @ 0x745118
		// // public string GetUserId() { }
		//
		// void FUN_00745118(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   long *unaff_x20;
		//
		//   FUN_004e25e0();
		//   FUN_004e26cc();
		//   FUN_004e2a50();
		//   FUN_004e25e0();
		//   (**(code **)(*unaff_x20 + 0x198))();
		//   FUN_004e25e0();
		//   FUN_004e26cc();
		//   FUN_004e2a50();
		//   uVar2 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8);
		//   uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143d580);
		//   FUN_0093b0a4(uVar1,uVar2,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_014442a0);
		// }
	}

	// RVA: 0x74516C
	public string GetUserDisplayName() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetUserDisplayName @ 0x74516C
		// // public string GetUserDisplayName() { }
		//
		// void FUN_0074516c(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//
		//   FUN_004e25e0();
		//   FUN_004e26cc();
		//   FUN_004e2a50();
		//   uVar2 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8);
		//   uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143d580);
		//   FUN_0093b0a4(uVar1,uVar2,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_014442a0);
		// }
	}

	// RVA: 0x7451C0
	public string GetUserImageUrl() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetUserImageUrl @ 0x7451C0
		// // public string GetUserImageUrl() { }
		//
		// void FUN_007451c0(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   long *unaff_x21;
		//
		//   FUN_004e25e0();
		//   (**(code **)(*unaff_x21 + 0x198))();
		//   FUN_004e25e0();
		//   FUN_004e26cc();
		//   FUN_004e2a50();
		//   uVar1 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730);
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//   FUN_009de5b8(uVar2,uVar1,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_014442a0);
		// }
	}

	// RVA: 0x745214
	public void SetGravityForPopups(Gravity gravity) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$SetGravityForPopups @ 0x745214
		// // public void SetGravityForPopups(Gravity gravity) { }
		//
		// void FUN_00745214(undefined8 *param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//
		//   uVar1 = FUN_007c3ddc(*param_1,param_3,0);
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//   FUN_009de5b8(uVar2,uVar1,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_014442a0);
		// }
	}

	// RVA: 0x7455E4
	public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetPlayerStats @ 0x7455E4
		// // public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback) { }
		//
		// long FUN_007455e4(long param_1)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   undefined8 *in_x9;
		//   uint in_w10;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long lVar6;
		//   long *unaff_x21;
		//   undefined8 uVar7;
		//   long *unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   uVar7 = *in_x9;
		//   if (((in_w10 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0(param_1);
		//   }
		//   FUN_008f1c98(uVar7,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar7 = *(undefined8 *)PTR_DAT_014287e0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar7,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar7 = *(undefined8 *)PTR_DAT_01443e50;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar7,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) == 0) {
		//         uVar7 = *(undefined8 *)PTR_DAT_01443a30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar7,0);
		//         uVar2 = FUN_00908a54();
		//         if ((uVar2 & 1) == 0) {
		//           uVar7 = *(undefined8 *)PTR_DAT_01451390;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar7,0);
		//           uVar2 = FUN_00908a54();
		//           if ((uVar2 & 1) == 0) {
		//             uVar7 = *(undefined8 *)PTR_DAT_01438a50;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar7,0);
		//             uVar2 = FUN_00908a54();
		//             if ((uVar2 & 1) == 0) {
		//               uVar7 = *(undefined8 *)PTR_DAT_01429d88;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar7,0);
		//               uVar2 = FUN_00908a54();
		//               if ((uVar2 & 1) == 0) {
		//                 uVar7 = *(undefined8 *)PTR_DAT_01437fb8;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar7,0);
		//                 uVar2 = FUN_00908a54();
		//                 if ((uVar2 & 1) == 0) {
		//                   uVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//                   FUN_004e25e0();
		//                   uVar4 = (**(code **)(*unaff_x21 + 0x198))();
		//                   FUN_004e25e0(uVar7,0);
		//                   FUN_004e26cc(uVar7,uVar4);
		//                   FUN_004e2a50(uVar7,0,uVar4);
		//                   FUN_004e25e0();
		//                   uVar4 = (**(code **)(*unaff_x20 + 0x198))();
		//                   FUN_004e25e0(uVar7,0);
		//                   FUN_004e26cc(uVar7,uVar4);
		//                   FUN_004e2a50(uVar7,1,uVar4);
		//                   uVar4 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar7,0);
		//                   uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143d580);
		//                   FUN_0093b0a4(uVar7,uVar4,0);
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_0143af50);
		//                 }
		//                 lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//                 if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar6);
		//                 }
		//                 plVar3 = (long *)thunk_FUN_0052cc84(lVar6);
		//                 puVar5 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//               }
		//               else {
		//                 lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//                 if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar6);
		//                 }
		//                 plVar3 = (long *)thunk_FUN_0052cc84(lVar6);
		//                 puVar5 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//               }
		//             }
		//             else {
		//               lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//               if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar6);
		//               }
		//               plVar3 = (long *)thunk_FUN_0052cc84(lVar6);
		//               puVar5 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//             }
		//           }
		//           else {
		//             lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x60);
		//             if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar6);
		//             }
		//             plVar3 = (long *)thunk_FUN_0052cc84(lVar6);
		//             puVar5 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x68);
		//           }
		//         }
		//         else {
		//           lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x50);
		//           if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//             FUN_004eafa0(lVar6);
		//           }
		//           plVar3 = (long *)thunk_FUN_0052cc84(lVar6);
		//           puVar5 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x58);
		//         }
		//       }
		//       else {
		//         lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x40);
		//         if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar6);
		//         }
		//         plVar3 = (long *)thunk_FUN_0052cc84(lVar6);
		//         puVar5 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x48);
		//       }
		//     }
		//     else {
		//       lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x30);
		//       if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar6);
		//       }
		//       plVar3 = (long *)thunk_FUN_0052cc84(lVar6);
		//       puVar5 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x38);
		//     }
		//   }
		//   else {
		//     lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x20);
		//     if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar6);
		//     }
		//     plVar3 = (long *)thunk_FUN_0052cc84(lVar6);
		//     puVar5 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x28);
		//   }
		//   (*(code *)*puVar5)();
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar3,lVar6);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar6);
		//       uVar7 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x745B84
	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$LoadUsers @ 0x745B84
		// // public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback) { }
		//
		// long FUN_00745b84(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_007c2d54();
		//   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar3);
		//   }
		//   if (unaff_x20 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94();
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x20 + 0x40),lVar3);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x746344
	public void LoadAchievements(Action<Achievement[]> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$LoadAchievements @ 0x746344
		// // public void LoadAchievements(Action<Achievement[]> callback) { }
		//
		// long FUN_00746344(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   int in_w8;
		//   long lVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if (in_w8 == 0) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98();
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_01451ff0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_014578e8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar3 = FUN_00908a54();
		//               if ((uVar3 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 uVar3 = FUN_00908a54();
		//                 if ((uVar3 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar2,0);
		//                   uVar3 = FUN_00908a54();
		//                   if ((uVar3 & 1) == 0) {
		//                     uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar2,0);
		//                     lVar8 = *unaff_x24;
		//                     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar8);
		//                     }
		//                     uVar3 = FUN_007ca538();
		//                     if ((uVar3 & 1) == 0) {
		//                       uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       lVar8 = *unaff_x24;
		//                       if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar8 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar8);
		//                       }
		//                       uVar3 = FUN_007ca538();
		//                       lVar8 = *unaff_x24;
		//                       if ((uVar3 & 1) == 0) {
		//                         if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                            (*(int *)(lVar8 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar8);
		//                         }
		//                         lVar8 = FUN_007ca298();
		//                         lVar1 = *unaff_x23;
		//                         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar1 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar1);
		//                         }
		//                         uVar3 = FUN_008f1d38(lVar8,0,0);
		//                         if ((uVar3 & 1) == 0) {
		//                           uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                           FUN_004e25e0();
		//                           uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//                           FUN_004e25e0(uVar2,0);
		//                           FUN_004e26cc(uVar2,uVar7);
		//                           FUN_004e2a50(uVar2,0,uVar7);
		//                           uVar2 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//                           uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//                           FUN_009de5b8(uVar7,uVar2,0);
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_0143af50);
		//                         }
		//                         uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                         if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051ea2c();
		//                         }
		//                         if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                           uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         if ((int)plVar4[3] == 0) {
		//                           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         plVar4[4] = (long)unaff_x21;
		//                         if ((lVar8 != 0) &&
		//                            (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)
		//                            ) {
		//                           uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         if (*(uint *)(plVar4 + 3) < 2) {
		//                           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         plVar4[5] = lVar8;
		//                         if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051ea2c(0);
		//                         }
		//                         uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                           (plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740));
		//                         plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                         lVar1 = *unaff_x24;
		//                         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar1 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar1);
		//                         }
		//                         lVar8 = FUN_007ca688(lVar8);
		//                         if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if ((lVar8 != 0) &&
		//                            (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)
		//                            ) {
		//                           uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         if ((int)plVar5[3] == 0) {
		//                           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         plVar5[4] = lVar8;
		//                         plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//                         lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                         if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar8);
		//                         }
		//                         if (plVar5 != (long *)0x0) {
		//                           plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                           if (plVar4 == (long *)0x0) {
		//                             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 007470c0 to 007470c3 has its CatchHandler @ 00747240 */
		//                             uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007470c4 to 007470cf has its CatchHandler @ 0074723c */
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           goto LAB_0074545c;
		//                         }
		//                       }
		//                       else {
		//                         if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                            (*(int *)(lVar8 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar8);
		//                         }
		//                         lVar8 = FUN_007ca264();
		//                         lVar1 = *unaff_x23;
		//                         uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//                         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar1 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar1);
		//                         }
		//                         plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if (*(int *)(lVar8 + 0x18) == 0) {
		//                           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         lVar8 = *(long *)(lVar8 + 0x20);
		//                         if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if ((lVar8 != 0) &&
		//                            (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)
		//                            ) {
		//                           uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         if ((int)plVar4[3] == 0) {
		//                           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         plVar4[4] = lVar8;
		//                         if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051ea2c(0);
		//                         }
		//                         uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                           (plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740));
		//                         lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051ea2c();
		//                         }
		//                         if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                           uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         if (*(int *)(lVar8 + 0x18) == 0) {
		//                           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         *(long *)(lVar8 + 0x20) = unaff_x20;
		//                         plVar5 = (long *)FUN_007ca114(uVar2,lVar8,0);
		//                         lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                         if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar8);
		//                         }
		//                         if (plVar5 != (long *)0x0) {
		//                           plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                           if (plVar4 == (long *)0x0) {
		//                             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 00746e54 to 00746e57 has its CatchHandler @ 00747258 */
		//                             uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00746e58 to 00746e63 has its CatchHandler @ 00747254 */
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           goto LAB_0074545c;
		//                         }
		//                       }
		//                     }
		//                     else {
		//                       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       lVar8 = FUN_007ca264();
		//                       lVar1 = *unaff_x23;
		//                       uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//                       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar1 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar1);
		//                       }
		//                       plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if (*(int *)(lVar8 + 0x18) == 0) {
		//                         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       lVar1 = *(long *)(lVar8 + 0x20);
		//                       if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if ((lVar1 != 0) &&
		//                          (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0))
		//                       {
		//                         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       if ((int)plVar4[3] == 0) {
		//                         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       plVar4[4] = lVar1;
		//                       if (*(uint *)(lVar8 + 0x18) < 2) {
		//                         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       lVar8 = *(long *)(lVar8 + 0x28);
		//                       if ((lVar8 != 0) &&
		//                          (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//                       {
		//                         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       if (*(uint *)(plVar4 + 3) < 2) {
		//                         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       plVar4[5] = lVar8;
		//                       if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051ea2c(0);
		//                       }
		//                       uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                         (plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740));
		//                       lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051ea2c();
		//                       }
		//                       if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       if (*(int *)(lVar8 + 0x18) == 0) {
		//                         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       *(long *)(lVar8 + 0x20) = unaff_x20;
		//                       plVar5 = (long *)FUN_007ca114(uVar2,lVar8,0);
		//                       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar8);
		//                       }
		//                       if (plVar5 != (long *)0x0) {
		//                         plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                         if (plVar4 == (long *)0x0) {
		//                           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 00746bf8 to 00746bfb has its CatchHandler @ 00747270 */
		//                           uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00746bfc to 00746c07 has its CatchHandler @ 0074726c */
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         goto LAB_0074545c;
		//                       }
		//                     }
		//                     plVar4 = (long *)0x0;
		//                   }
		//                   else {
		//                     plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01455258);
		//                     FUN_00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014344c8);
		//                   FUN_0078a310(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01449690);
		//                 FUN_007cae90(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01434f00);
		//               FUN_007c276c(plVar4,0);
		//             }
		//           }
		//           else {
		//             plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014233a8);
		//             FUN_007cdd90(plVar4,0);
		//           }
		//         }
		//         else {
		//           plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144d128);
		//           FUN_007c364c(plVar4,0);
		//         }
		//       }
		//       else {
		//         plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144a238);
		//         FUN_0078a5f8(plVar4,0);
		//       }
		//     }
		//     else {
		//       plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143e180);
		//       FUN_0078a464(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143ec20);
		//     FUN_007ca044(plVar4,0);
		//   }
		// LAB_0074545c:
		//   lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar8);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar4,lVar8);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar8);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x7467F8
	public void UnlockAchievement(string achId, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$UnlockAchievement @ 0x7467F8
		// // public void UnlockAchievement(string achId, Action<bool> callback) { }
		//
		// long FUN_007467f8(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01434f00);
		//   FUN_007c276c(plVar3,0);
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar3,lVar4);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar4);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x746A28
	public void RevealAchievement(string achId, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$RevealAchievement @ 0x746A28
		// // public void RevealAchievement(string achId, Action<bool> callback) { }
		//
		// long FUN_00746a28(long *param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x23;
		//   long lVar5;
		//   undefined8 in_stack_00000008;
		//
		//   if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(unaff_x23 + 0x18) == 0) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   lVar5 = *(long *)(unaff_x23 + 0x20);
		//   if (param_1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar5 != 0) && (lVar2 = FUN_0052cb94(lVar5,*(undefined8 *)(*param_1 + 0x40)), lVar2 == 0)) {
		//     uVar1 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   if ((int)param_1[3] == 0) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   param_1[4] = lVar5;
		//   if (*(uint *)(unaff_x23 + 0x18) < 2) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   lVar5 = *(long *)(unaff_x23 + 0x28);
		//   if ((lVar5 != 0) && (lVar2 = FUN_0052cb94(lVar5,*(undefined8 *)(*param_1 + 0x40)), lVar2 == 0)) {
		//     uVar1 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   if (*(uint *)(param_1 + 3) < 2) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   param_1[5] = lVar5;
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
		//                     /* try { // try from 00746bf8 to 00746bfb has its CatchHandler @ 00747270 */
		//       uVar1 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00746bfc to 00746c07 has its CatchHandler @ 0074726c */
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

	// RVA: 0x746C58
	public void IncrementAchievement(string achId, int steps, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$IncrementAchievement @ 0x746C58
		// // public void IncrementAchievement(string achId, int steps, Action<bool> callback) { }
		//
		// long FUN_00746c58(void)
		//
		// {
		//   ulong uVar1;
		//   long *plVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   undefined8 uVar7;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_005013d0();
		//   uVar1 = FUN_007ca538();
		//   lVar5 = *unaff_x24;
		//   if ((uVar1 & 1) == 0) {
		//     if (((*(ushort *)(lVar5 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar5);
		//     }
		//     lVar5 = FUN_007ca298();
		//     lVar6 = *unaff_x23;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar6);
		//     }
		//     uVar1 = FUN_008f1d38(lVar5,0,0);
		//     if ((uVar1 & 1) == 0) {
		//       uVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       FUN_004e25e0();
		//       uVar4 = (**(code **)(*unaff_x21 + 0x198))();
		//       FUN_004e25e0(uVar7,0);
		//       FUN_004e26cc(uVar7,uVar4);
		//       FUN_004e2a50(uVar7,0,uVar4);
		//       uVar7 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar7,0);
		//       uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//       FUN_009de5b8(uVar4,uVar7,0);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_0143af50);
		//     }
		//     uVar7 = *(undefined8 *)PTR_DAT_01430df8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     plVar2 = (long *)FUN_008f1c98(uVar7,0);
		//     plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//     if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if ((unaff_x21 != (long *)0x0) && (lVar6 = FUN_0052cb94(), lVar6 == 0)) {
		//       uVar7 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     if ((int)plVar3[3] == 0) {
		//       uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     plVar3[4] = (long)unaff_x21;
		//     if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar3 + 0x40)), lVar6 == 0)) {
		//       uVar7 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     if (*(uint *)(plVar3 + 3) < 2) {
		//       uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     plVar3[5] = lVar5;
		//     if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = (**(code **)(*plVar2 + 0x738))(plVar2,plVar3,*(undefined8 *)(*plVar2 + 0x740));
		//     plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     lVar6 = *unaff_x24;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar6);
		//     }
		//     lVar5 = FUN_007ca688(lVar5);
		//     if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar2 + 0x40)), lVar6 == 0)) {
		//       uVar7 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     if ((int)plVar2[3] == 0) {
		//       uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     plVar2[4] = lVar5;
		//     plVar2 = (long *)FUN_007ca114(uVar7,plVar2,0);
		//     lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//     if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar5);
		//     }
		//     if (plVar2 != (long *)0x0) {
		//       plVar3 = (long *)FUN_0052cb94(plVar2,lVar5);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar5);
		//                     /* try { // try from 007470c0 to 007470c3 has its CatchHandler @ 00747240 */
		//         uVar7 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007470c4 to 007470cf has its CatchHandler @ 0074723c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       goto LAB_0074545c;
		//     }
		//   }
		//   else {
		//     if (((*(ushort *)(lVar5 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar5);
		//     }
		//     lVar5 = FUN_007ca264();
		//     lVar6 = *unaff_x23;
		//     uVar7 = *(undefined8 *)PTR_DAT_01460398;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar6);
		//     }
		//     plVar2 = (long *)FUN_008f1c98(uVar7,0);
		//     plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar5 + 0x18) == 0) {
		//       uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     lVar5 = *(long *)(lVar5 + 0x20);
		//     if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar3 + 0x40)), lVar6 == 0)) {
		//       uVar7 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     if ((int)plVar3[3] == 0) {
		//       uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     plVar3[4] = lVar5;
		//     if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = (**(code **)(*plVar2 + 0x738))(plVar2,plVar3,*(undefined8 *)(*plVar2 + 0x740));
		//     lVar5 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if ((unaff_x20 != 0) && (lVar6 = FUN_0052cb94(), lVar6 == 0)) {
		//       uVar7 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     if (*(int *)(lVar5 + 0x18) == 0) {
		//       uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     *(long *)(lVar5 + 0x20) = unaff_x20;
		//     plVar2 = (long *)FUN_007ca114(uVar7,lVar5,0);
		//     lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//     if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar5);
		//     }
		//     if (plVar2 != (long *)0x0) {
		//       plVar3 = (long *)FUN_0052cb94(plVar2,lVar5);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar5);
		//                     /* try { // try from 00746e54 to 00746e57 has its CatchHandler @ 00747258 */
		//         uVar7 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00746e58 to 00746e63 has its CatchHandler @ 00747254 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       goto LAB_0074545c;
		//     }
		//   }
		//   plVar3 = (long *)0x0;
		// LAB_0074545c:
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar6 = 0;
		//   }
		//   else {
		//     lVar6 = FUN_0052cb94(plVar3,lVar5);
		//     if (lVar6 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar5);
		//       uVar7 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//   }
		//   return lVar6;
		// }
	}

	// RVA: 0x746EF8
	public void SetStepsAtLeast(string achId, int steps, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$SetStepsAtLeast @ 0x746EF8
		// // public void SetStepsAtLeast(string achId, int steps, Action<bool> callback) { }
		//
		// long FUN_00746ef8(undefined8 *param_1)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   lVar1 = FUN_005331c4(*param_1,2);
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x21 != 0) && (lVar2 = FUN_0052cb94(), lVar2 == 0)) {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(int *)(lVar1 + 0x18) == 0) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   *(long *)(lVar1 + 0x20) = unaff_x21;
		//   if ((unaff_x22 != 0) && (lVar2 = FUN_0052cb94(), lVar2 == 0)) {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(lVar1 + 0x18) < 2) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   *(long *)(lVar1 + 0x28) = unaff_x22;
		//   if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = (**(code **)(*unaff_x23 + 0x738))();
		//   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   lVar1 = *unaff_x24;
		//   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar1);
		//   }
		//   lVar1 = FUN_007ca688();
		//   if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar2 == 0)) {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if ((int)plVar4[3] == 0) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   plVar4[4] = lVar1;
		//   plVar4 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     plVar5 = (long *)0x0;
		//   }
		//   else {
		//     plVar5 = (long *)FUN_0052cb94(plVar4,lVar1);
		//     if (plVar5 == (long *)0x0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar1);
		//                     /* try { // try from 007470c0 to 007470c3 has its CatchHandler @ 00747240 */
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007470c4 to 007470cf has its CatchHandler @ 0074723c */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//   }
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar5 == (long *)0x0) {
		//     lVar2 = 0;
		//   }
		//   else {
		//     lVar2 = FUN_0052cb94(plVar5,lVar1);
		//     if (lVar2 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar1);
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//   }
		//   return lVar2;
		// }
	}

	// RVA: 0x747198
	public void ShowAchievementsUI(Action<UIStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$ShowAchievementsUI @ 0x747198
		// // public void ShowAchievementsUI(Action<UIStatus> callback) { }
		//
		// void FUN_00747198(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   long *unaff_x21;
		//
		//   uVar1 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   FUN_004e25e0();
		//   uVar2 = (**(code **)(*unaff_x21 + 0x198))();
		//   FUN_004e25e0(uVar1,0);
		//   FUN_004e26cc(uVar1,uVar2);
		//   FUN_004e2a50(uVar1,0,uVar2);
		//   uVar1 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar1,0);
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//   FUN_009de5b8(uVar2,uVar1,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_0143af50);
		// }
	}

	// RVA: 0x747690
	public int LeaderboardMaxResults() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$LeaderboardMaxResults @ 0x747690
		// // public int LeaderboardMaxResults() { }
		//
		// long FUN_00747690(long *param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_00789358();
		//   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar3);
		//   }
		//   if (param_1 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(param_1,lVar3);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*param_1 + 0x40),lVar3);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x747698
	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$ShowLeaderboardUI @ 0x747698
		// // public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback) { }
		//
		// long FUN_00747698(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar3);
		//   }
		//   if (unaff_x20 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94();
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x20 + 0x40),lVar3);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x745AB0
	private void AddOnFailureListenerWithSignOut(AndroidJavaObject task, Action<AndroidJavaObject> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$AddOnFailureListenerWithSignOut @ 0x745AB0
		// // private void AddOnFailureListenerWithSignOut(AndroidJavaObject task, Action<AndroidJavaObject> callback) { }
		//
		// long FUN_00745ab0(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_007c9c98();
		//   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar3);
		//   }
		//   if (unaff_x20 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94();
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x20 + 0x40),lVar3);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x747240
	private Action<UIStatus> GetUiSignOutCallbackOnGameThread(Action<UIStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetUiSignOutCallbackOnGameThread @ 0x747240
		// // private Action<UIStatus> GetUiSignOutCallbackOnGameThread(Action<UIStatus> callback) { }
		//
		// void FUN_00747240(undefined8 param_1)
		//
		// {
		//                     /* catch() { ... } // from try @ 007470c0 with catch @ 00747240 */
		//                     /* try { // try from 00747244 to 0074724b has its CatchHandler @ 00747250 */
		//   FUN_005fd748(&stack0x00000008);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume(param_1);
		// }
	}

	// RVA: 0x747F30
	public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$LoadScores @ 0x747F30
		// // public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback) { }
		//
		// long FUN_00747f30(void)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 uVar5;
		//   long *unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   uVar5 = *(undefined8 *)PTR_DAT_014287e0;
		//   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar5,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) != 0) {
		//     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01438238);
		//     FUN_007cd930(plVar3,0);
		//     lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//     if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar4);
		//     }
		//     if (plVar3 == (long *)0x0) {
		//       lVar1 = 0;
		//     }
		//     else {
		//       lVar1 = FUN_0052cb94(plVar3,lVar4);
		//       if (lVar1 == 0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar4);
		//         uVar5 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//     }
		//     return lVar1;
		//   }
		//   lVar4 = FUN_0074a5d8(&PTR_DAT_01429000,*unaff_x23);
		//   return lVar4;
		// }
	}

	// RVA: 0x748600
	public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$LoadMoreScores @ 0x748600
		// // public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback) { }
		//
		// void FUN_00748600(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//                     /* try { // try from 00748600 to 00748603 has its CatchHandler @ 00749278 */
		//   uVar1 = FUN_0051f818();
		//                     /* try { // try from 00748604 to 0074860f has its CatchHandler @ 00749274 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0x748AB4
	private LeaderboardScoreData CreateLeaderboardScoreData(string leaderboardId, LeaderboardCollection collection, LeaderboardTimeSpan timespan, ResponseStatus status, AndroidJavaObject leaderboardScoresJava) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$CreateLeaderboardScoreData @ 0x748AB4
		// // private LeaderboardScoreData CreateLeaderboardScoreData(string leaderboardId, LeaderboardCollection collection, LeaderboardTimeSpan timespan, ResponseStatus status, AndroidJavaObject leaderboardScoresJava) { }
		//
		// long FUN_00748ab4(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   if ((unaff_x23 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(unaff_x22 + 0x18) < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   *(long *)(unaff_x22 + 0x28) = unaff_x23;
		//   if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = (**(code **)(*unaff_x21 + 0x738))();
		//   lVar1 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar3 = FUN_0052cb94(), lVar3 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(int *)(lVar1 + 0x18) == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   *(long *)(lVar1 + 0x20) = unaff_x20;
		//   plVar4 = (long *)FUN_007ca114(uVar2,lVar1,0);
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     plVar5 = (long *)0x0;
		//   }
		//   else {
		//     plVar5 = (long *)FUN_0052cb94(plVar4,lVar1);
		//     if (plVar5 == (long *)0x0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar1);
		//                     /* try { // try from 00748be8 to 00748beb has its CatchHandler @ 00749260 */
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00748bec to 00748bf7 has its CatchHandler @ 0074925c */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar5 == (long *)0x0) {
		//     lVar3 = 0;
		//   }
		//   else {
		//     lVar3 = FUN_0052cb94(plVar5,lVar1);
		//     if (lVar3 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar1);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar3;
		// }
	}

	// RVA: 0x74986C
	public void SubmitScore(string leaderboardId, long score, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$SubmitScore @ 0x74986C
		// // public void SubmitScore(string leaderboardId, long score, Action<bool> callback) { }
		//
		// void FUN_0074986c(undefined8 param_1)
		//
		// {
		//   undefined8 *in_x5;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00749880. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*in_x5)(param_1,0);
		//   return;
		// }
	}

	// RVA: 0x749AFC
	public void SubmitScore(string leaderboardId, long score, string metadata, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$SubmitScore @ 0x749AFC
		// // public void SubmitScore(string leaderboardId, long score, string metadata, Action<bool> callback) { }
		//
		// uint FUN_00749afc(long param_1,uint param_2,int param_3,long param_4,long param_5)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   undefined8 *puVar4;
		//   long lVar5;
		//
		//   if ((DAT_014c90f6 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01460a50);
		//     DAT_014c90f6 = 1;
		//   }
		//   if (param_1 == 0) {
		//     uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01456220);
		//     puVar3 = (undefined8 *)PTR_DAT_014457a0;
		// LAB_00749c7c:
		//     FUN_009dcac8(uVar2,*puVar3,0);
		//     goto LAB_00749c8c;
		//   }
		//   if ((int)param_2 < 0) {
		// LAB_00749bec:
		//     uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0145ba08);
		//     puVar3 = (undefined8 *)PTR_DAT_01443af0;
		//     puVar4 = (undefined8 *)PTR_DAT_01442af0;
		//   }
		//   else {
		//     uVar2 = *(undefined8 *)(param_1 + 0x18);
		//     if ((int)uVar2 < (int)param_2) goto LAB_00749bec;
		//     if ((-1 < param_3) && ((int)param_2 <= (int)uVar2 - param_3)) {
		//       if (param_4 != 0) {
		//         param_3 = param_3 + param_2;
		//         if ((int)param_2 < param_3) {
		//           lVar5 = (long)(int)param_2 + 4;
		//           while( true ) {
		//             if ((uint)uVar2 <= param_2) {
		//               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             uVar1 = (**(code **)**(undefined8 **)(param_5 + 0x30))
		//                               (param_4,*(undefined8 *)(param_1 + lVar5 * 8));
		//             if ((uVar1 & 1) != 0) break;
		//             if ((long)param_3 <= lVar5 + -3) goto LAB_00749bd0;
		//             uVar2 = *(undefined8 *)(param_1 + 0x18);
		//             lVar5 = lVar5 + 1;
		//             param_2 = param_2 + 1;
		//           }
		//         }
		//         else {
		// LAB_00749bd0:
		//           param_2 = 0xffffffff;
		//         }
		//         return param_2;
		//       }
		//       uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01456220);
		//       puVar3 = (undefined8 *)PTR_DAT_01437678;
		//       goto LAB_00749c7c;
		//     }
		//     uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0145ba08);
		//     puVar3 = (undefined8 *)PTR_DAT_0143d9d8;
		//     puVar4 = (undefined8 *)PTR_DAT_0143ef10;
		//   }
		//   FUN_009e6b60(uVar2,*puVar3,*puVar4,0);
		// LAB_00749c8c:
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_01421440);
		// }
	}

	// RVA: 0x749DE4
	public void RequestPermissions(string[] scopes, Action<SignInStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$RequestPermissions @ 0x749DE4
		// // public void RequestPermissions(string[] scopes, Action<SignInStatus> callback) { }
		//
		// void FUN_00749de4(undefined8 *param_1)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = thunk_FUN_0052cc84(*param_1);
		//   FUN_009dcac8(uVar1,*(undefined8 *)PTR_DAT_014457a0,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_01438078);
		// }
	}

	// RVA: 0x749F40
	private void UpdateClients() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$UpdateClients @ 0x749F40
		// // private void UpdateClients() { }
		//
		// void FUN_00749f40(undefined8 *param_1,undefined8 param_2)
		//
		// {
		//   long in_x9;
		//
		//   FUN_009e6b60(param_2,*param_1,**(undefined8 **)(in_x9 + 0xaf0),0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_2,0,*(undefined8 *)PTR_DAT_0142d3f0);
		// }
	}

	// RVA: 0x74A7C4
	public bool HasPermissions(string[] scopes) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$HasPermissions @ 0x74A7C4
		// // public bool HasPermissions(string[] scopes) { }
		//
		// void FUN_0074a7c4(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x74a7c4);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x74A800
	public IRealTimeMultiplayerClient GetRtmpClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetRtmpClient @ 0x74A800
		// // public IRealTimeMultiplayerClient GetRtmpClient() { }
		//
		// void FUN_0074a800(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x74a800);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x74A8AC
	public ITurnBasedMultiplayerClient GetTbmpClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetTbmpClient @ 0x74A8AC
		// // public ITurnBasedMultiplayerClient GetTbmpClient() { }
		//
		// void FUN_0074a8ac(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x74a8ac);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x74A944
	public ISavedGameClient GetSavedGameClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetSavedGameClient @ 0x74A944
		// // public ISavedGameClient GetSavedGameClient() { }
		//
		// void FUN_0074a944(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x74a944);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x74A9DC
	public IEventsClient GetEventsClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetEventsClient @ 0x74A9DC
		// // public IEventsClient GetEventsClient() { }
		//
		// void FUN_0074a9dc(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x74a9dc);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x74AA74
	public IVideoClient GetVideoClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$GetVideoClient @ 0x74AA74
		// // public IVideoClient GetVideoClient() { }
		//
		// void FUN_0074aa74(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x74aa74);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x743D40
	public void RegisterInvitationDelegate(InvitationReceivedDelegate invitationDelegate) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$RegisterInvitationDelegate @ 0x743D40
		// // public void RegisterInvitationDelegate(InvitationReceivedDelegate invitationDelegate) { }
		//
		// long FUN_00743d40(long param_1,long param_2)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long lVar6;
		//   long *unaff_x21;
		//   undefined8 uVar7;
		//   long *unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   uVar7 = **(undefined8 **)(param_1 + 0xd88);
		//   if (((*(byte *)(param_2 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar7,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar7 = *(undefined8 *)PTR_DAT_01437fb8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar7,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//       FUN_004e25e0();
		//       uVar4 = (**(code **)(*unaff_x21 + 0x198))();
		//       FUN_004e25e0(uVar7,0);
		//       FUN_004e26cc(uVar7,uVar4);
		//       FUN_004e2a50(uVar7,0,uVar4);
		//       FUN_004e25e0();
		//       uVar4 = (**(code **)(*unaff_x20 + 0x198))();
		//       FUN_004e25e0(uVar7,0);
		//       FUN_004e26cc(uVar7,uVar4);
		//       FUN_004e2a50(uVar7,1,uVar4);
		//       uVar4 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar7,0);
		//       uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143d580);
		//       FUN_0093b0a4(uVar7,uVar4,0);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_014442a0);
		//     }
		//     lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//     if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar6);
		//     }
		//     plVar3 = (long *)thunk_FUN_0052cc84(lVar6);
		//     puVar5 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//   }
		//   else {
		//     lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//     if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar6);
		//     }
		//     plVar3 = (long *)thunk_FUN_0052cc84(lVar6);
		//     puVar5 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//   }
		//   (*(code *)*puVar5)();
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar3,lVar6);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar6);
		//       uVar7 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x74669C
	private AndroidJavaObject getAchievementsClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$getAchievementsClient @ 0x74669C
		// // private AndroidJavaObject getAchievementsClient() { }
		//
		// long FUN_0074669c(long param_1,long param_2)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   undefined8 uVar8;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar8 = **(undefined8 **)(param_1 + 0x5c8);
		//   if (((*(byte *)(param_2 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar8,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar8 = *(undefined8 *)PTR_DAT_0145ab70;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar8 = *(undefined8 *)PTR_DAT_0144c6e8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar8,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) == 0) {
		//         uVar8 = *(undefined8 *)PTR_DAT_0143f468;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar8,0);
		//         uVar2 = FUN_00908a54();
		//         if ((uVar2 & 1) == 0) {
		//           uVar8 = *(undefined8 *)PTR_DAT_0144f9d0;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar8,0);
		//           uVar2 = FUN_00908a54();
		//           if ((uVar2 & 1) == 0) {
		//             uVar8 = *(undefined8 *)PTR_DAT_01457c58;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar8,0);
		//             uVar2 = FUN_00908a54();
		//             if ((uVar2 & 1) == 0) {
		//               uVar8 = *(undefined8 *)PTR_DAT_0143ae30;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar8,0);
		//               lVar7 = *unaff_x24;
		//               if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//                 FUN_005013d0(lVar7);
		//               }
		//               uVar2 = FUN_007ca538();
		//               if ((uVar2 & 1) == 0) {
		//                 uVar8 = *(undefined8 *)PTR_DAT_01454a30;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar8,0);
		//                 lVar7 = *unaff_x24;
		//                 if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//                   FUN_005013d0(lVar7);
		//                 }
		//                 uVar2 = FUN_007ca538();
		//                 lVar7 = *unaff_x24;
		//                 if ((uVar2 & 1) == 0) {
		//                   if (((*(ushort *)(lVar7 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0))
		//                   {
		//                     FUN_005013d0(lVar7);
		//                   }
		//                   lVar7 = FUN_007ca298();
		//                   lVar1 = *unaff_x23;
		//                   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//                     FUN_005013d0(lVar1);
		//                   }
		//                   uVar2 = FUN_008f1d38(lVar7,0,0);
		//                   if ((uVar2 & 1) == 0) {
		//                     uVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                     FUN_004e25e0();
		//                     uVar6 = (**(code **)(*unaff_x21 + 0x198))();
		//                     FUN_004e25e0(uVar8,0);
		//                     FUN_004e26cc(uVar8,uVar6);
		//                     FUN_004e2a50(uVar8,0,uVar6);
		//                     uVar8 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar8,0);
		//                     uVar6 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//                     FUN_009de5b8(uVar6,uVar8,0);
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar6,0,*(undefined8 *)PTR_DAT_0143af50);
		//                   }
		//                   uVar8 = *(undefined8 *)PTR_DAT_01430df8;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   plVar4 = (long *)FUN_008f1c98(uVar8,0);
		//                   plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051ea2c();
		//                   }
		//                   if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar8,0,0);
		//                   }
		//                   if ((int)plVar3[3] == 0) {
		//                     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar8,0,0);
		//                   }
		//                   plVar3[4] = (long)unaff_x21;
		//                   if ((lVar7 != 0) &&
		//                      (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//                     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar8,0,0);
		//                   }
		//                   if (*(uint *)(plVar3 + 3) < 2) {
		//                     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar8,0,0);
		//                   }
		//                   plVar3[5] = lVar7;
		//                   if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051ea2c(0);
		//                   }
		//                   uVar8 = (**(code **)(*plVar4 + 0x738))
		//                                     (plVar4,plVar3,*(undefined8 *)(*plVar4 + 0x740));
		//                   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                   lVar1 = *unaff_x24;
		//                   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//                     FUN_005013d0(lVar1);
		//                   }
		//                   lVar7 = FUN_007ca688(lVar7);
		//                   if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051ea2c(0);
		//                   }
		//                   if ((lVar7 != 0) &&
		//                      (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//                     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar8,0,0);
		//                   }
		//                   if ((int)plVar4[3] == 0) {
		//                     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar8,0,0);
		//                   }
		//                   plVar4[4] = lVar7;
		//                   plVar4 = (long *)FUN_007ca114(uVar8,plVar4,0);
		//                   lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                   if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar7);
		//                   }
		//                   if (plVar4 != (long *)0x0) {
		//                     plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//                     if (plVar3 == (long *)0x0) {
		//                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//                     /* try { // try from 007470c0 to 007470c3 has its CatchHandler @ 00747240 */
		//                       uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007470c4 to 007470cf has its CatchHandler @ 0074723c */
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar8,0,0);
		//                     }
		//                     goto LAB_0074545c;
		//                   }
		//                 }
		//                 else {
		//                   if (((*(ushort *)(lVar7 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0))
		//                   {
		//                     FUN_005013d0(lVar7);
		//                   }
		//                   lVar7 = FUN_007ca264();
		//                   lVar1 = *unaff_x23;
		//                   uVar8 = *(undefined8 *)PTR_DAT_01460398;
		//                   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//                     FUN_005013d0(lVar1);
		//                   }
		//                   plVar4 = (long *)FUN_008f1c98(uVar8,0);
		//                   plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051ea2c(0);
		//                   }
		//                   if (*(int *)(lVar7 + 0x18) == 0) {
		//                     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar8,0,0);
		//                   }
		//                   lVar7 = *(long *)(lVar7 + 0x20);
		//                   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051ea2c(0);
		//                   }
		//                   if ((lVar7 != 0) &&
		//                      (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//                     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar8,0,0);
		//                   }
		//                   if ((int)plVar3[3] == 0) {
		//                     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar8,0,0);
		//                   }
		//                   plVar3[4] = lVar7;
		//                   if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051ea2c(0);
		//                   }
		//                   uVar8 = (**(code **)(*plVar4 + 0x738))
		//                                     (plVar4,plVar3,*(undefined8 *)(*plVar4 + 0x740));
		//                   lVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051ea2c();
		//                   }
		//                   if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar8,0,0);
		//                   }
		//                   if (*(int *)(lVar7 + 0x18) == 0) {
		//                     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar8,0,0);
		//                   }
		//                   *(long *)(lVar7 + 0x20) = unaff_x20;
		//                   plVar4 = (long *)FUN_007ca114(uVar8,lVar7,0);
		//                   lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                   if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar7);
		//                   }
		//                   if (plVar4 != (long *)0x0) {
		//                     plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//                     if (plVar3 == (long *)0x0) {
		//                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//                     /* try { // try from 00746e54 to 00746e57 has its CatchHandler @ 00747258 */
		//                       uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00746e58 to 00746e63 has its CatchHandler @ 00747254 */
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar8,0,0);
		//                     }
		//                     goto LAB_0074545c;
		//                   }
		//                 }
		//               }
		//               else {
		//                 if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 lVar7 = FUN_007ca264();
		//                 lVar1 = *unaff_x23;
		//                 uVar8 = *(undefined8 *)PTR_DAT_0143eba0;
		//                 if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//                   FUN_005013d0(lVar1);
		//                 }
		//                 plVar4 = (long *)FUN_008f1c98(uVar8,0);
		//                 plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                 if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051ea2c(0);
		//                 }
		//                 if (*(int *)(lVar7 + 0x18) == 0) {
		//                   uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051e99c(uVar8,0,0);
		//                 }
		//                 lVar1 = *(long *)(lVar7 + 0x20);
		//                 if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051ea2c(0);
		//                 }
		//                 if ((lVar1 != 0) &&
		//                    (lVar5 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar3 + 0x40)), lVar5 == 0)) {
		//                   uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051e99c(uVar8,0,0);
		//                 }
		//                 if ((int)plVar3[3] == 0) {
		//                   uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051e99c(uVar8,0,0);
		//                 }
		//                 plVar3[4] = lVar1;
		//                 if (*(uint *)(lVar7 + 0x18) < 2) {
		//                   uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051e99c(uVar8,0,0);
		//                 }
		//                 lVar7 = *(long *)(lVar7 + 0x28);
		//                 if ((lVar7 != 0) &&
		//                    (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//                   uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051e99c(uVar8,0,0);
		//                 }
		//                 if (*(uint *)(plVar3 + 3) < 2) {
		//                   uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051e99c(uVar8,0,0);
		//                 }
		//                 plVar3[5] = lVar7;
		//                 if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051ea2c(0);
		//                 }
		//                 uVar8 = (**(code **)(*plVar4 + 0x738))
		//                                   (plVar4,plVar3,*(undefined8 *)(*plVar4 + 0x740));
		//                 lVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                 if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051ea2c();
		//                 }
		//                 if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                   uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051e99c(uVar8,0,0);
		//                 }
		//                 if (*(int *)(lVar7 + 0x18) == 0) {
		//                   uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051e99c(uVar8,0,0);
		//                 }
		//                 *(long *)(lVar7 + 0x20) = unaff_x20;
		//                 plVar4 = (long *)FUN_007ca114(uVar8,lVar7,0);
		//                 lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                 if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar7);
		//                 }
		//                 if (plVar4 != (long *)0x0) {
		//                   plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//                   if (plVar3 == (long *)0x0) {
		//                     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//                     /* try { // try from 00746bf8 to 00746bfb has its CatchHandler @ 00747270 */
		//                     uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00746bfc to 00746c07 has its CatchHandler @ 0074726c */
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar8,0,0);
		//                   }
		//                   goto LAB_0074545c;
		//                 }
		//               }
		//               plVar3 = (long *)0x0;
		//             }
		//             else {
		//               plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01455258);
		//               FUN_00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//             }
		//           }
		//           else {
		//             plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014344c8);
		//             FUN_0078a310(plVar3,0);
		//           }
		//         }
		//         else {
		//           plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01449690);
		//           FUN_007cae90(plVar3,0);
		//         }
		//       }
		//       else {
		//         plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01434f00);
		//         FUN_007c276c(plVar3,0);
		//       }
		//     }
		//     else {
		//       plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014233a8);
		//       FUN_007cdd90(plVar3,0);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144d128);
		//     FUN_007c364c(plVar3,0);
		//   }
		// LAB_0074545c:
		//   lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar7);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar3,lVar7);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar7);
		//       uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x745488
	private AndroidJavaObject getGamesClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$getGamesClient @ 0x745488
		// // private AndroidJavaObject getGamesClient() { }
		//
		// void FUN_00745488(void)
		//
		// {
		//   undefined8 uVar1;
		//   long *unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x20 + 0x40));
		//                     /* try { // try from 007454a0 to 007454a3 has its CatchHandler @ 007472a0 */
		//   uVar1 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007454a4 to 007454af has its CatchHandler @ 0074729c */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0x744FBC
	private AndroidJavaObject getInvitationsClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$getInvitationsClient @ 0x744FBC
		// // private AndroidJavaObject getInvitationsClient() { }
		//
		// long FUN_00744fbc(void)
		//
		// {
		//   undefined8 uVar1;
		//   long *plVar2;
		//   long lVar3;
		//   long *plVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar1 = (**(code **)(*unaff_x23 + 0x738))();
		//   plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   lVar5 = *unaff_x24;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   lVar5 = FUN_007ca688();
		//   if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar5 != 0) && (lVar3 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) {
		//     uVar1 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   if ((int)plVar2[3] == 0) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   plVar2[4] = lVar5;
		//   plVar2 = (long *)FUN_007ca114(uVar1,plVar2,0);
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar2 == (long *)0x0) {
		//     plVar4 = (long *)0x0;
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052cb94(plVar2,lVar5);
		//     if (plVar4 == (long *)0x0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar5);
		//                     /* try { // try from 007450d0 to 007450d3 has its CatchHandler @ 00745250 */
		//       uVar1 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007450d4 to 007450df has its CatchHandler @ 0074524c */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//   }
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     lVar3 = 0;
		//   }
		//   else {
		//     lVar3 = FUN_0052cb94(plVar4,lVar5);
		//     if (lVar3 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar5);
		//       uVar1 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//   }
		//   return lVar3;
		// }
	}

	// RVA: 0x7461D8
	private AndroidJavaObject getPlayersClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$getPlayersClient @ 0x7461D8
		// // private AndroidJavaObject getPlayersClient() { }
		//
		// long FUN_007461d8(ulong param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   ulong uVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if ((param_1 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar4 = FUN_00908a54();
		//     if ((uVar4 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar4 = FUN_00908a54();
		//       if ((uVar4 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_01451ff0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar4 = FUN_00908a54();
		//         if ((uVar4 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_014578e8;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar4 = FUN_00908a54();
		//           if ((uVar4 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar4 = FUN_00908a54();
		//             if ((uVar4 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar4 = FUN_00908a54();
		//               if ((uVar4 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 uVar4 = FUN_00908a54();
		//                 if ((uVar4 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar2,0);
		//                   uVar4 = FUN_00908a54();
		//                   if ((uVar4 & 1) == 0) {
		//                     uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar2,0);
		//                     uVar4 = FUN_00908a54();
		//                     if ((uVar4 & 1) == 0) {
		//                       uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar4 = FUN_00908a54();
		//                       if ((uVar4 & 1) == 0) {
		//                         uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         lVar8 = *unaff_x24;
		//                         if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar8 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar8);
		//                         }
		//                         uVar4 = FUN_007ca538();
		//                         if ((uVar4 & 1) == 0) {
		//                           uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar2,0);
		//                           lVar8 = *unaff_x24;
		//                           if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(lVar8 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar8);
		//                           }
		//                           uVar4 = FUN_007ca538();
		//                           lVar8 = *unaff_x24;
		//                           if ((uVar4 & 1) == 0) {
		//                             if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                (*(int *)(lVar8 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar8);
		//                             }
		//                             lVar8 = FUN_007ca298();
		//                             lVar1 = *unaff_x23;
		//                             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar1 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar1);
		//                             }
		//                             uVar4 = FUN_008f1d38(lVar8,0,0);
		//                             if ((uVar4 & 1) == 0) {
		//                               uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                               FUN_004e25e0();
		//                               uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//                               FUN_004e25e0(uVar2,0);
		//                               FUN_004e26cc(uVar2,uVar7);
		//                               FUN_004e2a50(uVar2,0,uVar7);
		//                               uVar2 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//                               uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//                               FUN_009de5b8(uVar7,uVar2,0);
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_0143af50);
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                             plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                             if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c();
		//                             }
		//                             if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0))
		//                             {
		//                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             if ((int)plVar3[3] == 0) {
		//                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             plVar3[4] = (long)unaff_x21;
		//                             if ((lVar8 != 0) &&
		//                                (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar3 + 0x40)),
		//                                lVar1 == 0)) {
		//                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             if (*(uint *)(plVar3 + 3) < 2) {
		//                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             plVar3[5] = lVar8;
		//                             if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c(0);
		//                             }
		//                             uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                               (plVar5,plVar3,*(undefined8 *)(*plVar5 + 0x740));
		//                             plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                             lVar1 = *unaff_x24;
		//                             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar1 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar1);
		//                             }
		//                             lVar8 = FUN_007ca688(lVar8);
		//                             if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if ((lVar8 != 0) &&
		//                                (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)),
		//                                lVar1 == 0)) {
		//                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             if ((int)plVar5[3] == 0) {
		//                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             plVar5[4] = lVar8;
		//                             plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//                             lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                             if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                               FUN_004eafa0(lVar8);
		//                             }
		//                             if (plVar5 != (long *)0x0) {
		//                               plVar3 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                               if (plVar3 == (long *)0x0) {
		//                                 FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8)
		//                                 ;
		//                     /* try { // try from 007470c0 to 007470c3 has its CatchHandler @ 00747240 */
		//                                 uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007470c4 to 007470cf has its CatchHandler @ 0074723c */
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               goto LAB_0074545c;
		//                             }
		//                           }
		//                           else {
		//                             if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                (*(int *)(lVar8 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar8);
		//                             }
		//                             lVar8 = FUN_007ca264();
		//                             lVar1 = *unaff_x23;
		//                             uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//                             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar1 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar1);
		//                             }
		//                             plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                             plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                             if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if (*(int *)(lVar8 + 0x18) == 0) {
		//                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             lVar8 = *(long *)(lVar8 + 0x20);
		//                             if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if ((lVar8 != 0) &&
		//                                (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar3 + 0x40)),
		//                                lVar1 == 0)) {
		//                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             if ((int)plVar3[3] == 0) {
		//                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             plVar3[4] = lVar8;
		//                             if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c(0);
		//                             }
		//                             uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                               (plVar5,plVar3,*(undefined8 *)(*plVar5 + 0x740));
		//                             lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                             if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c();
		//                             }
		//                             if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             if (*(int *)(lVar8 + 0x18) == 0) {
		//                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             *(long *)(lVar8 + 0x20) = unaff_x20;
		//                             plVar5 = (long *)FUN_007ca114(uVar2,lVar8,0);
		//                             lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                             if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                               FUN_004eafa0(lVar8);
		//                             }
		//                             if (plVar5 != (long *)0x0) {
		//                               plVar3 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                               if (plVar3 == (long *)0x0) {
		//                                 FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8)
		//                                 ;
		//                     /* try { // try from 00746e54 to 00746e57 has its CatchHandler @ 00747258 */
		//                                 uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00746e58 to 00746e63 has its CatchHandler @ 00747254 */
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               goto LAB_0074545c;
		//                             }
		//                           }
		//                         }
		//                         else {
		//                           if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           lVar8 = FUN_007ca264();
		//                           lVar1 = *unaff_x23;
		//                           uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//                           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(lVar1 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar1);
		//                           }
		//                           plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                           plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                           if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051ea2c(0);
		//                           }
		//                           if (*(int *)(lVar8 + 0x18) == 0) {
		//                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           lVar1 = *(long *)(lVar8 + 0x20);
		//                           if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051ea2c(0);
		//                           }
		//                           if ((lVar1 != 0) &&
		//                              (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar3 + 0x40)),
		//                              lVar6 == 0)) {
		//                             uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           if ((int)plVar3[3] == 0) {
		//                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           plVar3[4] = lVar1;
		//                           if (*(uint *)(lVar8 + 0x18) < 2) {
		//                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           lVar8 = *(long *)(lVar8 + 0x28);
		//                           if ((lVar8 != 0) &&
		//                              (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar3 + 0x40)),
		//                              lVar1 == 0)) {
		//                             uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           if (*(uint *)(plVar3 + 3) < 2) {
		//                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           plVar3[5] = lVar8;
		//                           if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051ea2c(0);
		//                           }
		//                           uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                             (plVar5,plVar3,*(undefined8 *)(*plVar5 + 0x740));
		//                           lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                           if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051ea2c();
		//                           }
		//                           if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                             uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           if (*(int *)(lVar8 + 0x18) == 0) {
		//                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           *(long *)(lVar8 + 0x20) = unaff_x20;
		//                           plVar5 = (long *)FUN_007ca114(uVar2,lVar8,0);
		//                           lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                           if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                             FUN_004eafa0(lVar8);
		//                           }
		//                           if (plVar5 != (long *)0x0) {
		//                             plVar3 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                             if (plVar3 == (long *)0x0) {
		//                               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 00746bf8 to 00746bfb has its CatchHandler @ 00747270 */
		//                               uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00746bfc to 00746c07 has its CatchHandler @ 0074726c */
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             goto LAB_0074545c;
		//                           }
		//                         }
		//                         plVar3 = (long *)0x0;
		//                       }
		//                       else {
		//                         plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01455258);
		//                         FUN_00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//                       }
		//                     }
		//                     else {
		//                       plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014344c8);
		//                       FUN_0078a310(plVar3,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01449690);
		//                     FUN_007cae90(plVar3,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01434f00);
		//                   FUN_007c276c(plVar3,0);
		//                 }
		//               }
		//               else {
		//                 plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014233a8);
		//                 FUN_007cdd90(plVar3,0);
		//               }
		//             }
		//             else {
		//               plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144d128);
		//               FUN_007c364c(plVar3,0);
		//             }
		//           }
		//           else {
		//             plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144a238);
		//             FUN_0078a5f8(plVar3,0);
		//           }
		//         }
		//         else {
		//           plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143e180);
		//           FUN_0078a464(plVar3,0);
		//         }
		//       }
		//       else {
		//         plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143ec20);
		//         FUN_007ca044(plVar3,0);
		//       }
		//     }
		//     else {
		//       plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01425768);
		//       FUN_0078a850(plVar3,0);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143e8c0);
		//     FUN_007896d0(plVar3,0);
		//   }
		// LAB_0074545c:
		//   lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar8);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar3,lVar8);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar8);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x748468
	private AndroidJavaObject getLeaderboardsClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$getLeaderboardsClient @ 0x748468
		// // private AndroidJavaObject getLeaderboardsClient() { }
		//
		// long FUN_00748468(void)
		//
		// {
		//   long *plVar1;
		//   long lVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   plVar1 = (long *)FUN_008f1c98();
		//   lVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x21 != 0) && (lVar3 = FUN_0052cb94(), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(int *)(lVar2 + 0x18) == 0) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(long *)(lVar2 + 0x20) = unaff_x21;
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = (**(code **)(*plVar1 + 0x738))(plVar1,lVar2,*(undefined8 *)(*plVar1 + 0x740));
		//   plVar1 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   lVar2 = *unaff_x24;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar2);
		//   }
		//   lVar2 = FUN_007ca688();
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar2 != 0) && (lVar3 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar1 + 0x40)), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if ((int)plVar1[3] == 0) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   plVar1[4] = lVar2;
		//   plVar1 = (long *)FUN_007ca114(uVar4,plVar1,0);
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar1 == (long *)0x0) {
		//     plVar5 = (long *)0x0;
		//   }
		//   else {
		//     plVar5 = (long *)FUN_0052cb94(plVar1,lVar2);
		//     if (plVar5 == (long *)0x0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40),lVar2);
		//                     /* try { // try from 00748600 to 00748603 has its CatchHandler @ 00749278 */
		//       uVar4 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00748604 to 0074860f has its CatchHandler @ 00749274 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//   }
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar5 == (long *)0x0) {
		//     lVar3 = 0;
		//   }
		//   else {
		//     lVar3 = FUN_0052cb94(plVar5,lVar2);
		//     if (lVar3 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar2);
		//       uVar4 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//   }
		//   return lVar3;
		// }
	}

	// RVA: 0x745954
	private AndroidJavaObject getPlayerStatsClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$getPlayerStatsClient @ 0x745954
		// // private AndroidJavaObject getPlayerStatsClient() { }
		//
		// long FUN_00745954(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar3 = FUN_00908a54(param_1,param_2,0);
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_01443a30;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_01451390;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_01438a50;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_0144ba00;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_014287e0;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar3 = FUN_00908a54();
		//               if ((uVar3 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_01437fb8;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 uVar3 = FUN_00908a54();
		//                 if ((uVar3 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_0143ab30;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar2,0);
		//                   uVar3 = FUN_00908a54();
		//                   if ((uVar3 & 1) == 0) {
		//                     uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar2,0);
		//                     uVar3 = FUN_00908a54();
		//                     if ((uVar3 & 1) == 0) {
		//                       uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar3 = FUN_00908a54();
		//                       if ((uVar3 & 1) == 0) {
		//                         uVar2 = *(undefined8 *)PTR_DAT_01451ff0;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         uVar3 = FUN_00908a54();
		//                         if ((uVar3 & 1) == 0) {
		//                           uVar2 = *(undefined8 *)PTR_DAT_014578e8;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar2,0);
		//                           uVar3 = FUN_00908a54();
		//                           if ((uVar3 & 1) == 0) {
		//                             uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             uVar3 = FUN_00908a54();
		//                             if ((uVar3 & 1) == 0) {
		//                               uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar2,0);
		//                               uVar3 = FUN_00908a54();
		//                               if ((uVar3 & 1) == 0) {
		//                                 uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar2,0);
		//                                 uVar3 = FUN_00908a54();
		//                                 if ((uVar3 & 1) == 0) {
		//                                   uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//                                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                     FUN_005013d0();
		//                                   }
		//                                   FUN_008f1c98(uVar2,0);
		//                                   uVar3 = FUN_00908a54();
		//                                   if ((uVar3 & 1) == 0) {
		//                                     uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar2,0);
		//                                     uVar3 = FUN_00908a54();
		//                                     if ((uVar3 & 1) == 0) {
		//                                       uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//                                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                         FUN_005013d0();
		//                                       }
		//                                       FUN_008f1c98(uVar2,0);
		//                                       uVar3 = FUN_00908a54();
		//                                       if ((uVar3 & 1) == 0) {
		//                                         uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//                                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                           FUN_005013d0();
		//                                         }
		//                                         FUN_008f1c98(uVar2,0);
		//                                         lVar8 = *unaff_x24;
		//                                         if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                                            (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                           FUN_005013d0(lVar8);
		//                                         }
		//                                         uVar3 = FUN_007ca538();
		//                                         if ((uVar3 & 1) == 0) {
		//                                           uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//                                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                             FUN_005013d0();
		//                                           }
		//                                           FUN_008f1c98(uVar2,0);
		//                                           lVar8 = *unaff_x24;
		//                                           if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                                              (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                             FUN_005013d0(lVar8);
		//                                           }
		//                                           uVar3 = FUN_007ca538();
		//                                           lVar8 = *unaff_x24;
		//                                           if ((uVar3 & 1) == 0) {
		//                                             if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                                (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                               FUN_005013d0(lVar8);
		//                                             }
		//                                             lVar8 = FUN_007ca298();
		//                                             lVar1 = *unaff_x23;
		//                                             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                                (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                               FUN_005013d0(lVar1);
		//                                             }
		//                                             uVar3 = FUN_008f1d38(lVar8,0,0);
		//                                             if ((uVar3 & 1) == 0) {
		//                                               uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1
		//                                                                   );
		//                                               FUN_004e25e0();
		//                                               uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//                                               FUN_004e25e0(uVar2,0);
		//                                               FUN_004e26cc(uVar2,uVar7);
		//                                               FUN_004e2a50(uVar2,0,uVar7);
		//                                               uVar2 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,
		//                                                                    uVar2,0);
		//                                               uVar7 = thunk_FUN_0052cc84(*(undefined8 *)
		//                                                                           PTR_DAT_0142c3a8);
		//                                               FUN_009de5b8(uVar7,uVar2,0);
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_0143af50);
		//                                             }
		//                                             uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//                                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                               FUN_005013d0();
		//                                             }
		//                                             plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                                             plVar4 = (long *)FUN_005331c4(*(undefined8 *)
		//                                                                            PTR_DAT_01444778,2);
		//                                             if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051ea2c();
		//                                             }
		//                                             if ((unaff_x21 != (long *)0x0) &&
		//                                                (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051e99c(uVar2,0,0);
		//                                             }
		//                                             if ((int)plVar4[3] == 0) {
		//                                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051e99c(uVar2,0,0);
		//                                             }
		//                                             plVar4[4] = (long)unaff_x21;
		//                                             if ((lVar8 != 0) &&
		//                                                (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)
		//                                                                             (*plVar4 + 0x40)),
		//                                                lVar1 == 0)) {
		//                                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051e99c(uVar2,0,0);
		//                                             }
		//                                             if (*(uint *)(plVar4 + 3) < 2) {
		//                                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051e99c(uVar2,0,0);
		//                                             }
		//                                             plVar4[5] = lVar8;
		//                                             if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051ea2c(0);
		//                                             }
		//                                             uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                                               (plVar5,plVar4,
		//                                                                *(undefined8 *)(*plVar5 + 0x740));
		//                                             plVar5 = (long *)FUN_005331c4(*(undefined8 *)
		//                                                                            PTR_DAT_0144ca88,1);
		//                                             lVar1 = *unaff_x24;
		//                                             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                                (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                               FUN_005013d0(lVar1);
		//                                             }
		//                                             lVar8 = FUN_007ca688(lVar8);
		//                                             if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051ea2c(0);
		//                                             }
		//                                             if ((lVar8 != 0) &&
		//                                                (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)
		//                                                                             (*plVar5 + 0x40)),
		//                                                lVar1 == 0)) {
		//                                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051e99c(uVar2,0,0);
		//                                             }
		//                                             if ((int)plVar5[3] == 0) {
		//                                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051e99c(uVar2,0,0);
		//                                             }
		//                                             plVar5[4] = lVar8;
		//                                             plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//                                             lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                             if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                               FUN_004eafa0(lVar8);
		//                                             }
		//                                             if (plVar5 != (long *)0x0) {
		//                                               plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                                               if (plVar4 == (long *)0x0) {
		//                                                 FUN_005555dc(&stack0x00000008,
		//                                                              *(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 007470c0 to 007470c3 has its CatchHandler @ 00747240 */
		//                                                 uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007470c4 to 007470cf has its CatchHandler @ 0074723c */
		//                     /* WARNING: Subroutine does not return */
		//                                                 FUN_0051e99c(uVar2,0,0);
		//                                               }
		//                                               goto LAB_0074545c;
		//                                             }
		//                                           }
		//                                           else {
		//                                             if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                                (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                               FUN_005013d0(lVar8);
		//                                             }
		//                                             lVar8 = FUN_007ca264();
		//                                             lVar1 = *unaff_x23;
		//                                             uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//                                             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                                (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                               FUN_005013d0(lVar1);
		//                                             }
		//                                             plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                                             plVar4 = (long *)FUN_005331c4(*(undefined8 *)
		//                                                                            PTR_DAT_01444778,1);
		//                                             if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051ea2c(0);
		//                                             }
		//                                             if (*(int *)(lVar8 + 0x18) == 0) {
		//                                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051e99c(uVar2,0,0);
		//                                             }
		//                                             lVar8 = *(long *)(lVar8 + 0x20);
		//                                             if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051ea2c(0);
		//                                             }
		//                                             if ((lVar8 != 0) &&
		//                                                (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)
		//                                                                             (*plVar4 + 0x40)),
		//                                                lVar1 == 0)) {
		//                                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051e99c(uVar2,0,0);
		//                                             }
		//                                             if ((int)plVar4[3] == 0) {
		//                                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051e99c(uVar2,0,0);
		//                                             }
		//                                             plVar4[4] = lVar8;
		//                                             if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051ea2c(0);
		//                                             }
		//                                             uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                                               (plVar5,plVar4,
		//                                                                *(undefined8 *)(*plVar5 + 0x740));
		//                                             lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                             if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051ea2c();
		//                                             }
		//                                             if ((unaff_x20 != 0) &&
		//                                                (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051e99c(uVar2,0,0);
		//                                             }
		//                                             if (*(int *)(lVar8 + 0x18) == 0) {
		//                                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051e99c(uVar2,0,0);
		//                                             }
		//                                             *(long *)(lVar8 + 0x20) = unaff_x20;
		//                                             plVar5 = (long *)FUN_007ca114(uVar2,lVar8,0);
		//                                             lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                             if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                               FUN_004eafa0(lVar8);
		//                                             }
		//                                             if (plVar5 != (long *)0x0) {
		//                                               plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                                               if (plVar4 == (long *)0x0) {
		//                                                 FUN_005555dc(&stack0x00000008,
		//                                                              *(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 00746e54 to 00746e57 has its CatchHandler @ 00747258 */
		//                                                 uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00746e58 to 00746e63 has its CatchHandler @ 00747254 */
		//                     /* WARNING: Subroutine does not return */
		//                                                 FUN_0051e99c(uVar2,0,0);
		//                                               }
		//                                               goto LAB_0074545c;
		//                                             }
		//                                           }
		//                                         }
		//                                         else {
		//                                           if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                                              (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                                             FUN_005013d0();
		//                                           }
		//                                           lVar8 = FUN_007ca264();
		//                                           lVar1 = *unaff_x23;
		//                                           uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//                                           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                              (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                             FUN_005013d0(lVar1);
		//                                           }
		//                                           plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                                           plVar4 = (long *)FUN_005331c4(*(undefined8 *)
		//                                                                          PTR_DAT_01444778,2);
		//                                           if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                                             FUN_0051ea2c(0);
		//                                           }
		//                                           if (*(int *)(lVar8 + 0x18) == 0) {
		//                                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                             FUN_0051e99c(uVar2,0,0);
		//                                           }
		//                                           lVar1 = *(long *)(lVar8 + 0x20);
		//                                           if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                             FUN_0051ea2c(0);
		//                                           }
		//                                           if ((lVar1 != 0) &&
		//                                              (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)
		//                                                                           (*plVar4 + 0x40)),
		//                                              lVar6 == 0)) {
		//                                             uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                             FUN_0051e99c(uVar2,0,0);
		//                                           }
		//                                           if ((int)plVar4[3] == 0) {
		//                                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                             FUN_0051e99c(uVar2,0,0);
		//                                           }
		//                                           plVar4[4] = lVar1;
		//                                           if (*(uint *)(lVar8 + 0x18) < 2) {
		//                                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                             FUN_0051e99c(uVar2,0,0);
		//                                           }
		//                                           lVar8 = *(long *)(lVar8 + 0x28);
		//                                           if ((lVar8 != 0) &&
		//                                              (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)
		//                                                                           (*plVar4 + 0x40)),
		//                                              lVar1 == 0)) {
		//                                             uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                             FUN_0051e99c(uVar2,0,0);
		//                                           }
		//                                           if (*(uint *)(plVar4 + 3) < 2) {
		//                                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                             FUN_0051e99c(uVar2,0,0);
		//                                           }
		//                                           plVar4[5] = lVar8;
		//                                           if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                             FUN_0051ea2c(0);
		//                                           }
		//                                           uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                                             (plVar5,plVar4,
		//                                                              *(undefined8 *)(*plVar5 + 0x740));
		//                                           lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                           if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                                             FUN_0051ea2c();
		//                                           }
		//                                           if ((unaff_x20 != 0) &&
		//                                              (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                                             uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                             FUN_0051e99c(uVar2,0,0);
		//                                           }
		//                                           if (*(int *)(lVar8 + 0x18) == 0) {
		//                                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                             FUN_0051e99c(uVar2,0,0);
		//                                           }
		//                                           *(long *)(lVar8 + 0x20) = unaff_x20;
		//                                           plVar5 = (long *)FUN_007ca114(uVar2,lVar8,0);
		//                                           lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                           if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                             FUN_004eafa0(lVar8);
		//                                           }
		//                                           if (plVar5 != (long *)0x0) {
		//                                             plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                                             if (plVar4 == (long *)0x0) {
		//                                               FUN_005555dc(&stack0x00000008,
		//                                                            *(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 00746bf8 to 00746bfb has its CatchHandler @ 00747270 */
		//                                               uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00746bfc to 00746c07 has its CatchHandler @ 0074726c */
		//                     /* WARNING: Subroutine does not return */
		//                                               FUN_0051e99c(uVar2,0,0);
		//                                             }
		//                                             goto LAB_0074545c;
		//                                           }
		//                                         }
		//                                         plVar4 = (long *)0x0;
		//                                       }
		//                                       else {
		//                                         plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)
		//                                                                              PTR_DAT_01455258);
		//                                         FUN_00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//                                       }
		//                                     }
		//                                     else {
		//                                       plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)
		//                                                                            PTR_DAT_014344c8);
		//                                       FUN_0078a310(plVar4,0);
		//                                     }
		//                                   }
		//                                   else {
		//                                     plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)
		//                                                                          PTR_DAT_01449690);
		//                                     FUN_007cae90(plVar4,0);
		//                                   }
		//                                 }
		//                                 else {
		//                                   plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)
		//                                                                        PTR_DAT_01434f00);
		//                                   FUN_007c276c(plVar4,0);
		//                                 }
		//                               }
		//                               else {
		//                                 plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014233a8)
		//                                 ;
		//                                 FUN_007cdd90(plVar4,0);
		//                               }
		//                             }
		//                             else {
		//                               plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144d128);
		//                               FUN_007c364c(plVar4,0);
		//                             }
		//                           }
		//                           else {
		//                             plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144a238);
		//                             FUN_0078a5f8(plVar4,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143e180);
		//                           FUN_0078a464(plVar4,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143ec20);
		//                         FUN_007ca044(plVar4,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01425768);
		//                       FUN_0078a850(plVar4,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143e8c0);
		//                     FUN_007896d0(plVar4,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01429ff0);
		//                   FUN_007cdb58(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01459058);
		//                 FUN_007c3260(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01438238);
		//               FUN_007cd930(plVar4,0);
		//             }
		//           }
		//           else {
		//             plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01445090);
		//             FUN_007c2ecc(plVar4,0);
		//           }
		//         }
		//         else {
		//           plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144bf00);
		//           FUN_007cd708(plVar4,0);
		//         }
		//       }
		//       else {
		//         plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014524c8);
		//         FUN_007c2b10(plVar4,0);
		//       }
		//     }
		//     else {
		//       plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144e2c0);
		//       FUN_007c9c98(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143edb0);
		//     FUN_00789480(plVar4,0);
		//   }
		// LAB_0074545c:
		//   lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar8);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar4,lVar8);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar8);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x74AC5C
	private AndroidJavaObject getVideosClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$getVideosClient @ 0x74AC5C
		// // private AndroidJavaObject getVideosClient() { }
		//
		// void FUN_0074ac5c(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x74ac5c);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x74ADB8
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient$$.cctor @ 0x74ADB8
		// // private static void .cctor() { }
		//
		// void FUN_0074adb8(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x74adb8);
		//   (*pcVar1)();
		// }
	}
}
}
