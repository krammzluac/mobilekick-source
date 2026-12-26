// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4207 | Namespace: GooglePlayGames.BasicApi.Multiplayer | Type: MatchOutcome
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Multiplayer
{
public class MatchOutcome
{
	// Fields
	public const uint PlacementUnset = 0;
	private List<string> mParticipantIds; // 0x10
	private Dictionary<string, uint> mPlacements; // 0x18
	private Dictionary<string, MatchOutcome.ParticipantResult> mResults; // 0x20

	// Properties
	public List<string> ParticipantIds { get; }

	// Methods

	// RVA: 0xA24D94
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] MatchOutcome$$.ctor @ 0xA24D94
		// // public void .ctor() { }
		//
		// void FUN_00a24d94(ulong param_1)
		//
		// {
		//   uint uVar1;
		//   undefined8 uVar2;
		//   uint in_w9;
		//   long unaff_x19;
		//   long unaff_x20;
		//   uint unaff_w22;
		//   ulong unaff_x25;
		//   uint unaff_w26;
		//   long lVar3;
		//   long lVar4;
		//
		//   param_1 = param_1 & 0xffffffff;
		//   while( true ) {
		//     lVar3 = *(long *)(unaff_x19 + 0x18);
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar3 + 0x18) <= (uint)((int)unaff_x25 + (int)param_1)) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar4 = *(long *)(unaff_x20 + 0x18);
		//     uVar1 = *(uint *)(lVar3 + (-(unaff_x25 >> 0x1f & 1) & 0xfffffffc00000000 |
		//                               (unaff_x25 & 0xffffffff) << 2) + param_1 * 4 + 0x20);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar4 + 0x18) <= param_1) break;
		//     lVar3 = param_1 * 4;
		//     param_1 = param_1 - 1;
		//     *(uint *)(lVar4 + lVar3 + 0x20) = uVar1 >> (ulong)(unaff_w22 & 0x1f) | unaff_w26;
		//     unaff_w26 = uVar1 << (ulong)(in_w9 & 0x1f);
		//     if (param_1 == 0xffffffffffffffff) {
		//       FUN_00a22cdc();
		//       return;
		//     }
		//   }
		//   uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,0);
		// }
	}

	// RVA: 0xA24E54
	public void SetParticipantResult(string participantId, MatchOutcome.ParticipantResult result, uint placement) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] MatchOutcome$$SetParticipantResult @ 0xA24E54
		// // public void SetParticipantResult(string participantId, MatchOutcome.ParticipantResult result, uint placement) { }
		//
		// void FUN_00a24e54(ulong param_1)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar4;
		//   ulong unaff_x25;
		//   long lVar5;
		//
		//   param_1 = param_1 & 0xffffffff;
		//   while( true ) {
		//     lVar5 = *(long *)(unaff_x19 + 0x18);
		//     lVar4 = *(long *)(unaff_x20 + 0x18);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar5 + 0x18) <= (uint)((int)unaff_x25 + (int)param_1)) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     lVar1 = param_1 * 4;
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar4 + 0x18) <= param_1) break;
		//     lVar2 = param_1 * 4;
		//     param_1 = param_1 - 1;
		//     *(undefined4 *)(lVar4 + lVar2 + 0x20) =
		//          *(undefined4 *)
		//           (lVar5 + (-(unaff_x25 >> 0x1f & 1) & 0xfffffffc00000000 | (unaff_x25 & 0xffffffff) << 2) +
		//            lVar1 + 0x20);
		//     if (param_1 == 0xffffffffffffffff) {
		//       FUN_00a22cdc();
		//       return;
		//     }
		//   }
		//   uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar3,0,0);
		// }
	}

	// RVA: 0xA24F58
	public void SetParticipantResult(string participantId, MatchOutcome.ParticipantResult result) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] MatchOutcome$$SetParticipantResult @ 0xA24F58
		// // public void SetParticipantResult(string participantId, MatchOutcome.ParticipantResult result) { }
		//
		// undefined8 FUN_00a24f58(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long *unaff_x20;
		//
		//   lVar2 = *unaff_x20;
		//   if (*(long *)(*(long *)(lVar2 + 0xb8) + 8) == 0) {
		//     uVar1 = FUN_00b28a00(0);
		//     lVar2 = *unaff_x20;
		//     if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar2);
		//       lVar2 = *unaff_x20;
		//     }
		//     *(undefined8 *)(*(long *)(lVar2 + 0xb8) + 8) = uVar1;
		//   }
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar2);
		//     lVar2 = *unaff_x20;
		//   }
		//   return *(undefined8 *)(*(long *)(lVar2 + 0xb8) + 8);
		// }
	}

	// RVA: 0xA24F60
	public void SetParticipantResult(string participantId, uint placement) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] MatchOutcome$$SetParticipantResult @ 0xA24F60
		// // public void SetParticipantResult(string participantId, uint placement) { }
		//
		// undefined8 FUN_00a24f60(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long in_x9;
		//   long *unaff_x20;
		//
		//   if (*(long *)(in_x9 + 8) == 0) {
		//     uVar1 = FUN_00b28a00(0);
		//     param_1 = *unaff_x20;
		//     if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//       FUN_005013d0(param_1);
		//       param_1 = *unaff_x20;
		//     }
		//     *(undefined8 *)(*(long *)(param_1 + 0xb8) + 8) = uVar1;
		//   }
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0(param_1);
		//     param_1 = *unaff_x20;
		//   }
		//   return *(undefined8 *)(*(long *)(param_1 + 0xb8) + 8);
		// }
	}

	// RVA: 0xA1DC5C
	public List<string> get_ParticipantIds() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] MatchOutcome$$get_ParticipantIds @ 0xA1DC5C
		// // public List<string> get_ParticipantIds() { }
		//
		// int FUN_00a1dc5c(long param_1)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   bool bVar3;
		//   bool bVar4;
		//   byte bVar5;
		//   byte bVar6;
		//   byte bVar7;
		//   undefined1 uVar8;
		//   char cVar9;
		//   char cVar10;
		//   undefined2 uVar11;
		//   short sVar12;
		//   short sVar13;
		//   uint uVar14;
		//   uint uVar15;
		//   int iVar16;
		//   int iVar17;
		//   uint uVar18;
		//   undefined4 uVar19;
		//   undefined8 uVar20;
		//   ulong uVar21;
		//   long lVar22;
		//   long lVar23;
		//   long in_x9;
		//   uint in_w10;
		//   int in_w11;
		//   int iVar24;
		//   int in_w12;
		//   byte *pbVar25;
		//   int iVar26;
		//   int unaff_w20;
		//   int unaff_w21;
		//   long unaff_x22;
		//   long unaff_x25;
		//   long lVar27;
		//   long lVar28;
		//   int unaff_w27;
		//   long unaff_x29;
		//   undefined1 *in_stack_00000008;
		//   undefined1 *in_stack_00000010;
		//   uint uStack000000000000001c;
		//   int iStack0000000000000024;
		//   byte *pbStack0000000000000028;
		//   int iStack0000000000000030;
		//   int iStack0000000000000034;
		//   int iStack0000000000000038;
		//   int iStack000000000000003c;
		//   undefined4 uStack0000000000000040;
		//   int iStack0000000000000044;
		//   int iStack0000000000000048;
		//   int iStack000000000000004c;
		//   long in_stack_00000050;
		//   uint uStack0000000000000058;
		//   int iStack000000000000005c;
		//   int iStack0000000000000064;
		//   byte *pbStack0000000000000068;
		//   int iStack0000000000000074;
		//   uint uStack0000000000000078;
		//   undefined4 uStack000000000000007c;
		//   int iStack0000000000000080;
		//   int iStack0000000000000084;
		//   int iStack0000000000000088;
		//   int iStack000000000000008c;
		//   long in_stack_00000090;
		//
		//   _iStack0000000000000080 = 0;
		//   uStack000000000000007c = 0;
		//   pbStack0000000000000028 = (byte *)0x0;
		//   _iStack0000000000000030 = 0;
		//   iStack0000000000000064 = 0;
		//   iStack0000000000000074 = 0;
		//   iStack0000000000000024 = 0;
		//   iVar16 = 5;
		//   *(int *)(unaff_x29 + -0x70) = in_w12;
		//   *(int *)(unaff_x29 + -0x6c) = unaff_w27;
		//   uStack000000000000001c = in_w10;
		//   iStack0000000000000038 = in_w11;
		// LAB_00a1eb94:
		//   iVar17 = in_w12;
		//   iVar24 = unaff_w21;
		//   lVar22 = unaff_x22;
		//   *(long *)(unaff_x29 + -0x60) = param_1;
		//   *(long *)(unaff_x29 + -0x58) = unaff_x25;
		//   puVar2 = PTR_DAT_01433cb0;
		//   uVar15 = *(uint *)(unaff_x29 + -100);
		//   iVar26 = unaff_w27;
		//   unaff_x22 = lVar22;
		//   unaff_w21 = iVar24;
		//   if (iVar17 < iVar24) {
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar17,0);
		//     lVar23 = *(long *)puVar2;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar21 = FUN_00a1c938(uVar11,uVar15);
		//     if ((uVar21 & 1) == 0) goto LAB_00a1ec34;
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     in_w12 = iVar17 + 1;
		//     goto LAB_00a1ec28;
		//   }
		// LAB_00a1ec34:
		//   for (; iVar26 < unaff_w20; iVar26 = iVar26 + 1) {
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar22,iVar26,0);
		//     lVar23 = *(long *)puVar2;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar21 = FUN_00a1c938(uVar11,uVar15);
		//     if ((uVar21 & 1) == 0) {
		//       bVar4 = true;
		//       goto LAB_00a1ec94;
		//     }
		//   }
		//   bVar4 = false;
		// LAB_00a1ec94:
		//   unaff_w27 = iVar26;
		//   if (iVar24 <= iVar17) {
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//     iStack000000000000008c = iStack0000000000000084;
		//     lVar27 = 0;
		//     unaff_x25 = in_x9;
		//     iVar1 = unaff_w20;
		//     unaff_w21 = iStack0000000000000080;
		//     in_w12 = iStack0000000000000088;
		//     lVar23 = in_x9;
		// joined_r0x00a1ee3c:
		//     in_x9 = lVar27;
		//     if (lVar23 == 0) goto LAB_00a1ee40;
		//     goto LAB_00a1eb94;
		//   }
		//   *(int *)(unaff_x29 + -0x68) = unaff_w20;
		//   in_w12 = iVar17;
		//   if (!bVar4) {
		//     unaff_x22 = *(long *)(unaff_x29 + -0x60);
		//     unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//     iVar1 = *(int *)(unaff_x29 + -0x68);
		//     param_1 = 0;
		//     *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//     lVar27 = in_x9;
		//     unaff_w20 = iStack0000000000000044;
		//     iStack000000000000005c = iStack0000000000000048;
		//     unaff_w27 = iStack000000000000004c;
		//     lVar23 = unaff_x22;
		//     goto joined_r0x00a1ee3c;
		//   }
		//   *(long *)(unaff_x29 + -0x80) = in_x9;
		//   if (*(int *)(unaff_x29 + -0x70) < iVar17) {
		//     unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//     if (iVar26 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//     unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//     if (iVar26 < unaff_w20) {
		//       while( true ) {
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar12 = FUN_00bd4a18(unaff_x25,iVar17,0);
		//         if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar13 = FUN_00bd4a18(lVar22,iVar26,0);
		//         unaff_w27 = iVar26;
		//         in_w12 = iVar17;
		//         if (sVar12 != sVar13) break;
		//         iVar26 = iVar26 + 1;
		//         iVar17 = iVar17 + 1;
		//         unaff_w27 = iVar26;
		//         in_w12 = iVar17;
		//         if ((unaff_w20 <= iVar26) || (iVar24 <= iVar17)) break;
		//       }
		//     }
		//     in_x9 = *(long *)(unaff_x29 + -0x80);
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     if ((unaff_w27 != unaff_w20) && (unaff_x25 = *(long *)(unaff_x29 + -0x58), in_w12 != iVar24)) {
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       iVar1 = *(int *)(unaff_x29 + -0x70);
		//       iVar26 = unaff_w27 + -1;
		//       iVar17 = in_w12;
		//       do {
		//         iVar17 = iVar17 + -1;
		//         if (iVar17 <= iVar1) break;
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x25,iVar17,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//       } while (cVar10 == '\x01');
		//       do {
		//         if (iVar26 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dcdc;
		//         if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(lVar22,iVar26,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//         if (cVar10 != '\x01') goto LAB_00a1dcdc;
		//         iVar26 = iVar26 + -1;
		//       } while( true );
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   unaff_x25 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1dda4:
		//   if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = iVar16;
		//   uVar11 = FUN_00bd4a18(unaff_x25,iVar17,0);
		//   uStack0000000000000078 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(lVar22,iVar26,0);
		//   uVar14 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//   iStack0000000000000074 = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000078);
		//   unaff_w27 = iVar26;
		//   if (iStack0000000000000074 == 0) {
		// LAB_00a1de48:
		//     *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//   }
		//   else {
		//     if (-1 < *(int *)(in_stack_00000050 + 0x28)) {
		//       uStack0000000000000078 =
		//            FUN_00a1c704(in_stack_00000090,*(int *)(in_stack_00000050 + 0x28),iStack0000000000000074,
		//                         uVar15);
		//       goto LAB_00a1de48;
		//     }
		//     lVar23 = *(long *)(in_stack_00000050 + 0x30);
		//     *(long *)(unaff_x29 + -0x78) = lVar23;
		//     if (lVar23 == 0) {
		//       param_1 = *(long *)(unaff_x29 + -0x60);
		//       iVar16 = *(int *)(unaff_x29 + -0x84);
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       in_w12 = iVar17 + 1;
		//       goto LAB_00a1eb94;
		//     }
		//   }
		//   iStack0000000000000064 = FUN_00a1c5d0(in_stack_00000090,uVar14);
		//   in_w12 = iVar17;
		//   if (iStack0000000000000064 == 0) {
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   else if ((int)uStack0000000000000058 < 0) {
		//     pbStack0000000000000068 = pbStack0000000000000028;
		//     if (pbStack0000000000000028 == (byte *)0x0) {
		//       param_1 = *(long *)(unaff_x29 + -0x60);
		//       iVar16 = *(int *)(unaff_x29 + -0x84);
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       pbStack0000000000000028 = (byte *)0x0;
		//       iVar26 = iVar26 + 1;
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   else {
		//     uVar14 = FUN_00a1c704(in_stack_00000090,uStack0000000000000058,iStack0000000000000064,uVar15);
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   bVar5 = FUN_00a1ba98(in_stack_00000090,uStack0000000000000078);
		//   bVar6 = FUN_00a1ba98(in_stack_00000090);
		//   if (bVar5 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((uVar15 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = iVar17 - iStack000000000000008c;
		//       if (in_x9 != 0) {
		//         iStack0000000000000038 = iStack0000000000000088 - iStack0000000000000084;
		//       }
		//       uVar15 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       lVar23 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       iVar16 = FUN_00a19bf4(uStack0000000000000078);
		//       _iStack0000000000000030 =
		//            CONCAT44(iStack0000000000000034,(uVar15 & 0xff) << (ulong)(iVar16 + 8U & 0x1f));
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     in_w12 = iVar17 + 1;
		//   }
		//   iVar16 = *(int *)(unaff_x29 + -0x84);
		//   if (bVar6 == 6) {
		//     if ((iVar16 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = iVar26 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar15 = FUN_00a1bb50(in_stack_00000090,uVar14);
		//       lVar22 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar22 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar22 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar22);
		//       }
		//       iVar17 = FUN_00a19bf4(uVar14);
		//       _iStack0000000000000030 =
		//            CONCAT44((uVar15 & 0xff) << (ulong)(iVar17 + 8U & 0x1f),iStack0000000000000030);
		//     }
		//     iVar26 = iVar26 + 1;
		//     uStack0000000000000058 = uVar14;
		//   }
		//   else if (bVar5 != 6) {
		//     if (iStack0000000000000074 == 0) {
		//       lVar23 = FUN_00a1be8c(in_stack_00000090,*(undefined8 *)(unaff_x29 + -0x58),in_w12,iVar24);
		//     }
		//     else {
		//       lVar23 = 0;
		//     }
		//     if (*(long *)(unaff_x29 + -0x78) == 0) {
		//       if (lVar23 != 0) {
		//         if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar27 = *(long *)(lVar23 + 0x28);
		//         iVar16 = *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//         if (lVar27 == 0) {
		//           if (*(long *)(unaff_x29 + -0x80) == 0) {
		//             in_x9 = *(long *)(unaff_x29 + -0x58);
		//             if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             unaff_x25 = *(long *)(lVar23 + 0x20);
		//             uVar19 = *(undefined4 *)(unaff_x29 + -0x70);
		//             iStack0000000000000088 = iVar17 + *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//             if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             unaff_w21 = FUN_00bd47c8(unaff_x25,0);
		//             param_1 = *(long *)(unaff_x29 + -0x60);
		//             unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//             _iStack0000000000000080 = CONCAT44(iStack000000000000008c,iVar24);
		//             iVar16 = *(int *)(unaff_x29 + -0x84);
		//             *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//             iStack000000000000008c = 0;
		//             uStack000000000000007c = uVar19;
		//             in_w12 = 0;
		//             goto LAB_00a1eb94;
		//           }
		//           *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//         }
		//         else {
		//           uVar15 = 0;
		//           *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//           while( true ) {
		//             if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar27 + 0x18) <= (int)uVar15) break;
		//             lVar27 = *(long *)(lVar23 + 0x28);
		//             if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar28 = (long)(int)uVar15;
		//             if (*(uint *)(lVar27 + 0x18) <= uVar15) {
		//               uVar20 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar20,0,0);
		//             }
		//             uVar15 = uVar15 + 1;
		//             *(undefined1 *)(lVar28 + *(long *)(unaff_x29 + -0x78)) =
		//                  *(undefined1 *)(lVar27 + lVar28 + 0x20);
		//             lVar27 = *(long *)(lVar23 + 0x28);
		//           }
		//           *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//           *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//         }
		//         goto LAB_00a1e268;
		//       }
		//       pbVar25 = *(byte **)(in_stack_00000050 + 0x18);
		//       *pbVar25 = bVar5;
		//       bVar7 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       *(byte **)(unaff_x29 + -0x78) = pbVar25;
		//       pbVar25[1] = bVar7;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//         uVar8 = FUN_00a1bc08(in_stack_00000090,uStack0000000000000078,iStack0000000000000074);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar8;
		//       }
		//       if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		// LAB_00a1e744:
		//         bVar4 = false;
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar8 = FUN_00a19bf4(uStack0000000000000078);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 3) = uVar8;
		//         if (uVar15 < 4) goto LAB_00a1e744;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         if ((uStack0000000000000078 & 0xffff) < 0x3041) goto LAB_00a1e744;
		//         if ((uStack0000000000000078 + 0x9a & 0xffff) < 0x38) {
		//           bVar4 = true;
		//         }
		//         else {
		//           uVar18 = uStack0000000000000078 >> 8 & 0xff;
		//           if (0x32 < uVar18) goto LAB_00a1e744;
		//           if ((uStack0000000000000078 & 0xffff) < 0x309d) {
		//             bVar4 = 0x3098 < (uStack0000000000000078 & 0xffff);
		//           }
		//           else {
		//             if (uVar18 < 0x31) {
		//               bVar4 = (uStack0000000000000078 & 0xffff) != 0x30fb;
		//               goto LAB_00a1e748;
		//             }
		//             bVar4 = 0x2e < (uStack0000000000000078 - 0x32d0 & 0xffff);
		//           }
		//           bVar4 = !bVar4;
		//         }
		//       }
		// LAB_00a1e748:
		//       if (1 < bVar5) {
		//         *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//       }
		//       iVar16 = 1;
		//     }
		//     else {
		//       iVar16 = 1;
		// LAB_00a1e268:
		//       bVar4 = false;
		//       uVar15 = *(uint *)(unaff_x29 + -0x84);
		//     }
		//     if (iStack0000000000000064 == 0) {
		//       lVar23 = FUN_00a1be8c(in_stack_00000090,lVar22,iVar26,*(undefined4 *)(unaff_x29 + -0x68));
		//     }
		//     else {
		//       lVar23 = 0;
		//     }
		//     if (pbStack0000000000000068 == (byte *)0x0) {
		//       if (lVar23 == 0) {
		//         pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//         *pbStack0000000000000068 = bVar6;
		//         bVar5 = FUN_00a1bb50(in_stack_00000090,uVar14);
		//         pbStack0000000000000068[1] = bVar5;
		//         if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar15)) {
		//           bVar5 = FUN_00a1bc08(in_stack_00000090,uVar14,iStack0000000000000064);
		//           pbStack0000000000000068[2] = bVar5;
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         if (uVar15 < 3) {
		// LAB_00a1e978:
		//           bVar3 = false;
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           bVar5 = FUN_00a19bf4(uVar14);
		//           pbStack0000000000000068[3] = bVar5;
		//           if (uVar15 < 4) goto LAB_00a1e978;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if ((uVar14 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//           if ((uVar14 + 0x9a & 0xffff) < 0x38) {
		//             bVar3 = true;
		//           }
		//           else {
		//             uVar18 = uVar14 >> 8 & 0xff;
		//             if (0x32 < uVar18) goto LAB_00a1e978;
		//             if ((uVar14 & 0xffff) < 0x309d) {
		//               bVar3 = 0x3098 < (uVar14 & 0xffff);
		//             }
		//             else {
		//               if (uVar18 < 0x31) {
		//                 bVar3 = (uVar14 & 0xffff) != 0x30fb;
		//                 goto LAB_00a1e97c;
		//               }
		//               bVar3 = 0x2e < (uVar14 - 0x32d0 & 0xffff);
		//             }
		//             bVar3 = !bVar3;
		//           }
		//         }
		// LAB_00a1e97c:
		//         if (1 < bVar6) {
		//           uStack0000000000000058 = uVar14;
		//         }
		//         goto LAB_00a1e2ac;
		//       }
		//       if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar27 = *(long *)(lVar23 + 0x28);
		//       unaff_w27 = iVar26 + *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//       if (lVar27 == 0) {
		//         if (*(long *)(unaff_x29 + -0x60) == 0) {
		//           if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           unaff_x22 = *(long *)(lVar23 + 0x20);
		//           iStack0000000000000044 = *(int *)(unaff_x29 + -0x68);
		//           iStack000000000000004c = iVar26 + *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//           if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           unaff_w20 = FUN_00bd47c8(unaff_x22,0);
		//           iVar16 = *(int *)(unaff_x29 + -0x84);
		//           unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//           iStack0000000000000048 = iStack000000000000005c;
		//           uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//           *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//           in_x9 = *(long *)(unaff_x29 + -0x80);
		//           iStack000000000000005c = 0;
		//           param_1 = lVar22;
		//           unaff_w27 = 0;
		//           goto LAB_00a1eb94;
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         bVar3 = false;
		//         pbStack0000000000000068 = (byte *)0x0;
		//       }
		//       else {
		//         uVar15 = 0;
		//         pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//         while( true ) {
		//           if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar27 + 0x18) <= (int)uVar15) break;
		//           lVar27 = *(long *)(lVar23 + 0x28);
		//           if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar28 = (long)(int)uVar15;
		//           if (*(uint *)(lVar27 + 0x18) <= uVar15) {
		//             uVar20 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar20,0,0);
		//           }
		//           uVar15 = uVar15 + 1;
		//           pbStack0000000000000068[lVar28] = *(byte *)(lVar27 + lVar28 + 0x20);
		//           lVar27 = *(long *)(lVar23 + 0x28);
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         bVar3 = false;
		//         uStack0000000000000058 = 0xffffffff;
		//         pbStack0000000000000028 = pbStack0000000000000068;
		//       }
		//     }
		//     else {
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       bVar3 = false;
		// LAB_00a1e2ac:
		//       unaff_w27 = iVar26 + 1;
		//     }
		//     in_w12 = iVar16 + in_w12;
		//     if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//       iVar16 = in_w12 - iVar24;
		//       while (iVar16 < 0 != SBORROW4(in_w12,iVar24)) {
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x25,in_w12,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//         if (cVar10 != '\x01') break;
		//         cVar10 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//         if (cVar10 == '\0') {
		//           cVar10 = '\x02';
		//           *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x25,in_w12,0);
		//         cVar9 = FUN_00a1bc08(in_stack_00000090,uVar11,0);
		//         in_w12 = in_w12 + 1;
		//         *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar9 + cVar10;
		//         iVar16 = in_w12 - iVar24;
		//       }
		//       if (unaff_w27 < *(int *)(unaff_x29 + -0x68)) {
		//         do {
		//           if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(lVar22,unaff_w27,0);
		//           cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//           if (cVar10 != '\x01') break;
		//           bVar5 = pbStack0000000000000068[2];
		//           if (bVar5 == 0) {
		//             bVar5 = 2;
		//             pbStack0000000000000068[2] = 2;
		//           }
		//           if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(lVar22,unaff_w27,0);
		//           cVar10 = FUN_00a1bc08(in_stack_00000090,uVar11,0);
		//           iVar16 = *(int *)(unaff_x29 + -0x68);
		//           pbStack0000000000000068[2] = cVar10 + bVar5;
		//           unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//           unaff_w27 = unaff_w27 + 1;
		//         } while (unaff_w27 < iVar16);
		//       }
		//     }
		//     pbVar25 = *(byte **)(unaff_x29 + -0x78);
		//     unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//     if ((uint)*pbVar25 - (uint)*pbStack0000000000000068 != 0) {
		//       return (uint)*pbVar25 - (uint)*pbStack0000000000000068;
		//     }
		//     if ((uint)pbVar25[1] - (uint)pbStack0000000000000068[1] != 0) {
		//       return (uint)pbVar25[1] - (uint)pbStack0000000000000068[1];
		//     }
		//     in_x9 = *(long *)(unaff_x29 + -0x80);
		//     iVar16 = 1;
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     if (uVar15 == 1) goto LAB_00a1eb94;
		//     iVar26 = unaff_w27;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) != 0) ||
		//        ((uint)pbVar25[2] - (uint)pbStack0000000000000068[2] == 0)) {
		//       in_x9 = *(long *)(unaff_x29 + -0x80);
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       iVar16 = 2;
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       param_1 = *(long *)(unaff_x29 + -0x60);
		//       if (*(int *)(unaff_x29 + -0x84) == 2) goto LAB_00a1eb94;
		//       if ((uint)pbVar25[3] - (uint)pbStack0000000000000068[3] == 0) {
		//         in_x9 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         iVar16 = 3;
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//         if ((bool)(bVar4 ^ bVar3)) {
		//           unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//           param_1 = *(long *)(unaff_x29 + -0x60);
		//           if ((uStack000000000000001c & 1) != 0) {
		//             return -1;
		//           }
		//           iStack0000000000000024 = -1;
		//           if (bVar4) {
		//             iStack0000000000000024 = 1;
		//           }
		//           in_x9 = *(long *)(unaff_x29 + -0x80);
		//           iVar16 = 3;
		//           goto LAB_00a1ec28;
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         in_x9 = *(long *)(unaff_x29 + -0x80);
		//         iVar16 = *(int *)(unaff_x29 + -0x84);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         if (!bVar4) goto LAB_00a1eb94;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar15 = FUN_00a1a0c8(uStack0000000000000078);
		//         uVar18 = FUN_00a1a0c8(uVar14);
		//         puVar2 = PTR_DAT_01433cb0;
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         if (((uVar15 ^ uVar18) & 1) == 0) {
		//           if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar15 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//           iVar16 = 4;
		//           if (iStack0000000000000074 == 3) {
		//             iVar16 = 5;
		//           }
		//           iVar26 = 3;
		//           if (uVar15 == 0 && iStack0000000000000074 != 0) {
		//             iVar26 = iVar16;
		//           }
		//           iVar16 = 4;
		//           if (iStack0000000000000064 == 3) {
		//             iVar16 = 5;
		//           }
		//           iVar17 = 3;
		//           if (uVar15 == 0 && iStack0000000000000064 != 0) {
		//             iVar17 = iVar16;
		//           }
		//           iVar24 = iVar26 - iVar17;
		//           if (iVar26 - iVar17 == 0) {
		//             if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar15 = uStack0000000000000078 - 0x3041 & 0xffff;
		//             if (uVar15 < 0x54 == (uVar14 - 0x3041 & 0xffff) < 0x54) {
		//               if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar19 = *(undefined4 *)(unaff_x29 + -100);
		//               uVar15 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar19);
		//               uVar14 = FUN_00a1be04(uVar14 & 0xffff,uVar19);
		//               in_x9 = *(long *)(unaff_x29 + -0x80);
		//               iVar16 = *(int *)(unaff_x29 + -0x84);
		//               unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//               param_1 = *(long *)(unaff_x29 + -0x60);
		//               if (((uVar15 ^ uVar14) & 1) == 0) goto LAB_00a1eb94;
		//               iVar24 = 1;
		//               if ((uVar15 & 1) != 0) {
		//                 iVar24 = -1;
		//               }
		//             }
		//             else {
		//               iVar24 = -1;
		//               if (uVar15 < 0x54) {
		//                 iVar24 = 1;
		//               }
		//             }
		//           }
		//         }
		//         else {
		//           iVar24 = 1;
		//           if ((uVar15 & 1) != 0) {
		//             iVar24 = -1;
		//           }
		//         }
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         in_x9 = *(long *)(unaff_x29 + -0x80);
		//         iVar16 = 3;
		//         iStack0000000000000024 = iVar24;
		//       }
		//       else {
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         in_x9 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         iVar16 = 2;
		//         iStack0000000000000024 = (uint)pbVar25[3] - (uint)pbStack0000000000000068[3];
		//       }
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       if ((uStack000000000000001c & 1) != 0) {
		//         return -1;
		//       }
		//       goto LAB_00a1eb94;
		//     }
		//     unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     if ((uStack000000000000001c & 1) != 0) {
		//       return -1;
		//     }
		//     iVar16 = 1;
		//     if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//       iVar16 = 2;
		//     }
		//     in_x9 = *(long *)(unaff_x29 + -0x80);
		//     iStack0000000000000024 = (uint)pbVar25[2] - (uint)pbStack0000000000000068[2];
		//     goto LAB_00a1ec28;
		//   }
		//   param_1 = *(long *)(unaff_x29 + -0x60);
		//   unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//   in_x9 = *(long *)(unaff_x29 + -0x80);
		//   unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//   unaff_w27 = iVar26;
		//   if (iVar16 != 5) goto LAB_00a1eb94;
		//   bVar4 = iStack0000000000000030 != iStack0000000000000034;
		//   iVar16 = 0;
		//   if (bVar4) {
		//     iVar16 = iStack0000000000000034;
		//   }
		//   iVar17 = 0;
		//   if (bVar4) {
		//     iVar17 = iStack0000000000000030;
		//   }
		//   _iStack0000000000000030 = CONCAT44(iVar16,iVar17);
		//   if (!bVar4) {
		//     iStack000000000000003c = -1;
		//     iStack0000000000000038 = -1;
		//   }
		//   iVar16 = 4;
		//   if (!bVar4) {
		//     iVar16 = 5;
		//   }
		// LAB_00a1ec28:
		//   unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//   unaff_w27 = iVar26;
		//   goto LAB_00a1eb94;
		// LAB_00a1dcdc:
		//   if (iVar17 <= iVar1) goto LAB_00a1dd10;
		//   if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(unaff_x25,iVar17,0);
		//   uVar21 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//   if ((uVar21 & 1) != 0) goto LAB_00a1dd10;
		//   iVar17 = iVar17 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar1 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar1 < iVar26; iVar26 = iVar26 + -1) {
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar22,iVar26,0);
		//     uVar21 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//     if ((uVar21 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = in_w12;
		//   *(int *)(unaff_x29 + -0x6c) = unaff_w27;
		//   uVar15 = *(uint *)(unaff_x29 + -100);
		//   in_x9 = *(long *)(unaff_x29 + -0x80);
		//   goto LAB_00a1dda4;
		// LAB_00a1ee40:
		//   *(int *)(unaff_x29 + -0x84) = iVar16;
		//   puVar2 = PTR_DAT_01439928;
		//   iVar16 = iStack0000000000000024;
		//   if (iVar26 < iVar1) {
		//     lVar23 = *(long *)(unaff_x29 + -0x58);
		//     if ((((iVar24 <= iVar17) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//         (uVar15 = *(uint *)(unaff_x29 + -100), (uVar15 >> 1 & 1) != 0)) ||
		//        (iStack0000000000000024 == 0)) goto LAB_00a1efdc;
		//     do {
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar23,iVar17,0);
		//       lVar23 = *(long *)puVar2;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       uVar21 = FUN_00a19de8(uVar11);
		//       if ((uVar21 & 1) == 0) goto LAB_00a1efd8;
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar22,iVar26,0);
		//       lVar23 = *(long *)puVar2;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       uVar21 = FUN_00a19de8(uVar11);
		//       if ((uVar21 & 1) == 0) goto LAB_00a1efd8;
		//       if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar17,0);
		//       uVar19 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//       uVar14 = FUN_00a1bc08(in_stack_00000090,uVar19,iStack0000000000000074);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar22,iVar26,0);
		//       uVar19 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//       bVar5 = FUN_00a1bc08(in_stack_00000090,uVar19,iStack0000000000000064);
		//       iVar16 = (uVar14 & 0xff) - (uint)bVar5;
		//       if (iVar16 != 0) goto LAB_00a1efd8;
		//       lVar23 = *(long *)(unaff_x29 + -0x58);
		//       iVar26 = iVar26 + 1;
		//       iVar17 = iVar17 + 1;
		//       if (iVar1 <= iVar26) break;
		//       iStack0000000000000074 = 0;
		//       iStack0000000000000064 = 0;
		//       iVar16 = 0;
		//     } while (iVar17 < iVar24);
		//   }
		//   else {
		// LAB_00a1efd8:
		//     lVar23 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//     if ((*(int *)(unaff_x29 + -0x84) == 1) && (iVar16 != 0)) {
		//       for (; iVar17 < iVar24; iVar17 = iVar17 + 1) {
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(lVar23,iVar17,0);
		//         lVar23 = *(long *)puVar2;
		//         if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar23);
		//         }
		//         uVar21 = FUN_00a19de8(uVar11);
		//         if ((uVar21 & 1) == 0) break;
		//         lVar23 = *(long *)(unaff_x29 + -0x58);
		//       }
		//       do {
		//         if (iVar1 <= iVar26) break;
		//         if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(lVar22,iVar26,0);
		//         lVar23 = *(long *)puVar2;
		//         if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar23);
		//         }
		//         uVar21 = FUN_00a19de8(uVar11);
		//         if ((uVar21 & 1) == 0) break;
		//         iVar26 = iVar26 + 1;
		//       } while( true );
		//     }
		//     if (iVar16 != 0) goto LAB_00a1f11c;
		//   }
		//   if ((iStack000000000000003c < 0) || (-1 < iStack0000000000000038)) {
		//     if ((iStack000000000000003c < 0) && (-1 < iStack0000000000000038)) {
		//       iVar16 = 1;
		//     }
		//     else {
		//       iVar16 = iStack0000000000000038 - iStack000000000000003c;
		//       if (iVar16 == 0) {
		//         iVar16 = iStack0000000000000030 - iStack0000000000000034;
		//         if (iVar16 == 0) {
		//           if (iVar26 == iVar1) {
		//             *in_stack_00000010 = 1;
		//           }
		//           if (iVar17 == iVar24) {
		//             iVar16 = 0;
		//             *in_stack_00000008 = 1;
		//           }
		//           else {
		//             iVar16 = 0;
		//           }
		//         }
		//       }
		//     }
		//   }
		//   else {
		//     iVar16 = -1;
		//   }
		// LAB_00a1f11c:
		//   if (iVar17 == iVar24) {
		//     if (iVar26 != iVar1) {
		//       iVar16 = -1;
		//     }
		//   }
		//   else {
		//     iVar16 = 1;
		//   }
		//   return iVar16;
		// }
	}

	// RVA: 0xA1DC64
	public MatchOutcome.ParticipantResult GetResultFor(string participantId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] MatchOutcome$$GetResultFor @ 0xA1DC64
		// // public MatchOutcome.ParticipantResult GetResultFor(string participantId) { }
		//
		// int FUN_00a1dc64(long param_1)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   bool bVar3;
		//   bool bVar4;
		//   byte bVar5;
		//   byte bVar6;
		//   byte bVar7;
		//   undefined1 uVar8;
		//   char cVar9;
		//   char cVar10;
		//   undefined2 uVar11;
		//   short sVar12;
		//   short sVar13;
		//   uint uVar14;
		//   uint uVar15;
		//   int iVar16;
		//   int iVar17;
		//   uint uVar18;
		//   undefined4 uVar19;
		//   undefined8 uVar20;
		//   ulong uVar21;
		//   long lVar22;
		//   long lVar23;
		//   long in_x9;
		//   uint in_w10;
		//   int in_w11;
		//   int iVar24;
		//   int in_w12;
		//   byte *pbVar25;
		//   int iVar26;
		//   int unaff_w20;
		//   int unaff_w21;
		//   long unaff_x22;
		//   long unaff_x25;
		//   long lVar27;
		//   long lVar28;
		//   int unaff_w27;
		//   long unaff_x29;
		//   undefined1 *in_stack_00000008;
		//   undefined1 *in_stack_00000010;
		//   uint uStack000000000000001c;
		//   int iStack0000000000000024;
		//   byte *pbStack0000000000000028;
		//   int iStack0000000000000030;
		//   int iStack0000000000000034;
		//   int iStack0000000000000038;
		//   int iStack000000000000003c;
		//   undefined4 uStack0000000000000040;
		//   int iStack0000000000000044;
		//   int iStack0000000000000048;
		//   int iStack000000000000004c;
		//   long in_stack_00000050;
		//   uint uStack0000000000000058;
		//   int iStack000000000000005c;
		//   int iStack0000000000000064;
		//   byte *pbStack0000000000000068;
		//   int iStack0000000000000074;
		//   uint uStack0000000000000078;
		//   undefined4 uStack000000000000007c;
		//   int iStack0000000000000080;
		//   int iStack0000000000000084;
		//   int iStack0000000000000088;
		//   int iStack000000000000008c;
		//   long in_stack_00000090;
		//
		//   pbStack0000000000000028 = (byte *)0x0;
		//   _iStack0000000000000030 = 0;
		//   iStack0000000000000064 = 0;
		//   iStack0000000000000074 = 0;
		//   iStack0000000000000024 = 0;
		//   iVar16 = 5;
		//   *(int *)(unaff_x29 + -0x70) = in_w12;
		//   *(int *)(unaff_x29 + -0x6c) = unaff_w27;
		//   uStack000000000000001c = in_w10;
		//   iStack0000000000000038 = in_w11;
		// LAB_00a1eb94:
		//   iVar17 = in_w12;
		//   iVar24 = unaff_w21;
		//   lVar22 = unaff_x22;
		//   *(long *)(unaff_x29 + -0x60) = param_1;
		//   *(long *)(unaff_x29 + -0x58) = unaff_x25;
		//   puVar2 = PTR_DAT_01433cb0;
		//   uVar15 = *(uint *)(unaff_x29 + -100);
		//   iVar26 = unaff_w27;
		//   unaff_x22 = lVar22;
		//   unaff_w21 = iVar24;
		//   if (iVar17 < iVar24) {
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar17,0);
		//     lVar23 = *(long *)puVar2;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar21 = FUN_00a1c938(uVar11,uVar15);
		//     if ((uVar21 & 1) == 0) goto LAB_00a1ec34;
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     in_w12 = iVar17 + 1;
		//     goto LAB_00a1ec28;
		//   }
		// LAB_00a1ec34:
		//   for (; iVar26 < unaff_w20; iVar26 = iVar26 + 1) {
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar22,iVar26,0);
		//     lVar23 = *(long *)puVar2;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar21 = FUN_00a1c938(uVar11,uVar15);
		//     if ((uVar21 & 1) == 0) {
		//       bVar4 = true;
		//       goto LAB_00a1ec94;
		//     }
		//   }
		//   bVar4 = false;
		// LAB_00a1ec94:
		//   unaff_w27 = iVar26;
		//   if (iVar24 <= iVar17) {
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//     iStack000000000000008c = iStack0000000000000084;
		//     lVar27 = 0;
		//     unaff_x25 = in_x9;
		//     iVar1 = unaff_w20;
		//     unaff_w21 = iStack0000000000000080;
		//     in_w12 = iStack0000000000000088;
		//     lVar23 = in_x9;
		// joined_r0x00a1ee3c:
		//     in_x9 = lVar27;
		//     if (lVar23 == 0) goto LAB_00a1ee40;
		//     goto LAB_00a1eb94;
		//   }
		//   *(int *)(unaff_x29 + -0x68) = unaff_w20;
		//   in_w12 = iVar17;
		//   if (!bVar4) {
		//     unaff_x22 = *(long *)(unaff_x29 + -0x60);
		//     unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//     iVar1 = *(int *)(unaff_x29 + -0x68);
		//     param_1 = 0;
		//     *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//     lVar27 = in_x9;
		//     unaff_w20 = iStack0000000000000044;
		//     iStack000000000000005c = iStack0000000000000048;
		//     unaff_w27 = iStack000000000000004c;
		//     lVar23 = unaff_x22;
		//     goto joined_r0x00a1ee3c;
		//   }
		//   *(long *)(unaff_x29 + -0x80) = in_x9;
		//   if (*(int *)(unaff_x29 + -0x70) < iVar17) {
		//     unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//     if (iVar26 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//     unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//     if (iVar26 < unaff_w20) {
		//       while( true ) {
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar12 = FUN_00bd4a18(unaff_x25,iVar17,0);
		//         if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar13 = FUN_00bd4a18(lVar22,iVar26,0);
		//         unaff_w27 = iVar26;
		//         in_w12 = iVar17;
		//         if (sVar12 != sVar13) break;
		//         iVar26 = iVar26 + 1;
		//         iVar17 = iVar17 + 1;
		//         unaff_w27 = iVar26;
		//         in_w12 = iVar17;
		//         if ((unaff_w20 <= iVar26) || (iVar24 <= iVar17)) break;
		//       }
		//     }
		//     in_x9 = *(long *)(unaff_x29 + -0x80);
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     if ((unaff_w27 != unaff_w20) && (unaff_x25 = *(long *)(unaff_x29 + -0x58), in_w12 != iVar24)) {
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       iVar1 = *(int *)(unaff_x29 + -0x70);
		//       iVar26 = unaff_w27 + -1;
		//       iVar17 = in_w12;
		//       do {
		//         iVar17 = iVar17 + -1;
		//         if (iVar17 <= iVar1) break;
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x25,iVar17,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//       } while (cVar10 == '\x01');
		//       do {
		//         if (iVar26 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dcdc;
		//         if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(lVar22,iVar26,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//         if (cVar10 != '\x01') goto LAB_00a1dcdc;
		//         iVar26 = iVar26 + -1;
		//       } while( true );
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   unaff_x25 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1dda4:
		//   if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = iVar16;
		//   uVar11 = FUN_00bd4a18(unaff_x25,iVar17,0);
		//   uStack0000000000000078 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(lVar22,iVar26,0);
		//   uVar14 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//   iStack0000000000000074 = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000078);
		//   unaff_w27 = iVar26;
		//   if (iStack0000000000000074 == 0) {
		// LAB_00a1de48:
		//     *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//   }
		//   else {
		//     if (-1 < *(int *)(in_stack_00000050 + 0x28)) {
		//       uStack0000000000000078 =
		//            FUN_00a1c704(in_stack_00000090,*(int *)(in_stack_00000050 + 0x28),iStack0000000000000074,
		//                         uVar15);
		//       goto LAB_00a1de48;
		//     }
		//     lVar23 = *(long *)(in_stack_00000050 + 0x30);
		//     *(long *)(unaff_x29 + -0x78) = lVar23;
		//     if (lVar23 == 0) {
		//       param_1 = *(long *)(unaff_x29 + -0x60);
		//       iVar16 = *(int *)(unaff_x29 + -0x84);
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       in_w12 = iVar17 + 1;
		//       goto LAB_00a1eb94;
		//     }
		//   }
		//   iStack0000000000000064 = FUN_00a1c5d0(in_stack_00000090,uVar14);
		//   in_w12 = iVar17;
		//   if (iStack0000000000000064 == 0) {
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   else if ((int)uStack0000000000000058 < 0) {
		//     pbStack0000000000000068 = pbStack0000000000000028;
		//     if (pbStack0000000000000028 == (byte *)0x0) {
		//       param_1 = *(long *)(unaff_x29 + -0x60);
		//       iVar16 = *(int *)(unaff_x29 + -0x84);
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       pbStack0000000000000028 = (byte *)0x0;
		//       iVar26 = iVar26 + 1;
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   else {
		//     uVar14 = FUN_00a1c704(in_stack_00000090,uStack0000000000000058,iStack0000000000000064,uVar15);
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   bVar5 = FUN_00a1ba98(in_stack_00000090,uStack0000000000000078);
		//   bVar6 = FUN_00a1ba98(in_stack_00000090);
		//   if (bVar5 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((uVar15 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = iVar17 - iStack000000000000008c;
		//       if (in_x9 != 0) {
		//         iStack0000000000000038 = iStack0000000000000088 - iStack0000000000000084;
		//       }
		//       uVar15 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       lVar23 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       iVar16 = FUN_00a19bf4(uStack0000000000000078);
		//       _iStack0000000000000030 =
		//            CONCAT44(iStack0000000000000034,(uVar15 & 0xff) << (ulong)(iVar16 + 8U & 0x1f));
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     in_w12 = iVar17 + 1;
		//   }
		//   iVar16 = *(int *)(unaff_x29 + -0x84);
		//   if (bVar6 == 6) {
		//     if ((iVar16 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = iVar26 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar15 = FUN_00a1bb50(in_stack_00000090,uVar14);
		//       lVar22 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar22 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar22 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar22);
		//       }
		//       iVar17 = FUN_00a19bf4(uVar14);
		//       _iStack0000000000000030 =
		//            CONCAT44((uVar15 & 0xff) << (ulong)(iVar17 + 8U & 0x1f),iStack0000000000000030);
		//     }
		//     iVar26 = iVar26 + 1;
		//     uStack0000000000000058 = uVar14;
		//   }
		//   else if (bVar5 != 6) {
		//     if (iStack0000000000000074 == 0) {
		//       lVar23 = FUN_00a1be8c(in_stack_00000090,*(undefined8 *)(unaff_x29 + -0x58),in_w12,iVar24);
		//     }
		//     else {
		//       lVar23 = 0;
		//     }
		//     if (*(long *)(unaff_x29 + -0x78) == 0) {
		//       if (lVar23 != 0) {
		//         if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar27 = *(long *)(lVar23 + 0x28);
		//         iVar16 = *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//         if (lVar27 == 0) {
		//           if (*(long *)(unaff_x29 + -0x80) == 0) {
		//             in_x9 = *(long *)(unaff_x29 + -0x58);
		//             if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             unaff_x25 = *(long *)(lVar23 + 0x20);
		//             uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//             iStack0000000000000088 = iVar17 + *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//             if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             unaff_w21 = FUN_00bd47c8(unaff_x25,0);
		//             param_1 = *(long *)(unaff_x29 + -0x60);
		//             unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//             iStack0000000000000084 = iStack000000000000008c;
		//             iVar16 = *(int *)(unaff_x29 + -0x84);
		//             *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//             iStack000000000000008c = 0;
		//             iStack0000000000000080 = iVar24;
		//             in_w12 = 0;
		//             goto LAB_00a1eb94;
		//           }
		//           *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//         }
		//         else {
		//           uVar15 = 0;
		//           *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//           while( true ) {
		//             if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar27 + 0x18) <= (int)uVar15) break;
		//             lVar27 = *(long *)(lVar23 + 0x28);
		//             if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar28 = (long)(int)uVar15;
		//             if (*(uint *)(lVar27 + 0x18) <= uVar15) {
		//               uVar20 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar20,0,0);
		//             }
		//             uVar15 = uVar15 + 1;
		//             *(undefined1 *)(lVar28 + *(long *)(unaff_x29 + -0x78)) =
		//                  *(undefined1 *)(lVar27 + lVar28 + 0x20);
		//             lVar27 = *(long *)(lVar23 + 0x28);
		//           }
		//           *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//           *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//         }
		//         goto LAB_00a1e268;
		//       }
		//       pbVar25 = *(byte **)(in_stack_00000050 + 0x18);
		//       *pbVar25 = bVar5;
		//       bVar7 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       *(byte **)(unaff_x29 + -0x78) = pbVar25;
		//       pbVar25[1] = bVar7;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//         uVar8 = FUN_00a1bc08(in_stack_00000090,uStack0000000000000078,iStack0000000000000074);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar8;
		//       }
		//       if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		// LAB_00a1e744:
		//         bVar4 = false;
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar8 = FUN_00a19bf4(uStack0000000000000078);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 3) = uVar8;
		//         if (uVar15 < 4) goto LAB_00a1e744;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         if ((uStack0000000000000078 & 0xffff) < 0x3041) goto LAB_00a1e744;
		//         if ((uStack0000000000000078 + 0x9a & 0xffff) < 0x38) {
		//           bVar4 = true;
		//         }
		//         else {
		//           uVar18 = uStack0000000000000078 >> 8 & 0xff;
		//           if (0x32 < uVar18) goto LAB_00a1e744;
		//           if ((uStack0000000000000078 & 0xffff) < 0x309d) {
		//             bVar4 = 0x3098 < (uStack0000000000000078 & 0xffff);
		//           }
		//           else {
		//             if (uVar18 < 0x31) {
		//               bVar4 = (uStack0000000000000078 & 0xffff) != 0x30fb;
		//               goto LAB_00a1e748;
		//             }
		//             bVar4 = 0x2e < (uStack0000000000000078 - 0x32d0 & 0xffff);
		//           }
		//           bVar4 = !bVar4;
		//         }
		//       }
		// LAB_00a1e748:
		//       if (1 < bVar5) {
		//         *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//       }
		//       iVar16 = 1;
		//     }
		//     else {
		//       iVar16 = 1;
		// LAB_00a1e268:
		//       bVar4 = false;
		//       uVar15 = *(uint *)(unaff_x29 + -0x84);
		//     }
		//     if (iStack0000000000000064 == 0) {
		//       lVar23 = FUN_00a1be8c(in_stack_00000090,lVar22,iVar26,*(undefined4 *)(unaff_x29 + -0x68));
		//     }
		//     else {
		//       lVar23 = 0;
		//     }
		//     if (pbStack0000000000000068 == (byte *)0x0) {
		//       if (lVar23 == 0) {
		//         pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//         *pbStack0000000000000068 = bVar6;
		//         bVar5 = FUN_00a1bb50(in_stack_00000090,uVar14);
		//         pbStack0000000000000068[1] = bVar5;
		//         if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar15)) {
		//           bVar5 = FUN_00a1bc08(in_stack_00000090,uVar14,iStack0000000000000064);
		//           pbStack0000000000000068[2] = bVar5;
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         if (uVar15 < 3) {
		// LAB_00a1e978:
		//           bVar3 = false;
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           bVar5 = FUN_00a19bf4(uVar14);
		//           pbStack0000000000000068[3] = bVar5;
		//           if (uVar15 < 4) goto LAB_00a1e978;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if ((uVar14 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//           if ((uVar14 + 0x9a & 0xffff) < 0x38) {
		//             bVar3 = true;
		//           }
		//           else {
		//             uVar18 = uVar14 >> 8 & 0xff;
		//             if (0x32 < uVar18) goto LAB_00a1e978;
		//             if ((uVar14 & 0xffff) < 0x309d) {
		//               bVar3 = 0x3098 < (uVar14 & 0xffff);
		//             }
		//             else {
		//               if (uVar18 < 0x31) {
		//                 bVar3 = (uVar14 & 0xffff) != 0x30fb;
		//                 goto LAB_00a1e97c;
		//               }
		//               bVar3 = 0x2e < (uVar14 - 0x32d0 & 0xffff);
		//             }
		//             bVar3 = !bVar3;
		//           }
		//         }
		// LAB_00a1e97c:
		//         if (1 < bVar6) {
		//           uStack0000000000000058 = uVar14;
		//         }
		//         goto LAB_00a1e2ac;
		//       }
		//       if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar27 = *(long *)(lVar23 + 0x28);
		//       unaff_w27 = iVar26 + *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//       if (lVar27 == 0) {
		//         if (*(long *)(unaff_x29 + -0x60) == 0) {
		//           if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           unaff_x22 = *(long *)(lVar23 + 0x20);
		//           iStack0000000000000044 = *(int *)(unaff_x29 + -0x68);
		//           iStack000000000000004c = iVar26 + *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//           if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           unaff_w20 = FUN_00bd47c8(unaff_x22,0);
		//           iVar16 = *(int *)(unaff_x29 + -0x84);
		//           unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//           iStack0000000000000048 = iStack000000000000005c;
		//           uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//           *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//           in_x9 = *(long *)(unaff_x29 + -0x80);
		//           iStack000000000000005c = 0;
		//           param_1 = lVar22;
		//           unaff_w27 = 0;
		//           goto LAB_00a1eb94;
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         bVar3 = false;
		//         pbStack0000000000000068 = (byte *)0x0;
		//       }
		//       else {
		//         uVar15 = 0;
		//         pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//         while( true ) {
		//           if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar27 + 0x18) <= (int)uVar15) break;
		//           lVar27 = *(long *)(lVar23 + 0x28);
		//           if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar28 = (long)(int)uVar15;
		//           if (*(uint *)(lVar27 + 0x18) <= uVar15) {
		//             uVar20 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar20,0,0);
		//           }
		//           uVar15 = uVar15 + 1;
		//           pbStack0000000000000068[lVar28] = *(byte *)(lVar27 + lVar28 + 0x20);
		//           lVar27 = *(long *)(lVar23 + 0x28);
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         bVar3 = false;
		//         uStack0000000000000058 = 0xffffffff;
		//         pbStack0000000000000028 = pbStack0000000000000068;
		//       }
		//     }
		//     else {
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       bVar3 = false;
		// LAB_00a1e2ac:
		//       unaff_w27 = iVar26 + 1;
		//     }
		//     in_w12 = iVar16 + in_w12;
		//     if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//       iVar16 = in_w12 - iVar24;
		//       while (iVar16 < 0 != SBORROW4(in_w12,iVar24)) {
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x25,in_w12,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//         if (cVar10 != '\x01') break;
		//         cVar10 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//         if (cVar10 == '\0') {
		//           cVar10 = '\x02';
		//           *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x25,in_w12,0);
		//         cVar9 = FUN_00a1bc08(in_stack_00000090,uVar11,0);
		//         in_w12 = in_w12 + 1;
		//         *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar9 + cVar10;
		//         iVar16 = in_w12 - iVar24;
		//       }
		//       if (unaff_w27 < *(int *)(unaff_x29 + -0x68)) {
		//         do {
		//           if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(lVar22,unaff_w27,0);
		//           cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//           if (cVar10 != '\x01') break;
		//           bVar5 = pbStack0000000000000068[2];
		//           if (bVar5 == 0) {
		//             bVar5 = 2;
		//             pbStack0000000000000068[2] = 2;
		//           }
		//           if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(lVar22,unaff_w27,0);
		//           cVar10 = FUN_00a1bc08(in_stack_00000090,uVar11,0);
		//           iVar16 = *(int *)(unaff_x29 + -0x68);
		//           pbStack0000000000000068[2] = cVar10 + bVar5;
		//           unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//           unaff_w27 = unaff_w27 + 1;
		//         } while (unaff_w27 < iVar16);
		//       }
		//     }
		//     pbVar25 = *(byte **)(unaff_x29 + -0x78);
		//     unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//     if ((uint)*pbVar25 - (uint)*pbStack0000000000000068 != 0) {
		//       return (uint)*pbVar25 - (uint)*pbStack0000000000000068;
		//     }
		//     if ((uint)pbVar25[1] - (uint)pbStack0000000000000068[1] != 0) {
		//       return (uint)pbVar25[1] - (uint)pbStack0000000000000068[1];
		//     }
		//     in_x9 = *(long *)(unaff_x29 + -0x80);
		//     iVar16 = 1;
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     if (uVar15 == 1) goto LAB_00a1eb94;
		//     iVar26 = unaff_w27;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) != 0) ||
		//        ((uint)pbVar25[2] - (uint)pbStack0000000000000068[2] == 0)) {
		//       in_x9 = *(long *)(unaff_x29 + -0x80);
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       iVar16 = 2;
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       param_1 = *(long *)(unaff_x29 + -0x60);
		//       if (*(int *)(unaff_x29 + -0x84) == 2) goto LAB_00a1eb94;
		//       if ((uint)pbVar25[3] - (uint)pbStack0000000000000068[3] == 0) {
		//         in_x9 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         iVar16 = 3;
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//         if ((bool)(bVar4 ^ bVar3)) {
		//           unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//           param_1 = *(long *)(unaff_x29 + -0x60);
		//           if ((uStack000000000000001c & 1) != 0) {
		//             return -1;
		//           }
		//           iStack0000000000000024 = -1;
		//           if (bVar4) {
		//             iStack0000000000000024 = 1;
		//           }
		//           in_x9 = *(long *)(unaff_x29 + -0x80);
		//           iVar16 = 3;
		//           goto LAB_00a1ec28;
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         in_x9 = *(long *)(unaff_x29 + -0x80);
		//         iVar16 = *(int *)(unaff_x29 + -0x84);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         if (!bVar4) goto LAB_00a1eb94;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar15 = FUN_00a1a0c8(uStack0000000000000078);
		//         uVar18 = FUN_00a1a0c8(uVar14);
		//         puVar2 = PTR_DAT_01433cb0;
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         if (((uVar15 ^ uVar18) & 1) == 0) {
		//           if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar15 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//           iVar16 = 4;
		//           if (iStack0000000000000074 == 3) {
		//             iVar16 = 5;
		//           }
		//           iVar26 = 3;
		//           if (uVar15 == 0 && iStack0000000000000074 != 0) {
		//             iVar26 = iVar16;
		//           }
		//           iVar16 = 4;
		//           if (iStack0000000000000064 == 3) {
		//             iVar16 = 5;
		//           }
		//           iVar17 = 3;
		//           if (uVar15 == 0 && iStack0000000000000064 != 0) {
		//             iVar17 = iVar16;
		//           }
		//           iVar24 = iVar26 - iVar17;
		//           if (iVar26 - iVar17 == 0) {
		//             if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar15 = uStack0000000000000078 - 0x3041 & 0xffff;
		//             if (uVar15 < 0x54 == (uVar14 - 0x3041 & 0xffff) < 0x54) {
		//               if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar19 = *(undefined4 *)(unaff_x29 + -100);
		//               uVar15 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar19);
		//               uVar14 = FUN_00a1be04(uVar14 & 0xffff,uVar19);
		//               in_x9 = *(long *)(unaff_x29 + -0x80);
		//               iVar16 = *(int *)(unaff_x29 + -0x84);
		//               unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//               param_1 = *(long *)(unaff_x29 + -0x60);
		//               if (((uVar15 ^ uVar14) & 1) == 0) goto LAB_00a1eb94;
		//               iVar24 = 1;
		//               if ((uVar15 & 1) != 0) {
		//                 iVar24 = -1;
		//               }
		//             }
		//             else {
		//               iVar24 = -1;
		//               if (uVar15 < 0x54) {
		//                 iVar24 = 1;
		//               }
		//             }
		//           }
		//         }
		//         else {
		//           iVar24 = 1;
		//           if ((uVar15 & 1) != 0) {
		//             iVar24 = -1;
		//           }
		//         }
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         in_x9 = *(long *)(unaff_x29 + -0x80);
		//         iVar16 = 3;
		//         iStack0000000000000024 = iVar24;
		//       }
		//       else {
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         in_x9 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         iVar16 = 2;
		//         iStack0000000000000024 = (uint)pbVar25[3] - (uint)pbStack0000000000000068[3];
		//       }
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       if ((uStack000000000000001c & 1) != 0) {
		//         return -1;
		//       }
		//       goto LAB_00a1eb94;
		//     }
		//     unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     if ((uStack000000000000001c & 1) != 0) {
		//       return -1;
		//     }
		//     iVar16 = 1;
		//     if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//       iVar16 = 2;
		//     }
		//     in_x9 = *(long *)(unaff_x29 + -0x80);
		//     iStack0000000000000024 = (uint)pbVar25[2] - (uint)pbStack0000000000000068[2];
		//     goto LAB_00a1ec28;
		//   }
		//   param_1 = *(long *)(unaff_x29 + -0x60);
		//   unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//   in_x9 = *(long *)(unaff_x29 + -0x80);
		//   unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//   unaff_w27 = iVar26;
		//   if (iVar16 != 5) goto LAB_00a1eb94;
		//   bVar4 = iStack0000000000000030 != iStack0000000000000034;
		//   iVar16 = 0;
		//   if (bVar4) {
		//     iVar16 = iStack0000000000000034;
		//   }
		//   iVar17 = 0;
		//   if (bVar4) {
		//     iVar17 = iStack0000000000000030;
		//   }
		//   _iStack0000000000000030 = CONCAT44(iVar16,iVar17);
		//   if (!bVar4) {
		//     iStack000000000000003c = -1;
		//     iStack0000000000000038 = -1;
		//   }
		//   iVar16 = 4;
		//   if (!bVar4) {
		//     iVar16 = 5;
		//   }
		// LAB_00a1ec28:
		//   unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//   unaff_w27 = iVar26;
		//   goto LAB_00a1eb94;
		// LAB_00a1dcdc:
		//   if (iVar17 <= iVar1) goto LAB_00a1dd10;
		//   if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(unaff_x25,iVar17,0);
		//   uVar21 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//   if ((uVar21 & 1) != 0) goto LAB_00a1dd10;
		//   iVar17 = iVar17 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar1 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar1 < iVar26; iVar26 = iVar26 + -1) {
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar22,iVar26,0);
		//     uVar21 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//     if ((uVar21 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = in_w12;
		//   *(int *)(unaff_x29 + -0x6c) = unaff_w27;
		//   uVar15 = *(uint *)(unaff_x29 + -100);
		//   in_x9 = *(long *)(unaff_x29 + -0x80);
		//   goto LAB_00a1dda4;
		// LAB_00a1ee40:
		//   *(int *)(unaff_x29 + -0x84) = iVar16;
		//   puVar2 = PTR_DAT_01439928;
		//   iVar16 = iStack0000000000000024;
		//   if (iVar26 < iVar1) {
		//     lVar23 = *(long *)(unaff_x29 + -0x58);
		//     if ((((iVar24 <= iVar17) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//         (uVar15 = *(uint *)(unaff_x29 + -100), (uVar15 >> 1 & 1) != 0)) ||
		//        (iStack0000000000000024 == 0)) goto LAB_00a1efdc;
		//     do {
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar23,iVar17,0);
		//       lVar23 = *(long *)puVar2;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       uVar21 = FUN_00a19de8(uVar11);
		//       if ((uVar21 & 1) == 0) goto LAB_00a1efd8;
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar22,iVar26,0);
		//       lVar23 = *(long *)puVar2;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       uVar21 = FUN_00a19de8(uVar11);
		//       if ((uVar21 & 1) == 0) goto LAB_00a1efd8;
		//       if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar17,0);
		//       uVar19 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//       uVar14 = FUN_00a1bc08(in_stack_00000090,uVar19,iStack0000000000000074);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar22,iVar26,0);
		//       uVar19 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//       bVar5 = FUN_00a1bc08(in_stack_00000090,uVar19,iStack0000000000000064);
		//       iVar16 = (uVar14 & 0xff) - (uint)bVar5;
		//       if (iVar16 != 0) goto LAB_00a1efd8;
		//       lVar23 = *(long *)(unaff_x29 + -0x58);
		//       iVar26 = iVar26 + 1;
		//       iVar17 = iVar17 + 1;
		//       if (iVar1 <= iVar26) break;
		//       iStack0000000000000074 = 0;
		//       iStack0000000000000064 = 0;
		//       iVar16 = 0;
		//     } while (iVar17 < iVar24);
		//   }
		//   else {
		// LAB_00a1efd8:
		//     lVar23 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//     if ((*(int *)(unaff_x29 + -0x84) == 1) && (iVar16 != 0)) {
		//       for (; iVar17 < iVar24; iVar17 = iVar17 + 1) {
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(lVar23,iVar17,0);
		//         lVar23 = *(long *)puVar2;
		//         if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar23);
		//         }
		//         uVar21 = FUN_00a19de8(uVar11);
		//         if ((uVar21 & 1) == 0) break;
		//         lVar23 = *(long *)(unaff_x29 + -0x58);
		//       }
		//       do {
		//         if (iVar1 <= iVar26) break;
		//         if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(lVar22,iVar26,0);
		//         lVar23 = *(long *)puVar2;
		//         if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar23);
		//         }
		//         uVar21 = FUN_00a19de8(uVar11);
		//         if ((uVar21 & 1) == 0) break;
		//         iVar26 = iVar26 + 1;
		//       } while( true );
		//     }
		//     if (iVar16 != 0) goto LAB_00a1f11c;
		//   }
		//   if ((iStack000000000000003c < 0) || (-1 < iStack0000000000000038)) {
		//     if ((iStack000000000000003c < 0) && (-1 < iStack0000000000000038)) {
		//       iVar16 = 1;
		//     }
		//     else {
		//       iVar16 = iStack0000000000000038 - iStack000000000000003c;
		//       if (iVar16 == 0) {
		//         iVar16 = iStack0000000000000030 - iStack0000000000000034;
		//         if (iVar16 == 0) {
		//           if (iVar26 == iVar1) {
		//             *in_stack_00000010 = 1;
		//           }
		//           if (iVar17 == iVar24) {
		//             iVar16 = 0;
		//             *in_stack_00000008 = 1;
		//           }
		//           else {
		//             iVar16 = 0;
		//           }
		//         }
		//       }
		//     }
		//   }
		//   else {
		//     iVar16 = -1;
		//   }
		// LAB_00a1f11c:
		//   if (iVar17 == iVar24) {
		//     if (iVar26 != iVar1) {
		//       iVar16 = -1;
		//     }
		//   }
		//   else {
		//     iVar16 = 1;
		//   }
		//   return iVar16;
		// }
	}

	// RVA: 0xA1DD14
	public uint GetPlacementFor(string participantId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] MatchOutcome$$GetPlacementFor @ 0xA1DD14
		// // public uint GetPlacementFor(string participantId) { }
		//
		// /* WARNING: Type propagation algorithm not settling */
		//
		// int FUN_00a1dd14(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   undefined *puVar3;
		//   long lVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   byte bVar7;
		//   byte bVar8;
		//   byte bVar9;
		//   undefined1 uVar10;
		//   char cVar11;
		//   char cVar12;
		//   undefined2 uVar13;
		//   short sVar14;
		//   short sVar15;
		//   uint uVar16;
		//   uint uVar17;
		//   int iVar18;
		//   int iVar19;
		//   int iVar20;
		//   uint uVar21;
		//   undefined4 uVar22;
		//   ulong uVar23;
		//   undefined8 uVar24;
		//   long lVar25;
		//   long lVar26;
		//   int iVar27;
		//   byte *pbVar28;
		//   int unaff_w19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   int unaff_w23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   int unaff_w26;
		//   long lVar29;
		//   int unaff_w27;
		//   long lVar30;
		//   int unaff_w28;
		//   long unaff_x29;
		//   undefined1 *in_stack_00000008;
		//   undefined1 *in_stack_00000010;
		//   ulong in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   byte *in_stack_00000028;
		//   int iStack0000000000000030;
		//   int iStack0000000000000034;
		//   int iStack0000000000000038;
		//   int iStack000000000000003c;
		//   undefined4 uStack0000000000000040;
		//   int iStack0000000000000044;
		//   int iStack0000000000000048;
		//   int iStack000000000000004c;
		//   long in_stack_00000050;
		//   uint uStack0000000000000058;
		//   int iStack000000000000005c;
		//   undefined8 in_stack_00000060;
		//   byte *pbStack0000000000000068;
		//   int iStack0000000000000074;
		//   uint uStack0000000000000078;
		//   undefined4 uStack000000000000007c;
		//   int iStack0000000000000080;
		//   int iStack0000000000000084;
		//   int iStack0000000000000088;
		//   int iStack000000000000008c;
		//   long in_stack_00000090;
		//
		// LAB_00a1dd1c:
		//   for (; unaff_w22 < unaff_w19; unaff_w19 = unaff_w19 + -1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(unaff_x24,unaff_w19,0);
		//     uVar23 = FUN_00a1c9cc(unaff_x25,uVar13);
		//     if ((uVar23 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = unaff_w27;
		//   *(int *)(unaff_x29 + -0x6c) = unaff_w28;
		//   uVar17 = *(uint *)(unaff_x29 + -100);
		//   lVar30 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1dda4:
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = unaff_w23;
		//   uVar13 = FUN_00bd4a18(unaff_x20,unaff_w26,0);
		//   uStack0000000000000078 = FUN_00a1c494(unaff_x25,uVar13,uVar17);
		//   if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar13 = FUN_00bd4a18(unaff_x24,unaff_w19,0);
		//   uVar16 = FUN_00a1c494(unaff_x25,uVar13,uVar17);
		//   iStack0000000000000074 = FUN_00a1c5d0(unaff_x25,uStack0000000000000078);
		//   lVar25 = unaff_x24;
		//   unaff_w28 = unaff_w19;
		//   iVar20 = unaff_w21;
		//   if (iStack0000000000000074 == 0) {
		// LAB_00a1de48:
		//     *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//   }
		//   else {
		//     if (-1 < *(int *)(in_stack_00000050 + 0x28)) {
		//       uStack0000000000000078 =
		//            FUN_00a1c704(unaff_x25,*(int *)(in_stack_00000050 + 0x28),iStack0000000000000074,uVar17);
		//       goto LAB_00a1de48;
		//     }
		//     lVar26 = *(long *)(in_stack_00000050 + 0x30);
		//     *(long *)(unaff_x29 + -0x78) = lVar26;
		//     if (lVar26 == 0) {
		//       lVar26 = *(long *)(unaff_x29 + -0x60);
		//       unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//       iVar19 = *(int *)(unaff_x29 + -0x68);
		//       iVar18 = unaff_w26 + 1;
		//       goto LAB_00a1eb94;
		//     }
		//   }
		//   in_stack_00000060._4_4_ = FUN_00a1c5d0(unaff_x25,uVar16);
		//   iVar18 = unaff_w26;
		//   if (in_stack_00000060._4_4_ == 0) {
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   else if ((int)uStack0000000000000058 < 0) {
		//     pbStack0000000000000068 = in_stack_00000028;
		//     if (in_stack_00000028 == (byte *)0x0) {
		//       lVar26 = *(long *)(unaff_x29 + -0x60);
		//       unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//       iVar19 = *(int *)(unaff_x29 + -0x68);
		//       in_stack_00000028 = (byte *)0x0;
		//       unaff_w28 = unaff_w19 + 1;
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   else {
		//     uVar16 = FUN_00a1c704(unaff_x25,uStack0000000000000058,in_stack_00000060._4_4_,uVar17);
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   bVar7 = FUN_00a1ba98(unaff_x25,uStack0000000000000078);
		//   bVar8 = FUN_00a1ba98(unaff_x25);
		//   if (bVar7 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((uVar17 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = unaff_w26 - iStack000000000000008c;
		//       if (lVar30 != 0) {
		//         iStack0000000000000038 = iStack0000000000000088 - iStack0000000000000084;
		//       }
		//       uVar17 = FUN_00a1bb50(unaff_x25,uStack0000000000000078);
		//       lVar30 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar30 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar30 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar30);
		//       }
		//       iVar18 = FUN_00a19bf4(uStack0000000000000078);
		//       iStack0000000000000030 = (uVar17 & 0xff) << (ulong)(iVar18 + 8U & 0x1f);
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     iVar18 = unaff_w26 + 1;
		//   }
		//   unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//   if (bVar8 == 6) {
		//     if ((unaff_w23 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = unaff_w19 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar17 = FUN_00a1bb50(unaff_x25,uVar16);
		//       lVar30 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar30 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar30 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar30);
		//       }
		//       iVar19 = FUN_00a19bf4(uVar16);
		//       iStack0000000000000034 = (uVar17 & 0xff) << (ulong)(iVar19 + 8U & 0x1f);
		//     }
		//     unaff_w28 = unaff_w19 + 1;
		//     uStack0000000000000058 = uVar16;
		//   }
		//   else if (bVar7 != 6) {
		//     if (iStack0000000000000074 == 0) {
		//       lVar26 = FUN_00a1be8c(unaff_x25,*(undefined8 *)(unaff_x29 + -0x58),iVar18,unaff_w21);
		//     }
		//     else {
		//       lVar26 = 0;
		//     }
		//     if (*(long *)(unaff_x29 + -0x78) == 0) {
		//       if (lVar26 != 0) {
		//         if (*(long *)(lVar26 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar30 = *(long *)(lVar26 + 0x28);
		//         iVar19 = *(int *)(*(long *)(lVar26 + 0x18) + 0x18);
		//         if (lVar30 == 0) {
		//           if (*(long *)(unaff_x29 + -0x80) == 0) {
		//             lVar30 = *(long *)(unaff_x29 + -0x58);
		//             if (*(long *)(lVar26 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             unaff_x20 = *(long *)(lVar26 + 0x20);
		//             uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//             iStack0000000000000088 = unaff_w26 + *(int *)(*(long *)(lVar26 + 0x18) + 0x18);
		//             if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             iVar20 = FUN_00bd47c8(unaff_x20,0);
		//             lVar26 = *(long *)(unaff_x29 + -0x60);
		//             iVar19 = *(int *)(unaff_x29 + -0x68);
		//             iStack0000000000000084 = iStack000000000000008c;
		//             unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//             *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//             iStack000000000000008c = 0;
		//             iVar18 = 0;
		//             iStack0000000000000080 = unaff_w21;
		//             goto LAB_00a1eb94;
		//           }
		//           *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//           unaff_x25 = in_stack_00000090;
		//         }
		//         else {
		//           uVar17 = 0;
		//           *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//           while( true ) {
		//             if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar30 + 0x18) <= (int)uVar17) break;
		//             lVar30 = *(long *)(lVar26 + 0x28);
		//             if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar29 = (long)(int)uVar17;
		//             if (*(uint *)(lVar30 + 0x18) <= uVar17) {
		//               uVar24 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar24,0,0);
		//             }
		//             uVar17 = uVar17 + 1;
		//             *(undefined1 *)(lVar29 + *(long *)(unaff_x29 + -0x78)) =
		//                  *(undefined1 *)(lVar30 + lVar29 + 0x20);
		//             lVar30 = *(long *)(lVar26 + 0x28);
		//           }
		//           *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//           *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//           unaff_x25 = in_stack_00000090;
		//         }
		//         goto LAB_00a1e268;
		//       }
		//       pbVar28 = *(byte **)(in_stack_00000050 + 0x18);
		//       *pbVar28 = bVar7;
		//       bVar9 = FUN_00a1bb50(unaff_x25,uStack0000000000000078);
		//       *(byte **)(unaff_x29 + -0x78) = pbVar28;
		//       pbVar28[1] = bVar9;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//         uVar10 = FUN_00a1bc08(unaff_x25,uStack0000000000000078,iStack0000000000000074);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar10;
		//       }
		//       if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//         uVar17 = *(uint *)(unaff_x29 + -0x84);
		// LAB_00a1e744:
		//         bVar6 = false;
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar10 = FUN_00a19bf4(uStack0000000000000078);
		//         uVar17 = *(uint *)(unaff_x29 + -0x84);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 3) = uVar10;
		//         if (uVar17 < 4) goto LAB_00a1e744;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         if ((uStack0000000000000078 & 0xffff) < 0x3041) goto LAB_00a1e744;
		//         if ((uStack0000000000000078 + 0x9a & 0xffff) < 0x38) {
		//           bVar6 = true;
		//         }
		//         else {
		//           uVar21 = uStack0000000000000078 >> 8 & 0xff;
		//           if (0x32 < uVar21) goto LAB_00a1e744;
		//           if ((uStack0000000000000078 & 0xffff) < 0x309d) {
		//             bVar6 = 0x3098 < (uStack0000000000000078 & 0xffff);
		//           }
		//           else {
		//             if (uVar21 < 0x31) {
		//               bVar6 = (uStack0000000000000078 & 0xffff) != 0x30fb;
		//               goto LAB_00a1e748;
		//             }
		//             bVar6 = 0x2e < (uStack0000000000000078 - 0x32d0 & 0xffff);
		//           }
		//           bVar6 = !bVar6;
		//         }
		//       }
		// LAB_00a1e748:
		//       if (1 < bVar7) {
		//         *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//       }
		//       iVar19 = 1;
		//     }
		//     else {
		//       iVar19 = 1;
		// LAB_00a1e268:
		//       bVar6 = false;
		//       uVar17 = *(uint *)(unaff_x29 + -0x84);
		//     }
		//     if (in_stack_00000060._4_4_ == 0) {
		//       lVar30 = FUN_00a1be8c(unaff_x25,unaff_x24,unaff_w19,*(undefined4 *)(unaff_x29 + -0x68));
		//     }
		//     else {
		//       lVar30 = 0;
		//     }
		//     if (pbStack0000000000000068 == (byte *)0x0) {
		//       if (lVar30 == 0) {
		//         pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//         *pbStack0000000000000068 = bVar8;
		//         bVar7 = FUN_00a1bb50(unaff_x25,uVar16);
		//         pbStack0000000000000068[1] = bVar7;
		//         if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar17)) {
		//           bVar7 = FUN_00a1bc08(unaff_x25,uVar16,in_stack_00000060._4_4_);
		//           pbStack0000000000000068[2] = bVar7;
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         if (uVar17 < 3) {
		// LAB_00a1e978:
		//           bVar5 = false;
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           bVar7 = FUN_00a19bf4(uVar16);
		//           pbStack0000000000000068[3] = bVar7;
		//           if (uVar17 < 4) goto LAB_00a1e978;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if ((uVar16 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//           if ((uVar16 + 0x9a & 0xffff) < 0x38) {
		//             bVar5 = true;
		//           }
		//           else {
		//             uVar21 = uVar16 >> 8 & 0xff;
		//             if (0x32 < uVar21) goto LAB_00a1e978;
		//             if ((uVar16 & 0xffff) < 0x309d) {
		//               bVar5 = 0x3098 < (uVar16 & 0xffff);
		//             }
		//             else {
		//               if (uVar21 < 0x31) {
		//                 bVar5 = (uVar16 & 0xffff) != 0x30fb;
		//                 goto LAB_00a1e97c;
		//               }
		//               bVar5 = 0x2e < (uVar16 - 0x32d0 & 0xffff);
		//             }
		//             bVar5 = !bVar5;
		//           }
		//         }
		// LAB_00a1e97c:
		//         if (1 < bVar8) {
		//           uStack0000000000000058 = uVar16;
		//         }
		//         goto LAB_00a1e2ac;
		//       }
		//       if (*(long *)(lVar30 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar26 = *(long *)(lVar30 + 0x28);
		//       unaff_w28 = unaff_w19 + *(int *)(*(long *)(lVar30 + 0x18) + 0x18);
		//       if (lVar26 == 0) {
		//         if (*(long *)(unaff_x29 + -0x60) == 0) {
		//           if (*(long *)(lVar30 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar25 = *(long *)(lVar30 + 0x20);
		//           iStack0000000000000044 = *(int *)(unaff_x29 + -0x68);
		//           iStack000000000000004c = unaff_w19 + *(int *)(*(long *)(lVar30 + 0x18) + 0x18);
		//           if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar19 = FUN_00bd47c8(lVar25,0);
		//           unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//           unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//           iStack0000000000000048 = iStack000000000000005c;
		//           uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//           *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//           lVar30 = *(long *)(unaff_x29 + -0x80);
		//           iStack000000000000005c = 0;
		//           lVar26 = unaff_x24;
		//           unaff_w28 = 0;
		//           goto LAB_00a1eb94;
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         uVar17 = *(uint *)(unaff_x29 + -0x84);
		//         bVar5 = false;
		//         pbStack0000000000000068 = (byte *)0x0;
		//         unaff_x25 = in_stack_00000090;
		//       }
		//       else {
		//         uVar17 = 0;
		//         in_stack_00000028 = *(byte **)(in_stack_00000050 + 0x20);
		//         while( true ) {
		//           if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar26 + 0x18) <= (int)uVar17) break;
		//           lVar26 = *(long *)(lVar30 + 0x28);
		//           if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar29 = (long)(int)uVar17;
		//           if (*(uint *)(lVar26 + 0x18) <= uVar17) {
		//             uVar24 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar24,0,0);
		//           }
		//           uVar17 = uVar17 + 1;
		//           in_stack_00000028[lVar29] = *(byte *)(lVar26 + lVar29 + 0x20);
		//           lVar26 = *(long *)(lVar30 + 0x28);
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         uVar17 = *(uint *)(unaff_x29 + -0x84);
		//         bVar5 = false;
		//         uStack0000000000000058 = 0xffffffff;
		//         unaff_x25 = in_stack_00000090;
		//         pbStack0000000000000068 = in_stack_00000028;
		//       }
		//     }
		//     else {
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       bVar5 = false;
		// LAB_00a1e2ac:
		//       unaff_w28 = unaff_w19 + 1;
		//     }
		//     iVar18 = iVar19 + iVar18;
		//     if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//       iVar19 = iVar18 - unaff_w21;
		//       while (iVar19 < 0 != SBORROW4(iVar18,unaff_w21)) {
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar13 = FUN_00bd4a18(unaff_x20,iVar18,0);
		//         cVar12 = FUN_00a1ba98(unaff_x25,uVar13);
		//         if (cVar12 != '\x01') break;
		//         cVar12 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//         if (cVar12 == '\0') {
		//           cVar12 = '\x02';
		//           *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar13 = FUN_00bd4a18(unaff_x20,iVar18,0);
		//         cVar11 = FUN_00a1bc08(unaff_x25,uVar13,0);
		//         iVar18 = iVar18 + 1;
		//         *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar11 + cVar12;
		//         iVar19 = iVar18 - unaff_w21;
		//       }
		//       if (unaff_w28 < *(int *)(unaff_x29 + -0x68)) {
		//         do {
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar13 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//           cVar12 = FUN_00a1ba98(unaff_x25,uVar13);
		//           if (cVar12 != '\x01') break;
		//           bVar7 = pbStack0000000000000068[2];
		//           if (bVar7 == 0) {
		//             bVar7 = 2;
		//             pbStack0000000000000068[2] = 2;
		//           }
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar13 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//           cVar12 = FUN_00a1bc08(unaff_x25,uVar13,0);
		//           iVar19 = *(int *)(unaff_x29 + -0x68);
		//           pbStack0000000000000068[2] = cVar12 + bVar7;
		//           unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//           unaff_w28 = unaff_w28 + 1;
		//         } while (unaff_w28 < iVar19);
		//       }
		//     }
		//     pbVar28 = *(byte **)(unaff_x29 + -0x78);
		//     iVar19 = *(int *)(unaff_x29 + -0x68);
		//     if ((uint)*pbVar28 - (uint)*pbStack0000000000000068 != 0) {
		//       return (uint)*pbVar28 - (uint)*pbStack0000000000000068;
		//     }
		//     if ((uint)pbVar28[1] - (uint)pbStack0000000000000068[1] != 0) {
		//       return (uint)pbVar28[1] - (uint)pbStack0000000000000068[1];
		//     }
		//     lVar30 = *(long *)(unaff_x29 + -0x80);
		//     unaff_w23 = 1;
		//     lVar26 = *(long *)(unaff_x29 + -0x60);
		//     if (uVar17 == 1) goto LAB_00a1eb94;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) != 0) ||
		//        ((uint)pbVar28[2] - (uint)pbStack0000000000000068[2] == 0)) {
		//       lVar30 = *(long *)(unaff_x29 + -0x80);
		//       iVar19 = *(int *)(unaff_x29 + -0x68);
		//       unaff_w23 = 2;
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       lVar26 = *(long *)(unaff_x29 + -0x60);
		//       if (*(int *)(unaff_x29 + -0x84) == 2) goto LAB_00a1eb94;
		//       if ((uint)pbVar28[3] - (uint)pbStack0000000000000068[3] == 0) {
		//         lVar30 = *(long *)(unaff_x29 + -0x80);
		//         iVar19 = *(int *)(unaff_x29 + -0x68);
		//         unaff_w23 = 3;
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         lVar26 = *(long *)(unaff_x29 + -0x60);
		//         if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//         if ((bool)(bVar6 ^ bVar5)) {
		//           iVar19 = *(int *)(unaff_x29 + -0x68);
		//           lVar26 = *(long *)(unaff_x29 + -0x60);
		//           if ((in_stack_00000018 & 0x100000000) != 0) {
		//             return -1;
		//           }
		//           in_stack_00000020._4_4_ = -1;
		//           if (bVar6) {
		//             in_stack_00000020._4_4_ = 1;
		//           }
		//           lVar30 = *(long *)(unaff_x29 + -0x80);
		//           unaff_w23 = 3;
		//           goto LAB_00a1ec28;
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         lVar30 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//         iVar19 = *(int *)(unaff_x29 + -0x68);
		//         lVar26 = *(long *)(unaff_x29 + -0x60);
		//         if (!bVar6) goto LAB_00a1eb94;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar17 = FUN_00a1a0c8(uStack0000000000000078);
		//         uVar21 = FUN_00a1a0c8(uVar16);
		//         puVar3 = PTR_DAT_01433cb0;
		//         iVar19 = *(int *)(unaff_x29 + -0x68);
		//         if (((uVar17 ^ uVar21) & 1) == 0) {
		//           if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar17 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//           iVar27 = 4;
		//           if (iStack0000000000000074 == 3) {
		//             iVar27 = 5;
		//           }
		//           iVar1 = 3;
		//           if (uVar17 == 0 && iStack0000000000000074 != 0) {
		//             iVar1 = iVar27;
		//           }
		//           iVar27 = 4;
		//           if (in_stack_00000060._4_4_ == 3) {
		//             iVar27 = 5;
		//           }
		//           iVar2 = 3;
		//           if (uVar17 == 0 && in_stack_00000060._4_4_ != 0) {
		//             iVar2 = iVar27;
		//           }
		//           iVar27 = iVar1 - iVar2;
		//           if (iVar1 - iVar2 == 0) {
		//             if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar17 = uStack0000000000000078 - 0x3041 & 0xffff;
		//             if (uVar17 < 0x54 == (uVar16 - 0x3041 & 0xffff) < 0x54) {
		//               if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar22 = *(undefined4 *)(unaff_x29 + -100);
		//               uVar17 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar22);
		//               uVar16 = FUN_00a1be04(uVar16 & 0xffff,uVar22);
		//               lVar30 = *(long *)(unaff_x29 + -0x80);
		//               unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//               unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//               lVar26 = *(long *)(unaff_x29 + -0x60);
		//               if (((uVar17 ^ uVar16) & 1) == 0) goto LAB_00a1eb94;
		//               iVar27 = 1;
		//               if ((uVar17 & 1) != 0) {
		//                 iVar27 = -1;
		//               }
		//             }
		//             else {
		//               iVar27 = -1;
		//               if (uVar17 < 0x54) {
		//                 iVar27 = 1;
		//               }
		//             }
		//           }
		//         }
		//         else {
		//           iVar27 = 1;
		//           if ((uVar17 & 1) != 0) {
		//             iVar27 = -1;
		//           }
		//         }
		//         lVar26 = *(long *)(unaff_x29 + -0x60);
		//         lVar30 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w23 = 3;
		//         in_stack_00000020._4_4_ = iVar27;
		//       }
		//       else {
		//         lVar26 = *(long *)(unaff_x29 + -0x60);
		//         lVar30 = *(long *)(unaff_x29 + -0x80);
		//         iVar19 = *(int *)(unaff_x29 + -0x68);
		//         unaff_w23 = 2;
		//         in_stack_00000020._4_4_ = (uint)pbVar28[3] - (uint)pbStack0000000000000068[3];
		//       }
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       if ((in_stack_00000018 & 0x100000000) == 0) goto LAB_00a1eb94;
		//       return -1;
		//     }
		//     iVar19 = *(int *)(unaff_x29 + -0x68);
		//     lVar26 = *(long *)(unaff_x29 + -0x60);
		//     if ((in_stack_00000018 & 0x100000000) != 0) {
		//       return -1;
		//     }
		//     unaff_w23 = 1;
		//     if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//       unaff_w23 = 2;
		//     }
		//     lVar30 = *(long *)(unaff_x29 + -0x80);
		//     in_stack_00000020._4_4_ = (uint)pbVar28[2] - (uint)pbStack0000000000000068[2];
		//     goto LAB_00a1ec28;
		//   }
		//   lVar26 = *(long *)(unaff_x29 + -0x60);
		//   unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//   lVar30 = *(long *)(unaff_x29 + -0x80);
		//   iVar19 = *(int *)(unaff_x29 + -0x68);
		//   if (unaff_w23 != 5) goto LAB_00a1eb94;
		//   bVar6 = iStack0000000000000030 != iStack0000000000000034;
		//   iVar20 = 0;
		//   if (bVar6) {
		//     iVar20 = iStack0000000000000034;
		//   }
		//   if (!bVar6) {
		//     iStack000000000000003c = -1;
		//     iStack0000000000000038 = -1;
		//     iStack0000000000000030 = 0;
		//   }
		//   unaff_w23 = 4;
		//   iStack0000000000000034 = iVar20;
		//   if (!bVar6) {
		//     unaff_w23 = 5;
		//   }
		// LAB_00a1ec28:
		//   unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//   lVar25 = unaff_x24;
		//   iVar20 = unaff_w21;
		// LAB_00a1eb94:
		//   unaff_w21 = iVar20;
		//   unaff_w26 = iVar18;
		//   unaff_x24 = lVar25;
		//   *(long *)(unaff_x29 + -0x60) = lVar26;
		//   *(long *)(unaff_x29 + -0x58) = unaff_x20;
		//   puVar3 = PTR_DAT_01433cb0;
		//   uVar17 = *(uint *)(unaff_x29 + -100);
		//   unaff_w19 = unaff_w28;
		//   if (unaff_w26 < unaff_w21) {
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w26,0);
		//     lVar25 = *(long *)puVar3;
		//     if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar25);
		//     }
		//     uVar23 = FUN_00a1c938(uVar13,uVar17);
		//     if ((uVar23 & 1) != 0) goto code_r0x00a1ec10;
		//   }
		//   for (; unaff_w19 < iVar19; unaff_w19 = unaff_w19 + 1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(unaff_x24,unaff_w19,0);
		//     lVar25 = *(long *)puVar3;
		//     if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar25);
		//     }
		//     uVar23 = FUN_00a1c938(uVar13,uVar17);
		//     if ((uVar23 & 1) == 0) {
		//       bVar6 = true;
		//       goto LAB_00a1ec94;
		//     }
		//   }
		//   bVar6 = false;
		// LAB_00a1ec94:
		//   lVar25 = unaff_x24;
		//   unaff_w28 = unaff_w19;
		//   if (unaff_w26 < unaff_w21) {
		//     *(int *)(unaff_x29 + -0x68) = iVar19;
		//     iVar20 = unaff_w21;
		//     if (!bVar6) {
		//       lVar25 = *(long *)(unaff_x29 + -0x60);
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       iVar27 = *(int *)(unaff_x29 + -0x68);
		//       lVar26 = 0;
		//       *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//       lVar4 = lVar30;
		//       unaff_w28 = iStack000000000000004c;
		//       iVar19 = iStack0000000000000044;
		//       iStack000000000000005c = iStack0000000000000048;
		//       iVar18 = unaff_w26;
		//       lVar29 = lVar25;
		//       goto joined_r0x00a1ee3c;
		//     }
		//     *(long *)(unaff_x29 + -0x80) = lVar30;
		//     if (unaff_w26 <= *(int *)(unaff_x29 + -0x70)) {
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       unaff_x25 = in_stack_00000090;
		//       goto LAB_00a1dda4;
		//     }
		//     unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//     unaff_x25 = in_stack_00000090;
		//     if (unaff_w19 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//     iVar19 = *(int *)(unaff_x29 + -0x68);
		//     if (unaff_w19 < iVar19) {
		//       while( true ) {
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar14 = FUN_00bd4a18(unaff_x20,unaff_w26,0);
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar15 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//         if (sVar14 != sVar15) break;
		//         unaff_w28 = unaff_w28 + 1;
		//         unaff_w26 = unaff_w26 + 1;
		//         if ((iVar19 <= unaff_w28) || (unaff_w21 <= unaff_w26)) break;
		//       }
		//     }
		//     lVar30 = *(long *)(unaff_x29 + -0x80);
		//     lVar26 = *(long *)(unaff_x29 + -0x60);
		//     iVar18 = unaff_w26;
		//     if ((unaff_w28 != iVar19) && (unaff_x20 = *(long *)(unaff_x29 + -0x58), unaff_w26 != unaff_w21))
		//     {
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       iVar20 = *(int *)(unaff_x29 + -0x70);
		//       unaff_w19 = unaff_w28 + -1;
		//       goto LAB_00a1edb4;
		//     }
		//   }
		//   else {
		//     lVar26 = *(long *)(unaff_x29 + -0x60);
		//     *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//     iStack000000000000008c = iStack0000000000000084;
		//     lVar4 = 0;
		//     unaff_x20 = lVar30;
		//     iVar27 = iVar19;
		//     iVar20 = iStack0000000000000080;
		//     iVar18 = iStack0000000000000088;
		//     lVar29 = lVar30;
		// joined_r0x00a1ee3c:
		//     lVar30 = lVar4;
		//     if (lVar29 == 0) {
		//       *(int *)(unaff_x29 + -0x84) = unaff_w23;
		//       puVar3 = PTR_DAT_01439928;
		//       if (iVar27 <= unaff_w19) goto LAB_00a1efd8;
		//       lVar30 = *(long *)(unaff_x29 + -0x58);
		//       if ((((unaff_w21 <= unaff_w26) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//           (uVar17 = *(uint *)(unaff_x29 + -100), (uVar17 >> 1 & 1) != 0)) ||
		//          (in_stack_00000020._4_4_ == 0)) goto LAB_00a1efdc;
		//       goto LAB_00a1ee84;
		//     }
		//   }
		//   goto LAB_00a1eb94;
		// code_r0x00a1ec10:
		//   lVar26 = *(long *)(unaff_x29 + -0x60);
		//   iVar18 = unaff_w26 + 1;
		//   goto LAB_00a1ec28;
		//   while( true ) {
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(unaff_x20,iVar18,0);
		//     cVar12 = FUN_00a1ba98(in_stack_00000090,uVar13);
		//     if (cVar12 != '\x01') break;
		// LAB_00a1edb4:
		//     iVar18 = iVar18 + -1;
		//     if (iVar18 <= iVar20) break;
		//   }
		//   do {
		//     if (unaff_w19 <= *(int *)(unaff_x29 + -0x6c)) break;
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(unaff_x24,unaff_w19,0);
		//     cVar12 = FUN_00a1ba98(in_stack_00000090,uVar13);
		//     if (cVar12 != '\x01') break;
		//     unaff_w19 = unaff_w19 + -1;
		//   } while( true );
		// LAB_00a1dcdc:
		//   if (iVar18 <= iVar20) goto LAB_00a1dd10;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar13 = FUN_00bd4a18(unaff_x20,iVar18,0);
		//   uVar23 = FUN_00a1c9cc(in_stack_00000090,uVar13);
		//   if ((uVar23 & 1) != 0) goto LAB_00a1dd10;
		//   iVar18 = iVar18 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   unaff_w22 = *(int *)(unaff_x29 + -0x6c);
		//   unaff_w27 = unaff_w26;
		//   unaff_w26 = iVar18;
		//   goto LAB_00a1dd1c;
		//   while( true ) {
		//     in_stack_00000020._4_4_ = 0;
		//     iStack0000000000000074 = 0;
		//     in_stack_00000060._4_4_ = 0;
		//     if (unaff_w21 <= unaff_w26) break;
		// LAB_00a1ee84:
		//     if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(lVar30,unaff_w26,0);
		//     lVar30 = *(long *)puVar3;
		//     if (((*(byte *)(lVar30 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar30 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar30);
		//     }
		//     uVar23 = FUN_00a19de8(uVar13);
		//     if ((uVar23 & 1) == 0) goto LAB_00a1efd8;
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(unaff_x24,unaff_w19,0);
		//     lVar30 = *(long *)puVar3;
		//     if (((*(byte *)(lVar30 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar30 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar30);
		//     }
		//     uVar23 = FUN_00a19de8(uVar13);
		//     if ((uVar23 & 1) == 0) goto LAB_00a1efd8;
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w26,0);
		//     uVar22 = FUN_00a1c494(in_stack_00000090,uVar13,uVar17);
		//     uVar16 = FUN_00a1bc08(in_stack_00000090,uVar22,iStack0000000000000074);
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(unaff_x24,unaff_w19,0);
		//     uVar22 = FUN_00a1c494(in_stack_00000090,uVar13,uVar17);
		//     bVar7 = FUN_00a1bc08(in_stack_00000090,uVar22,in_stack_00000060._4_4_);
		//     in_stack_00000020._4_4_ = (uVar16 & 0xff) - (uint)bVar7;
		//     if (in_stack_00000020._4_4_ != 0) goto LAB_00a1efd8;
		//     lVar30 = *(long *)(unaff_x29 + -0x58);
		//     unaff_w19 = unaff_w19 + 1;
		//     unaff_w26 = unaff_w26 + 1;
		//     if (iVar27 <= unaff_w19) break;
		//   }
		//   goto LAB_00a1f0a8;
		// LAB_00a1efd8:
		//   lVar30 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//   if ((*(int *)(unaff_x29 + -0x84) == 1) && (in_stack_00000020._4_4_ != 0)) {
		//     for (; unaff_w26 < unaff_w21; unaff_w26 = unaff_w26 + 1) {
		//       if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar13 = FUN_00bd4a18(lVar30,unaff_w26,0);
		//       lVar30 = *(long *)puVar3;
		//       if (((*(byte *)(lVar30 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar30 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar30);
		//       }
		//       uVar23 = FUN_00a19de8(uVar13);
		//       if ((uVar23 & 1) == 0) break;
		//       lVar30 = *(long *)(unaff_x29 + -0x58);
		//     }
		//     do {
		//       if (iVar27 <= unaff_w19) break;
		//       if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar13 = FUN_00bd4a18(unaff_x24,unaff_w19,0);
		//       lVar30 = *(long *)puVar3;
		//       if (((*(byte *)(lVar30 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar30 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar30);
		//       }
		//       uVar23 = FUN_00a19de8(uVar13);
		//       if ((uVar23 & 1) == 0) break;
		//       unaff_w19 = unaff_w19 + 1;
		//     } while( true );
		//   }
		//   if (in_stack_00000020._4_4_ != 0) goto LAB_00a1f11c;
		// LAB_00a1f0a8:
		//   if ((iStack000000000000003c < 0) || (-1 < iStack0000000000000038)) {
		//     if ((iStack000000000000003c < 0) && (-1 < iStack0000000000000038)) {
		//       in_stack_00000020._4_4_ = 1;
		//     }
		//     else {
		//       in_stack_00000020._4_4_ = iStack0000000000000038 - iStack000000000000003c;
		//       if ((in_stack_00000020._4_4_ == 0) &&
		//          (in_stack_00000020._4_4_ = iStack0000000000000030 - iStack0000000000000034,
		//          in_stack_00000020._4_4_ == 0)) {
		//         if (unaff_w19 == iVar27) {
		//           *in_stack_00000010 = 1;
		//         }
		//         if (unaff_w26 == unaff_w21) {
		//           in_stack_00000020._4_4_ = 0;
		//           *in_stack_00000008 = 1;
		//         }
		//         else {
		//           in_stack_00000020._4_4_ = 0;
		//         }
		//       }
		//     }
		//   }
		//   else {
		//     in_stack_00000020._4_4_ = -1;
		//   }
		// LAB_00a1f11c:
		//   if (unaff_w26 == unaff_w21) {
		//     if (unaff_w19 != iVar27) {
		//       in_stack_00000020._4_4_ = -1;
		//     }
		//   }
		//   else {
		//     in_stack_00000020._4_4_ = 1;
		//   }
		//   return in_stack_00000020._4_4_;
		// }
	}

	// RVA: 0xA24F70
	public override string ToString() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] MatchOutcome$$ToString @ 0xA24F70
		// // public override string ToString() { }
		//
		// undefined8 FUN_00a24f70(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   long *unaff_x20;
		//
		//   lVar1 = *unaff_x20;
		//   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar1);
		//     lVar1 = *unaff_x20;
		//   }
		//   *(undefined8 *)(*(long *)(lVar1 + 0xb8) + 8) = param_1;
		//   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar1);
		//     lVar1 = *unaff_x20;
		//   }
		//   return *(undefined8 *)(*(long *)(lVar1 + 0xb8) + 8);
		// }
	}
}
}
