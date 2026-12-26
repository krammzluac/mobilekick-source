// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4169 | Namespace: GooglePlayGames.BasicApi | Type: PlayGamesClientConfiguration
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi
{
public struct PlayGamesClientConfiguration
{
	// Fields
	public static readonly PlayGamesClientConfiguration DefaultConfiguration; // 0x0
	private readonly bool mEnableSavedGames; // 0x0
	private readonly string[] mScopes; // 0x8
	private readonly bool mRequestAuthCode; // 0x10
	private readonly bool mForceRefresh; // 0x11
	private readonly bool mHidePopups; // 0x12
	private readonly bool mRequestEmail; // 0x13
	private readonly bool mRequestIdToken; // 0x14
	private readonly string mAccountName; // 0x18
	private readonly InvitationReceivedDelegate mInvitationDelegate; // 0x20
	private readonly MatchDelegate mMatchDelegate; // 0x28

	// Properties
	public bool EnableSavedGames { get; }
	public bool IsHidingPopups { get; }
	public bool IsRequestingAuthCode { get; }
	public bool IsForcingRefresh { get; }
	public bool IsRequestingEmail { get; }
	public bool IsRequestingIdToken { get; }
	public string AccountName { get; }
	public string[] Scopes { get; }
	public InvitationReceivedDelegate InvitationDelegate { get; }
	public MatchDelegate MatchDelegate { get; }

	// Methods

	// RVA: 0x4E70CC
	private void .ctor(PlayGamesClientConfiguration.Builder builder) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$.ctor @ 0x4E70CC
		// // private void .ctor(PlayGamesClientConfiguration.Builder builder) { }
		//
		// bool FUN_004e70cc(void)
		//
		// {
		//   byte bVar1;
		//   uint in_w8;
		//   uint uVar2;
		//   undefined8 uVar3;
		//   ulong in_x9;
		//   long lVar4;
		//   byte *in_x10;
		//   ulong uVar5;
		//   long lVar6;
		//   byte *in_x11;
		//   uint in_w12;
		//   byte *in_x13;
		//   byte *pbVar7;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e70cc:
		//   if (in_w12 == in_x13[-2]) {
		//     if (in_w12 == in_x13[-1]) {
		//       pbVar7 = in_x13 + 8;
		//       if ((in_x13 < in_x10) && (in_x11 = in_x11 + 8, in_w12 == *in_x13)) goto LAB_004e7090;
		//     }
		//     else {
		//       in_x13 = in_x11 + 7;
		//     }
		//   }
		//   else {
		//     in_x13 = in_x11 + 6;
		//   }
		// LAB_004e7138:
		//   uVar2 = unaff_w22 - ((int)in_x10 - (int)in_x13);
		//   if (uVar2 <= in_w8) {
		//     in_w8 = uVar2;
		//   }
		//   *(uint *)(unaff_x19 + 0x14) = in_w8;
		//   if (in_w8 < 3) goto LAB_004e71e0;
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24;
		//   uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//   bVar1 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//   uVar5 = (ulong)bVar1 | 0x100;
		//   bVar1 = *unaff_x25;
		//   *(char *)(unaff_x19[0x2e0] + (ulong)uVar2) = (char)(in_w8 + 0xfd);
		//   *(short *)((long)unaff_x19 + uVar5 * 4 + 0xd8) =
		//        *(short *)((long)unaff_x19 + uVar5 * 4 + 0xd8) + 1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1) goto LAB_004e700c;
		// LAB_004e725c:
		//   FUN_004fe984();
		//   unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//   FUN_004e761c(*unaff_x19);
		//   if (*(int *)(*unaff_x19 + 0x20) == 0) {
		// LAB_004e735c:
		//     if (*(int *)(unaff_x20 + 0x20) == 0) {
		// LAB_004e7400:
		//       *(undefined4 *)((long)unaff_x19 + 0x4c) = 0xffffffff;
		//     }
		//     return false;
		//   }
		//   in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//   if (in_w8 < 0x103) {
		//     FUN_004e6334();
		//     in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		//     if ((unaff_w21 == 0) && (in_w8 < 0x103)) goto LAB_004e735c;
		//     if (in_w8 == 0) {
		//       *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//       if (unaff_w21 == 4) {
		//         FUN_004fe984();
		//         unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         FUN_004e761c(*unaff_x19);
		//         uVar2 = 2;
		//         if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//           uVar2 = 3;
		//         }
		//         if ((uVar2 | 1) == 3) {
		//           *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//         }
		//         if ((uVar2 | 2) == 2) goto LAB_004e735c;
		//         if (uVar2 != 1) goto LAB_004e73f0;
		//       }
		//       else if (*(int *)((long)unaff_x19 + 0x170c) != 0) {
		//         FUN_004fe984();
		//         unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         FUN_004e761c(*unaff_x19);
		//         if (*(int *)(*unaff_x19 + 0x20) == 0) goto LAB_004e735c;
		//       }
		//       if (unaff_w21 != 5) {
		//         if (unaff_w21 == 1) {
		//           FUN_004fe8bc();
		//         }
		//         else {
		//           FUN_004fe698();
		//           if (unaff_w21 == 3) {
		//             *(undefined2 *)(unaff_x19[0xf] + (ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) * 2) = 0;
		//             memset((void *)unaff_x19[0xf],0,(ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) << 1);
		//             if (*(int *)((long)unaff_x19 + 0xb4) == 0) {
		//               *(undefined4 *)((long)unaff_x19 + 0xac) = 0;
		//               unaff_x19[0x13] = 0;
		//               *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//             }
		//           }
		//         }
		//       }
		//       FUN_004e761c();
		//       if (*(int *)(unaff_x20 + 0x20) != 0) {
		// LAB_004e73f0:
		//         if (unaff_w21 != 4) {
		//           return false;
		//         }
		//         if (0 < (int)unaff_x19[6]) {
		//           uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//           if ((int)unaff_x19[6] == 2) {
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//             lVar4 = unaff_x19[5];
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             lVar4 = unaff_x19[5];
		//             lVar6 = unaff_x19[2];
		//             uVar5 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//           }
		//           else {
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             uVar5 = *(ulong *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)(uVar5 >> 8);
		//             lVar4 = unaff_x19[5];
		//             lVar6 = unaff_x19[2];
		//           }
		//           unaff_x19[5] = lVar4 + 1;
		//           *(char *)(lVar6 + lVar4) = (char)uVar5;
		//           FUN_004e761c();
		//           if (0 < (int)unaff_x19[6]) {
		//             *(int *)(unaff_x19 + 6) = -(int)unaff_x19[6];
		//           }
		//           return unaff_x19[5] == 0;
		//         }
		//         return true;
		//       }
		//       goto LAB_004e7400;
		//     }
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//     if (2 < in_w8) goto LAB_004e7048;
		//     in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//     in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//     if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//       pbVar7 = (byte *)(unaff_x19[0xc] + in_x9);
		//       bVar1 = pbVar7[-1];
		//       in_w12 = (uint)bVar1;
		//       if (((bVar1 == *pbVar7) && (bVar1 == pbVar7[1])) && (in_x11 = pbVar7 + 2, bVar1 == *in_x11))
		//       goto code_r0x004e7084;
		//     }
		//   }
		// LAB_004e71e0:
		//   bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//   uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//   *(byte *)(unaff_x19[0x2e0] + (ulong)uVar2) = bVar1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//   if (*(int *)((long)unaff_x19 + 0x170c) == (int)unaff_x19[0x2e1] + -1) goto LAB_004e725c;
		//   goto LAB_004e700c;
		// code_r0x004e7084:
		//   in_x10 = pbVar7 + 0x102;
		//   pbVar7 = (byte *)(unaff_x19[0xc] + in_x9 + 10);
		// LAB_004e7090:
		//   if (in_w12 != pbVar7[-7]) {
		//     in_x13 = in_x11 + 1;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 == pbVar7[-6]) {
		//     if (in_w12 != pbVar7[-5]) {
		//       in_x13 = in_x11 + 3;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar7[-4]) {
		//       in_x13 = in_x11 + 4;
		//       goto LAB_004e7138;
		//     }
		//     in_x13 = pbVar7;
		//     if (in_w12 != pbVar7[-3]) {
		//       in_x13 = in_x11 + 5;
		//       goto LAB_004e7138;
		//     }
		//     goto code_r0x004e70cc;
		//   }
		//   in_x13 = in_x11 + 2;
		//   goto LAB_004e7138;
		// }
	}

	// RVA: 0x4E70D4
	public bool get_EnableSavedGames() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$get_EnableSavedGames @ 0x4E70D4
		// // public bool get_EnableSavedGames() { }
		//
		// bool FUN_004e70d4(void)
		//
		// {
		//   byte bVar1;
		//   undefined1 in_ZR;
		//   uint in_w8;
		//   uint uVar2;
		//   undefined8 uVar3;
		//   ulong in_x9;
		//   long lVar4;
		//   byte *in_x10;
		//   ulong uVar5;
		//   long lVar6;
		//   byte *in_x11;
		//   uint in_w12;
		//   byte *in_x13;
		//   byte *pbVar7;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e70d4:
		//   if ((bool)in_ZR) {
		//     if (in_w12 == in_x13[-1]) {
		//       pbVar7 = in_x13 + 8;
		//       if ((in_x13 < in_x10) && (in_x11 = in_x11 + 8, in_w12 == *in_x13)) goto LAB_004e7090;
		//     }
		//     else {
		//       in_x13 = in_x11 + 7;
		//     }
		//   }
		//   else {
		//     in_x13 = in_x11 + 6;
		//   }
		// LAB_004e7138:
		//   uVar2 = unaff_w22 - ((int)in_x10 - (int)in_x13);
		//   if (uVar2 <= in_w8) {
		//     in_w8 = uVar2;
		//   }
		//   *(uint *)(unaff_x19 + 0x14) = in_w8;
		//   if (in_w8 < 3) goto LAB_004e71e0;
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24;
		//   uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//   bVar1 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//   uVar5 = (ulong)bVar1 | 0x100;
		//   bVar1 = *unaff_x25;
		//   *(char *)(unaff_x19[0x2e0] + (ulong)uVar2) = (char)(in_w8 + 0xfd);
		//   *(short *)((long)unaff_x19 + uVar5 * 4 + 0xd8) =
		//        *(short *)((long)unaff_x19 + uVar5 * 4 + 0xd8) + 1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1) goto LAB_004e700c;
		// LAB_004e725c:
		//   FUN_004fe984();
		//   unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//   FUN_004e761c(*unaff_x19);
		//   if (*(int *)(*unaff_x19 + 0x20) == 0) {
		// LAB_004e735c:
		//     if (*(int *)(unaff_x20 + 0x20) == 0) {
		// LAB_004e7400:
		//       *(undefined4 *)((long)unaff_x19 + 0x4c) = 0xffffffff;
		//     }
		//     return false;
		//   }
		//   in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//   if (in_w8 < 0x103) {
		//     FUN_004e6334();
		//     in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		//     if ((unaff_w21 == 0) && (in_w8 < 0x103)) goto LAB_004e735c;
		//     if (in_w8 == 0) {
		//       *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//       if (unaff_w21 == 4) {
		//         FUN_004fe984();
		//         unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         FUN_004e761c(*unaff_x19);
		//         uVar2 = 2;
		//         if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//           uVar2 = 3;
		//         }
		//         if ((uVar2 | 1) == 3) {
		//           *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//         }
		//         if ((uVar2 | 2) == 2) goto LAB_004e735c;
		//         if (uVar2 != 1) goto LAB_004e73f0;
		//       }
		//       else if (*(int *)((long)unaff_x19 + 0x170c) != 0) {
		//         FUN_004fe984();
		//         unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         FUN_004e761c(*unaff_x19);
		//         if (*(int *)(*unaff_x19 + 0x20) == 0) goto LAB_004e735c;
		//       }
		//       if (unaff_w21 != 5) {
		//         if (unaff_w21 == 1) {
		//           FUN_004fe8bc();
		//         }
		//         else {
		//           FUN_004fe698();
		//           if (unaff_w21 == 3) {
		//             *(undefined2 *)(unaff_x19[0xf] + (ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) * 2) = 0;
		//             memset((void *)unaff_x19[0xf],0,(ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) << 1);
		//             if (*(int *)((long)unaff_x19 + 0xb4) == 0) {
		//               *(undefined4 *)((long)unaff_x19 + 0xac) = 0;
		//               unaff_x19[0x13] = 0;
		//               *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//             }
		//           }
		//         }
		//       }
		//       FUN_004e761c();
		//       if (*(int *)(unaff_x20 + 0x20) != 0) {
		// LAB_004e73f0:
		//         if (unaff_w21 != 4) {
		//           return false;
		//         }
		//         if (0 < (int)unaff_x19[6]) {
		//           uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//           if ((int)unaff_x19[6] == 2) {
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//             lVar4 = unaff_x19[5];
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             lVar4 = unaff_x19[5];
		//             lVar6 = unaff_x19[2];
		//             uVar5 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//           }
		//           else {
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             uVar5 = *(ulong *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)(uVar5 >> 8);
		//             lVar4 = unaff_x19[5];
		//             lVar6 = unaff_x19[2];
		//           }
		//           unaff_x19[5] = lVar4 + 1;
		//           *(char *)(lVar6 + lVar4) = (char)uVar5;
		//           FUN_004e761c();
		//           if (0 < (int)unaff_x19[6]) {
		//             *(int *)(unaff_x19 + 6) = -(int)unaff_x19[6];
		//           }
		//           return unaff_x19[5] == 0;
		//         }
		//         return true;
		//       }
		//       goto LAB_004e7400;
		//     }
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//     if (2 < in_w8) goto LAB_004e7048;
		//     in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//     in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//     if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//       pbVar7 = (byte *)(unaff_x19[0xc] + in_x9);
		//       bVar1 = pbVar7[-1];
		//       in_w12 = (uint)bVar1;
		//       if (((bVar1 == *pbVar7) && (bVar1 == pbVar7[1])) && (in_x11 = pbVar7 + 2, bVar1 == *in_x11))
		//       goto code_r0x004e7084;
		//     }
		//   }
		// LAB_004e71e0:
		//   bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//   uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//   *(byte *)(unaff_x19[0x2e0] + (ulong)uVar2) = bVar1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//   if (*(int *)((long)unaff_x19 + 0x170c) == (int)unaff_x19[0x2e1] + -1) goto LAB_004e725c;
		//   goto LAB_004e700c;
		// code_r0x004e7084:
		//   in_x10 = pbVar7 + 0x102;
		//   pbVar7 = (byte *)(unaff_x19[0xc] + in_x9 + 10);
		// LAB_004e7090:
		//   if (in_w12 != pbVar7[-7]) {
		//     in_x13 = in_x11 + 1;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-6]) {
		//     in_x13 = in_x11 + 2;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-5]) {
		//     in_x13 = in_x11 + 3;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-4]) {
		//     in_x13 = in_x11 + 4;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-3]) {
		//     in_x13 = in_x11 + 5;
		//     goto LAB_004e7138;
		//   }
		//   in_ZR = in_w12 == pbVar7[-2];
		//   in_x13 = pbVar7;
		//   goto code_r0x004e70d4;
		// }
	}

	// RVA: 0x4E70DC
	public bool get_IsHidingPopups() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$get_IsHidingPopups @ 0x4E70DC
		// // public bool get_IsHidingPopups() { }
		//
		// bool FUN_004e70dc(void)
		//
		// {
		//   byte bVar1;
		//   uint in_w8;
		//   uint uVar2;
		//   undefined8 uVar3;
		//   ulong in_x9;
		//   long lVar4;
		//   byte *in_x10;
		//   ulong uVar5;
		//   long lVar6;
		//   byte *in_x11;
		//   uint in_w12;
		//   byte *in_x13;
		//   byte *pbVar7;
		//   uint in_w14;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e70dc:
		//   if (in_w12 == in_w14) {
		//     pbVar7 = in_x13 + 8;
		//     if ((in_x13 < in_x10) && (in_x11 = in_x11 + 8, in_w12 == *in_x13)) goto LAB_004e7090;
		//   }
		//   else {
		//     in_x13 = in_x11 + 7;
		//   }
		// LAB_004e7138:
		//   uVar2 = unaff_w22 - ((int)in_x10 - (int)in_x13);
		//   if (uVar2 <= in_w8) {
		//     in_w8 = uVar2;
		//   }
		//   *(uint *)(unaff_x19 + 0x14) = in_w8;
		//   if (in_w8 < 3) goto LAB_004e71e0;
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24;
		//   uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//   bVar1 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//   uVar5 = (ulong)bVar1 | 0x100;
		//   bVar1 = *unaff_x25;
		//   *(char *)(unaff_x19[0x2e0] + (ulong)uVar2) = (char)(in_w8 + 0xfd);
		//   *(short *)((long)unaff_x19 + uVar5 * 4 + 0xd8) =
		//        *(short *)((long)unaff_x19 + uVar5 * 4 + 0xd8) + 1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1) goto LAB_004e700c;
		// LAB_004e725c:
		//   FUN_004fe984();
		//   unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//   FUN_004e761c(*unaff_x19);
		//   if (*(int *)(*unaff_x19 + 0x20) == 0) {
		// LAB_004e735c:
		//     if (*(int *)(unaff_x20 + 0x20) == 0) {
		// LAB_004e7400:
		//       *(undefined4 *)((long)unaff_x19 + 0x4c) = 0xffffffff;
		//     }
		//     return false;
		//   }
		//   in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//   if (in_w8 < 0x103) {
		//     FUN_004e6334();
		//     in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		//     if ((unaff_w21 == 0) && (in_w8 < 0x103)) goto LAB_004e735c;
		//     if (in_w8 == 0) {
		//       *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//       if (unaff_w21 == 4) {
		//         FUN_004fe984();
		//         unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         FUN_004e761c(*unaff_x19);
		//         uVar2 = 2;
		//         if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//           uVar2 = 3;
		//         }
		//         if ((uVar2 | 1) == 3) {
		//           *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//         }
		//         if ((uVar2 | 2) == 2) goto LAB_004e735c;
		//         if (uVar2 != 1) goto LAB_004e73f0;
		//       }
		//       else if (*(int *)((long)unaff_x19 + 0x170c) != 0) {
		//         FUN_004fe984();
		//         unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         FUN_004e761c(*unaff_x19);
		//         if (*(int *)(*unaff_x19 + 0x20) == 0) goto LAB_004e735c;
		//       }
		//       if (unaff_w21 != 5) {
		//         if (unaff_w21 == 1) {
		//           FUN_004fe8bc();
		//         }
		//         else {
		//           FUN_004fe698();
		//           if (unaff_w21 == 3) {
		//             *(undefined2 *)(unaff_x19[0xf] + (ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) * 2) = 0;
		//             memset((void *)unaff_x19[0xf],0,(ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) << 1);
		//             if (*(int *)((long)unaff_x19 + 0xb4) == 0) {
		//               *(undefined4 *)((long)unaff_x19 + 0xac) = 0;
		//               unaff_x19[0x13] = 0;
		//               *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//             }
		//           }
		//         }
		//       }
		//       FUN_004e761c();
		//       if (*(int *)(unaff_x20 + 0x20) != 0) {
		// LAB_004e73f0:
		//         if (unaff_w21 != 4) {
		//           return false;
		//         }
		//         if (0 < (int)unaff_x19[6]) {
		//           uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//           if ((int)unaff_x19[6] == 2) {
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//             lVar4 = unaff_x19[5];
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             lVar4 = unaff_x19[5];
		//             lVar6 = unaff_x19[2];
		//             uVar5 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//           }
		//           else {
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             uVar5 = *(ulong *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)(uVar5 >> 8);
		//             lVar4 = unaff_x19[5];
		//             lVar6 = unaff_x19[2];
		//           }
		//           unaff_x19[5] = lVar4 + 1;
		//           *(char *)(lVar6 + lVar4) = (char)uVar5;
		//           FUN_004e761c();
		//           if (0 < (int)unaff_x19[6]) {
		//             *(int *)(unaff_x19 + 6) = -(int)unaff_x19[6];
		//           }
		//           return unaff_x19[5] == 0;
		//         }
		//         return true;
		//       }
		//       goto LAB_004e7400;
		//     }
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//     if (2 < in_w8) goto LAB_004e7048;
		//     in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//     in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//     if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//       pbVar7 = (byte *)(unaff_x19[0xc] + in_x9);
		//       bVar1 = pbVar7[-1];
		//       in_w12 = (uint)bVar1;
		//       if (((bVar1 == *pbVar7) && (bVar1 == pbVar7[1])) && (in_x11 = pbVar7 + 2, bVar1 == *in_x11))
		//       goto code_r0x004e7084;
		//     }
		//   }
		// LAB_004e71e0:
		//   bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//   uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//   *(byte *)(unaff_x19[0x2e0] + (ulong)uVar2) = bVar1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//   if (*(int *)((long)unaff_x19 + 0x170c) == (int)unaff_x19[0x2e1] + -1) goto LAB_004e725c;
		//   goto LAB_004e700c;
		// code_r0x004e7084:
		//   in_x10 = pbVar7 + 0x102;
		//   pbVar7 = (byte *)(unaff_x19[0xc] + in_x9 + 10);
		// LAB_004e7090:
		//   if (in_w12 != pbVar7[-7]) {
		//     in_x13 = in_x11 + 1;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-6]) {
		//     in_x13 = in_x11 + 2;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-5]) {
		//     in_x13 = in_x11 + 3;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-4]) {
		//     in_x13 = in_x11 + 4;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-3]) {
		//     in_x13 = in_x11 + 5;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-2]) {
		//     in_x13 = in_x11 + 6;
		//     goto LAB_004e7138;
		//   }
		//   in_w14 = (uint)pbVar7[-1];
		//   in_x13 = pbVar7;
		//   goto code_r0x004e70dc;
		// }
	}

	// RVA: 0x4E70E4
	public bool get_IsRequestingAuthCode() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$get_IsRequestingAuthCode @ 0x4E70E4
		// // public bool get_IsRequestingAuthCode() { }
		//
		// bool FUN_004e70e4(void)
		//
		// {
		//   byte bVar1;
		//   uint in_w8;
		//   uint uVar2;
		//   undefined8 uVar3;
		//   ulong in_x9;
		//   long lVar4;
		//   byte *in_x10;
		//   ulong uVar5;
		//   long lVar6;
		//   byte *in_x11;
		//   uint in_w12;
		//   byte *in_x13;
		//   byte *pbVar7;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e70e4:
		//   pbVar7 = in_x13 + 8;
		//   if ((in_x13 < in_x10) && (in_x11 = in_x11 + 8, in_w12 == *in_x13)) goto LAB_004e7090;
		// LAB_004e7138:
		//   uVar2 = unaff_w22 - ((int)in_x10 - (int)in_x13);
		//   if (uVar2 <= in_w8) {
		//     in_w8 = uVar2;
		//   }
		//   *(uint *)(unaff_x19 + 0x14) = in_w8;
		//   if (in_w8 < 3) goto LAB_004e71e0;
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24;
		//   uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//   bVar1 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//   uVar5 = (ulong)bVar1 | 0x100;
		//   bVar1 = *unaff_x25;
		//   *(char *)(unaff_x19[0x2e0] + (ulong)uVar2) = (char)(in_w8 + 0xfd);
		//   *(short *)((long)unaff_x19 + uVar5 * 4 + 0xd8) =
		//        *(short *)((long)unaff_x19 + uVar5 * 4 + 0xd8) + 1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1) goto LAB_004e700c;
		// LAB_004e725c:
		//   FUN_004fe984();
		//   unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//   FUN_004e761c(*unaff_x19);
		//   if (*(int *)(*unaff_x19 + 0x20) == 0) {
		// LAB_004e735c:
		//     if (*(int *)(unaff_x20 + 0x20) == 0) {
		// LAB_004e7400:
		//       *(undefined4 *)((long)unaff_x19 + 0x4c) = 0xffffffff;
		//     }
		//     return false;
		//   }
		//   in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//   if (in_w8 < 0x103) {
		//     FUN_004e6334();
		//     in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		//     if ((unaff_w21 == 0) && (in_w8 < 0x103)) goto LAB_004e735c;
		//     if (in_w8 == 0) {
		//       *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//       if (unaff_w21 == 4) {
		//         FUN_004fe984();
		//         unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         FUN_004e761c(*unaff_x19);
		//         uVar2 = 2;
		//         if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//           uVar2 = 3;
		//         }
		//         if ((uVar2 | 1) == 3) {
		//           *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//         }
		//         if ((uVar2 | 2) == 2) goto LAB_004e735c;
		//         if (uVar2 != 1) goto LAB_004e73f0;
		//       }
		//       else if (*(int *)((long)unaff_x19 + 0x170c) != 0) {
		//         FUN_004fe984();
		//         unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         FUN_004e761c(*unaff_x19);
		//         if (*(int *)(*unaff_x19 + 0x20) == 0) goto LAB_004e735c;
		//       }
		//       if (unaff_w21 != 5) {
		//         if (unaff_w21 == 1) {
		//           FUN_004fe8bc();
		//         }
		//         else {
		//           FUN_004fe698();
		//           if (unaff_w21 == 3) {
		//             *(undefined2 *)(unaff_x19[0xf] + (ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) * 2) = 0;
		//             memset((void *)unaff_x19[0xf],0,(ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) << 1);
		//             if (*(int *)((long)unaff_x19 + 0xb4) == 0) {
		//               *(undefined4 *)((long)unaff_x19 + 0xac) = 0;
		//               unaff_x19[0x13] = 0;
		//               *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//             }
		//           }
		//         }
		//       }
		//       FUN_004e761c();
		//       if (*(int *)(unaff_x20 + 0x20) != 0) {
		// LAB_004e73f0:
		//         if (unaff_w21 != 4) {
		//           return false;
		//         }
		//         if (0 < (int)unaff_x19[6]) {
		//           uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//           if ((int)unaff_x19[6] == 2) {
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//             lVar4 = unaff_x19[5];
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             lVar4 = unaff_x19[5];
		//             lVar6 = unaff_x19[2];
		//             uVar5 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//           }
		//           else {
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             uVar5 = *(ulong *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)(uVar5 >> 8);
		//             lVar4 = unaff_x19[5];
		//             lVar6 = unaff_x19[2];
		//           }
		//           unaff_x19[5] = lVar4 + 1;
		//           *(char *)(lVar6 + lVar4) = (char)uVar5;
		//           FUN_004e761c();
		//           if (0 < (int)unaff_x19[6]) {
		//             *(int *)(unaff_x19 + 6) = -(int)unaff_x19[6];
		//           }
		//           return unaff_x19[5] == 0;
		//         }
		//         return true;
		//       }
		//       goto LAB_004e7400;
		//     }
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//     if (2 < in_w8) goto LAB_004e7048;
		//     in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//     in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//     if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//       pbVar7 = (byte *)(unaff_x19[0xc] + in_x9);
		//       bVar1 = pbVar7[-1];
		//       in_w12 = (uint)bVar1;
		//       if (((bVar1 == *pbVar7) && (bVar1 == pbVar7[1])) && (in_x11 = pbVar7 + 2, bVar1 == *in_x11))
		//       goto code_r0x004e7084;
		//     }
		//   }
		// LAB_004e71e0:
		//   bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//   uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//   *(byte *)(unaff_x19[0x2e0] + (ulong)uVar2) = bVar1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//   if (*(int *)((long)unaff_x19 + 0x170c) == (int)unaff_x19[0x2e1] + -1) goto LAB_004e725c;
		//   goto LAB_004e700c;
		// code_r0x004e7084:
		//   in_x10 = pbVar7 + 0x102;
		//   pbVar7 = (byte *)(unaff_x19[0xc] + in_x9 + 10);
		// LAB_004e7090:
		//   if (in_w12 != pbVar7[-7]) {
		//     in_x13 = in_x11 + 1;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 == pbVar7[-6]) {
		//     if (in_w12 != pbVar7[-5]) {
		//       in_x13 = in_x11 + 3;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar7[-4]) {
		//       in_x13 = in_x11 + 4;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar7[-3]) {
		//       in_x13 = in_x11 + 5;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar7[-2]) {
		//       in_x13 = in_x11 + 6;
		//       goto LAB_004e7138;
		//     }
		//     in_x13 = pbVar7;
		//     if (in_w12 != pbVar7[-1]) {
		//       in_x13 = in_x11 + 7;
		//       goto LAB_004e7138;
		//     }
		//     goto code_r0x004e70e4;
		//   }
		//   in_x13 = in_x11 + 2;
		//   goto LAB_004e7138;
		// }
	}

	// RVA: 0x4E70EC
	public bool get_IsForcingRefresh() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$get_IsForcingRefresh @ 0x4E70EC
		// // public bool get_IsForcingRefresh() { }
		//
		// bool FUN_004e70ec(void)
		//
		// {
		//   byte bVar1;
		//   undefined1 in_CY;
		//   uint in_w8;
		//   uint uVar2;
		//   undefined8 uVar3;
		//   ulong in_x9;
		//   long lVar4;
		//   byte *in_x10;
		//   ulong uVar5;
		//   long lVar6;
		//   byte *in_x11;
		//   byte *pbVar7;
		//   uint in_w12;
		//   byte *in_x13;
		//   uint in_w14;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e70ec:
		//   if ((!(bool)in_CY) && (in_x11 = in_x11 + 8, pbVar7 = in_x13, in_w12 == in_w14)) goto LAB_004e7090;
		//   pbVar7 = in_x13 + -8;
		// LAB_004e7138:
		//   uVar2 = unaff_w22 - ((int)in_x10 - (int)pbVar7);
		//   if (uVar2 <= in_w8) {
		//     in_w8 = uVar2;
		//   }
		//   *(uint *)(unaff_x19 + 0x14) = in_w8;
		//   if (in_w8 < 3) goto LAB_004e71e0;
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24;
		//   uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//   bVar1 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//   uVar5 = (ulong)bVar1 | 0x100;
		//   bVar1 = *unaff_x25;
		//   *(char *)(unaff_x19[0x2e0] + (ulong)uVar2) = (char)(in_w8 + 0xfd);
		//   *(short *)((long)unaff_x19 + uVar5 * 4 + 0xd8) =
		//        *(short *)((long)unaff_x19 + uVar5 * 4 + 0xd8) + 1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1) goto LAB_004e700c;
		// LAB_004e725c:
		//   FUN_004fe984();
		//   unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//   FUN_004e761c(*unaff_x19);
		//   if (*(int *)(*unaff_x19 + 0x20) == 0) {
		// LAB_004e735c:
		//     if (*(int *)(unaff_x20 + 0x20) == 0) {
		// LAB_004e7400:
		//       *(undefined4 *)((long)unaff_x19 + 0x4c) = 0xffffffff;
		//     }
		//     return false;
		//   }
		//   in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//   if (in_w8 < 0x103) {
		//     FUN_004e6334();
		//     in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		//     if ((unaff_w21 == 0) && (in_w8 < 0x103)) goto LAB_004e735c;
		//     if (in_w8 == 0) {
		//       *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//       if (unaff_w21 == 4) {
		//         FUN_004fe984();
		//         unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         FUN_004e761c(*unaff_x19);
		//         uVar2 = 2;
		//         if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//           uVar2 = 3;
		//         }
		//         if ((uVar2 | 1) == 3) {
		//           *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//         }
		//         if ((uVar2 | 2) == 2) goto LAB_004e735c;
		//         if (uVar2 != 1) goto LAB_004e73f0;
		//       }
		//       else if (*(int *)((long)unaff_x19 + 0x170c) != 0) {
		//         FUN_004fe984();
		//         unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         FUN_004e761c(*unaff_x19);
		//         if (*(int *)(*unaff_x19 + 0x20) == 0) goto LAB_004e735c;
		//       }
		//       if (unaff_w21 != 5) {
		//         if (unaff_w21 == 1) {
		//           FUN_004fe8bc();
		//         }
		//         else {
		//           FUN_004fe698();
		//           if (unaff_w21 == 3) {
		//             *(undefined2 *)(unaff_x19[0xf] + (ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) * 2) = 0;
		//             memset((void *)unaff_x19[0xf],0,(ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) << 1);
		//             if (*(int *)((long)unaff_x19 + 0xb4) == 0) {
		//               *(undefined4 *)((long)unaff_x19 + 0xac) = 0;
		//               unaff_x19[0x13] = 0;
		//               *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//             }
		//           }
		//         }
		//       }
		//       FUN_004e761c();
		//       if (*(int *)(unaff_x20 + 0x20) != 0) {
		// LAB_004e73f0:
		//         if (unaff_w21 != 4) {
		//           return false;
		//         }
		//         if (0 < (int)unaff_x19[6]) {
		//           uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//           if ((int)unaff_x19[6] == 2) {
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//             lVar4 = unaff_x19[5];
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             lVar4 = unaff_x19[5];
		//             lVar6 = unaff_x19[2];
		//             uVar5 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//           }
		//           else {
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             uVar5 = *(ulong *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)(uVar5 >> 8);
		//             lVar4 = unaff_x19[5];
		//             lVar6 = unaff_x19[2];
		//           }
		//           unaff_x19[5] = lVar4 + 1;
		//           *(char *)(lVar6 + lVar4) = (char)uVar5;
		//           FUN_004e761c();
		//           if (0 < (int)unaff_x19[6]) {
		//             *(int *)(unaff_x19 + 6) = -(int)unaff_x19[6];
		//           }
		//           return unaff_x19[5] == 0;
		//         }
		//         return true;
		//       }
		//       goto LAB_004e7400;
		//     }
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//     if (2 < in_w8) goto LAB_004e7048;
		//     in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//     in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//     if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//       pbVar7 = (byte *)(unaff_x19[0xc] + in_x9);
		//       bVar1 = pbVar7[-1];
		//       in_w12 = (uint)bVar1;
		//       if (((bVar1 == *pbVar7) && (bVar1 == pbVar7[1])) && (in_x11 = pbVar7 + 2, bVar1 == *in_x11))
		//       goto code_r0x004e7084;
		//     }
		//   }
		// LAB_004e71e0:
		//   bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//   uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//   *(byte *)(unaff_x19[0x2e0] + (ulong)uVar2) = bVar1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//   if (*(int *)((long)unaff_x19 + 0x170c) == (int)unaff_x19[0x2e1] + -1) goto LAB_004e725c;
		//   goto LAB_004e700c;
		// code_r0x004e7084:
		//   in_x10 = pbVar7 + 0x102;
		//   pbVar7 = (byte *)(unaff_x19[0xc] + in_x9 + 10);
		// LAB_004e7090:
		//   if (in_w12 != pbVar7[-7]) {
		//     pbVar7 = in_x11 + 1;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-6]) {
		//     pbVar7 = in_x11 + 2;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-5]) {
		//     pbVar7 = in_x11 + 3;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-4]) {
		//     pbVar7 = in_x11 + 4;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-3]) {
		//     pbVar7 = in_x11 + 5;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-2]) {
		//     pbVar7 = in_x11 + 6;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-1]) {
		//     pbVar7 = in_x11 + 7;
		//     goto LAB_004e7138;
		//   }
		//   in_CY = in_x10 <= pbVar7;
		//   in_x13 = pbVar7 + 8;
		//   in_w14 = (uint)*pbVar7;
		//   goto code_r0x004e70ec;
		// }
	}

	// RVA: 0x4E70F4
	public bool get_IsRequestingEmail() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$get_IsRequestingEmail @ 0x4E70F4
		// // public bool get_IsRequestingEmail() { }
		//
		// bool FUN_004e70f4(void)
		//
		// {
		//   byte bVar1;
		//   undefined1 in_ZR;
		//   uint in_w8;
		//   uint uVar2;
		//   undefined8 uVar3;
		//   ulong in_x9;
		//   long lVar4;
		//   byte *in_x10;
		//   ulong uVar5;
		//   long lVar6;
		//   byte *in_x11;
		//   byte *pbVar7;
		//   uint in_w12;
		//   byte *in_x13;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e70f4:
		//   in_x11 = in_x11 + 8;
		//   pbVar7 = in_x13;
		//   if ((bool)in_ZR) goto LAB_004e7090;
		// LAB_004e70fc:
		//   pbVar7 = in_x13 + -8;
		// LAB_004e7138:
		//   uVar2 = unaff_w22 - ((int)in_x10 - (int)pbVar7);
		//   if (uVar2 <= in_w8) {
		//     in_w8 = uVar2;
		//   }
		//   *(uint *)(unaff_x19 + 0x14) = in_w8;
		//   if (in_w8 < 3) goto LAB_004e71e0;
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24;
		//   uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//   bVar1 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//   uVar5 = (ulong)bVar1 | 0x100;
		//   bVar1 = *unaff_x25;
		//   *(char *)(unaff_x19[0x2e0] + (ulong)uVar2) = (char)(in_w8 + 0xfd);
		//   *(short *)((long)unaff_x19 + uVar5 * 4 + 0xd8) =
		//        *(short *)((long)unaff_x19 + uVar5 * 4 + 0xd8) + 1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1) goto LAB_004e700c;
		// LAB_004e725c:
		//   FUN_004fe984();
		//   unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//   FUN_004e761c(*unaff_x19);
		//   if (*(int *)(*unaff_x19 + 0x20) == 0) {
		// LAB_004e735c:
		//     if (*(int *)(unaff_x20 + 0x20) == 0) {
		// LAB_004e7400:
		//       *(undefined4 *)((long)unaff_x19 + 0x4c) = 0xffffffff;
		//     }
		//     return false;
		//   }
		//   in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//   if (in_w8 < 0x103) {
		//     FUN_004e6334();
		//     in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		//     if ((unaff_w21 == 0) && (in_w8 < 0x103)) goto LAB_004e735c;
		//     if (in_w8 == 0) {
		//       *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//       if (unaff_w21 == 4) {
		//         FUN_004fe984();
		//         unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         FUN_004e761c(*unaff_x19);
		//         uVar2 = 2;
		//         if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//           uVar2 = 3;
		//         }
		//         if ((uVar2 | 1) == 3) {
		//           *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//         }
		//         if ((uVar2 | 2) == 2) goto LAB_004e735c;
		//         if (uVar2 != 1) goto LAB_004e73f0;
		//       }
		//       else if (*(int *)((long)unaff_x19 + 0x170c) != 0) {
		//         FUN_004fe984();
		//         unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         FUN_004e761c(*unaff_x19);
		//         if (*(int *)(*unaff_x19 + 0x20) == 0) goto LAB_004e735c;
		//       }
		//       if (unaff_w21 != 5) {
		//         if (unaff_w21 == 1) {
		//           FUN_004fe8bc();
		//         }
		//         else {
		//           FUN_004fe698();
		//           if (unaff_w21 == 3) {
		//             *(undefined2 *)(unaff_x19[0xf] + (ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) * 2) = 0;
		//             memset((void *)unaff_x19[0xf],0,(ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) << 1);
		//             if (*(int *)((long)unaff_x19 + 0xb4) == 0) {
		//               *(undefined4 *)((long)unaff_x19 + 0xac) = 0;
		//               unaff_x19[0x13] = 0;
		//               *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//             }
		//           }
		//         }
		//       }
		//       FUN_004e761c();
		//       if (*(int *)(unaff_x20 + 0x20) != 0) {
		// LAB_004e73f0:
		//         if (unaff_w21 != 4) {
		//           return false;
		//         }
		//         if (0 < (int)unaff_x19[6]) {
		//           uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//           if ((int)unaff_x19[6] == 2) {
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//             lVar4 = unaff_x19[5];
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//             uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             lVar4 = unaff_x19[5];
		//             lVar6 = unaff_x19[2];
		//             uVar5 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//           }
		//           else {
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//             uVar5 = *(ulong *)(unaff_x20 + 0x60);
		//             lVar4 = unaff_x19[5];
		//             unaff_x19[5] = lVar4 + 1;
		//             *(char *)(unaff_x19[2] + lVar4) = (char)(uVar5 >> 8);
		//             lVar4 = unaff_x19[5];
		//             lVar6 = unaff_x19[2];
		//           }
		//           unaff_x19[5] = lVar4 + 1;
		//           *(char *)(lVar6 + lVar4) = (char)uVar5;
		//           FUN_004e761c();
		//           if (0 < (int)unaff_x19[6]) {
		//             *(int *)(unaff_x19 + 6) = -(int)unaff_x19[6];
		//           }
		//           return unaff_x19[5] == 0;
		//         }
		//         return true;
		//       }
		//       goto LAB_004e7400;
		//     }
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//     if (2 < in_w8) goto LAB_004e7048;
		//     in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//     in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//     if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//       pbVar7 = (byte *)(unaff_x19[0xc] + in_x9);
		//       bVar1 = pbVar7[-1];
		//       in_w12 = (uint)bVar1;
		//       if (((bVar1 == *pbVar7) && (bVar1 == pbVar7[1])) && (in_x11 = pbVar7 + 2, bVar1 == *in_x11))
		//       goto code_r0x004e7084;
		//     }
		//   }
		// LAB_004e71e0:
		//   bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//   uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//   *(byte *)(unaff_x19[0x2e0] + (ulong)uVar2) = bVar1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//   if (*(int *)((long)unaff_x19 + 0x170c) == (int)unaff_x19[0x2e1] + -1) goto LAB_004e725c;
		//   goto LAB_004e700c;
		// code_r0x004e7084:
		//   in_x10 = pbVar7 + 0x102;
		//   pbVar7 = (byte *)(unaff_x19[0xc] + in_x9 + 10);
		// LAB_004e7090:
		//   if (in_w12 != pbVar7[-7]) {
		//     pbVar7 = in_x11 + 1;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-6]) {
		//     pbVar7 = in_x11 + 2;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-5]) {
		//     pbVar7 = in_x11 + 3;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-4]) {
		//     pbVar7 = in_x11 + 4;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-3]) {
		//     pbVar7 = in_x11 + 5;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-2]) {
		//     pbVar7 = in_x11 + 6;
		//     goto LAB_004e7138;
		//   }
		//   if (in_w12 != pbVar7[-1]) {
		//     pbVar7 = in_x11 + 7;
		//     goto LAB_004e7138;
		//   }
		//   in_x13 = pbVar7 + 8;
		//   if (pbVar7 < in_x10) goto code_r0x004e70f0;
		//   goto LAB_004e70fc;
		// code_r0x004e70f0:
		//   in_ZR = in_w12 == *pbVar7;
		//   goto code_r0x004e70f4;
		// }
	}

	// RVA: 0x4E70FC
	public bool get_IsRequestingIdToken() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$get_IsRequestingIdToken @ 0x4E70FC
		// // public bool get_IsRequestingIdToken() { }
		//
		// bool FUN_004e70fc(void)
		//
		// {
		//   char cVar1;
		//   byte bVar2;
		//   char cVar3;
		//   uint in_w8;
		//   uint uVar4;
		//   undefined8 uVar5;
		//   ulong in_x9;
		//   long lVar6;
		//   char *in_x10;
		//   ulong uVar7;
		//   long lVar8;
		//   char *pcVar9;
		//   char *pcVar10;
		//   char *in_x13;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e70fc:
		//   pcVar9 = in_x13 + -8;
		// LAB_004e7138:
		//   uVar4 = unaff_w22 - ((int)in_x10 - (int)pcVar9);
		//   if (uVar4 <= in_w8) {
		//     in_w8 = uVar4;
		//   }
		//   *(uint *)(unaff_x19 + 0x14) = in_w8;
		//   if (in_w8 < 3) goto LAB_004e71e0;
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24;
		//   uVar4 = *(uint *)((long)unaff_x19 + 0x170c);
		//   bVar2 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar4 + 1;
		//   uVar7 = (ulong)bVar2 | 0x100;
		//   bVar2 = *unaff_x25;
		//   *(char *)(unaff_x19[0x2e0] + (ulong)uVar4) = (char)(in_w8 + 0xfd);
		//   *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) =
		//        *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) + 1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar2 * 4 + 0x9c8) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar2 * 4 + 0x9c8) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1) goto LAB_004e700c;
		//   do {
		//     FUN_004fe984();
		//     unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//     FUN_004e761c(*unaff_x19);
		//     if (*(int *)(*unaff_x19 + 0x20) == 0) {
		// LAB_004e735c:
		//       if (*(int *)(unaff_x20 + 0x20) == 0) {
		// LAB_004e7400:
		//         *(undefined4 *)((long)unaff_x19 + 0x4c) = 0xffffffff;
		//       }
		//       return false;
		//     }
		//     in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//     do {
		//       if (in_w8 < 0x103) {
		//         FUN_004e6334();
		//         in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		//         if ((unaff_w21 == 0) && (in_w8 < 0x103)) goto LAB_004e735c;
		//         if (in_w8 == 0) {
		//           *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//           if (unaff_w21 == 4) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             uVar4 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar4 = 3;
		//             }
		//             if ((uVar4 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar4 | 2) == 2) goto LAB_004e735c;
		//             if (uVar4 != 1) goto LAB_004e73f0;
		//           }
		//           else if (*(int *)((long)unaff_x19 + 0x170c) != 0) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             if (*(int *)(*unaff_x19 + 0x20) == 0) goto LAB_004e735c;
		//           }
		//           if (unaff_w21 != 5) {
		//             if (unaff_w21 == 1) {
		//               FUN_004fe8bc();
		//             }
		//             else {
		//               FUN_004fe698();
		//               if (unaff_w21 == 3) {
		//                 *(undefined2 *)(unaff_x19[0xf] + (ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) * 2)
		//                      = 0;
		//                 memset((void *)unaff_x19[0xf],0,(ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) << 1);
		//                 if (*(int *)((long)unaff_x19 + 0xb4) == 0) {
		//                   *(undefined4 *)((long)unaff_x19 + 0xac) = 0;
		//                   unaff_x19[0x13] = 0;
		//                   *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//                 }
		//               }
		//             }
		//           }
		//           FUN_004e761c();
		//           if (*(int *)(unaff_x20 + 0x20) != 0) {
		// LAB_004e73f0:
		//             if (unaff_w21 != 4) {
		//               return false;
		//             }
		//             if (0 < (int)unaff_x19[6]) {
		//               uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)uVar5;
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 8);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x18);
		//                 lVar6 = unaff_x19[5];
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)uVar5;
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 8);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 lVar8 = unaff_x19[2];
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x18);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)(uVar7 >> 8);
		//                 lVar6 = unaff_x19[5];
		//                 lVar8 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar6 + 1;
		//               *(char *)(lVar8 + lVar6) = (char)uVar7;
		//               FUN_004e761c();
		//               if (0 < (int)unaff_x19[6]) {
		//                 *(int *)(unaff_x19 + 6) = -(int)unaff_x19[6];
		//               }
		//               return unaff_x19[5] == 0;
		//             }
		//             return true;
		//           }
		//           goto LAB_004e7400;
		//         }
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//         if (2 < in_w8) goto LAB_004e7048;
		//         in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//       }
		//       else {
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//         in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//           pcVar10 = (char *)(unaff_x19[0xc] + in_x9);
		//           cVar3 = pcVar10[-1];
		//           if (((cVar3 == *pcVar10) && (cVar3 == pcVar10[1])) &&
		//              (pcVar9 = pcVar10 + 2, cVar3 == *pcVar9)) {
		//             in_x10 = pcVar10 + 0x102;
		//             pcVar10 = (char *)(unaff_x19[0xc] + in_x9 + 10);
		//             goto LAB_004e7090;
		//           }
		//         }
		//       }
		// LAB_004e71e0:
		//       bVar2 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar4 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar4 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar4) = bVar2;
		//       *(short *)((long)unaff_x19 + (ulong)bVar2 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar2 * 4 + 0xd4) + 1;
		//       in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// LAB_004e7090:
		//   if (cVar3 != pcVar10[-7]) goto LAB_004e7104;
		//   if (cVar3 != pcVar10[-6]) {
		//     pcVar9 = pcVar9 + 2;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar3 != pcVar10[-5]) {
		//     pcVar9 = pcVar9 + 3;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar3 != pcVar10[-4]) {
		//     pcVar9 = pcVar9 + 4;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar3 != pcVar10[-3]) {
		//     pcVar9 = pcVar9 + 5;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar3 != pcVar10[-2]) {
		//     pcVar9 = pcVar9 + 6;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar3 != pcVar10[-1]) {
		//     pcVar9 = pcVar9 + 7;
		//     goto LAB_004e7138;
		//   }
		//   in_x13 = pcVar10 + 8;
		//   cVar1 = *pcVar10;
		//   if ((in_x10 <= pcVar10) || (pcVar9 = pcVar9 + 8, pcVar10 = in_x13, cVar3 != cVar1))
		//   goto code_r0x004e70fc;
		//   goto LAB_004e7090;
		// LAB_004e7104:
		//   pcVar9 = pcVar9 + 1;
		//   goto LAB_004e7138;
		// }
	}

	// RVA: 0x4E7104
	public string get_AccountName() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$get_AccountName @ 0x4E7104
		// // public string get_AccountName() { }
		//
		// bool FUN_004e7104(void)
		//
		// {
		//   byte bVar1;
		//   char cVar2;
		//   char *pcVar3;
		//   uint in_w8;
		//   uint uVar4;
		//   undefined8 uVar5;
		//   ulong in_x9;
		//   long lVar6;
		//   char *in_x10;
		//   ulong uVar7;
		//   long lVar8;
		//   char *in_x11;
		//   char *pcVar9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e7104:
		//   pcVar9 = in_x11 + 1;
		// LAB_004e7138:
		//   uVar4 = unaff_w22 - ((int)in_x10 - (int)pcVar9);
		//   if (uVar4 <= in_w8) {
		//     in_w8 = uVar4;
		//   }
		//   *(uint *)(unaff_x19 + 0x14) = in_w8;
		//   if (in_w8 < 3) goto LAB_004e71e0;
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24;
		//   uVar4 = *(uint *)((long)unaff_x19 + 0x170c);
		//   bVar1 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar4 + 1;
		//   uVar7 = (ulong)bVar1 | 0x100;
		//   bVar1 = *unaff_x25;
		//   *(char *)(unaff_x19[0x2e0] + (ulong)uVar4) = (char)(in_w8 + 0xfd);
		//   *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) =
		//        *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) + 1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1) goto LAB_004e700c;
		//   do {
		//     FUN_004fe984();
		//     unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//     FUN_004e761c(*unaff_x19);
		//     if (*(int *)(*unaff_x19 + 0x20) == 0) {
		// LAB_004e735c:
		//       if (*(int *)(unaff_x20 + 0x20) == 0) {
		// LAB_004e7400:
		//         *(undefined4 *)((long)unaff_x19 + 0x4c) = 0xffffffff;
		//       }
		//       return false;
		//     }
		//     in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//     do {
		//       if (in_w8 < 0x103) {
		//         FUN_004e6334();
		//         in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		//         if ((unaff_w21 == 0) && (in_w8 < 0x103)) goto LAB_004e735c;
		//         if (in_w8 == 0) {
		//           *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//           if (unaff_w21 == 4) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             uVar4 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar4 = 3;
		//             }
		//             if ((uVar4 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar4 | 2) == 2) goto LAB_004e735c;
		//             if (uVar4 != 1) goto LAB_004e73f0;
		//           }
		//           else if (*(int *)((long)unaff_x19 + 0x170c) != 0) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             if (*(int *)(*unaff_x19 + 0x20) == 0) goto LAB_004e735c;
		//           }
		//           if (unaff_w21 != 5) {
		//             if (unaff_w21 == 1) {
		//               FUN_004fe8bc();
		//             }
		//             else {
		//               FUN_004fe698();
		//               if (unaff_w21 == 3) {
		//                 *(undefined2 *)(unaff_x19[0xf] + (ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) * 2)
		//                      = 0;
		//                 memset((void *)unaff_x19[0xf],0,(ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) << 1);
		//                 if (*(int *)((long)unaff_x19 + 0xb4) == 0) {
		//                   *(undefined4 *)((long)unaff_x19 + 0xac) = 0;
		//                   unaff_x19[0x13] = 0;
		//                   *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//                 }
		//               }
		//             }
		//           }
		//           FUN_004e761c();
		//           if (*(int *)(unaff_x20 + 0x20) != 0) {
		// LAB_004e73f0:
		//             if (unaff_w21 != 4) {
		//               return false;
		//             }
		//             if (0 < (int)unaff_x19[6]) {
		//               uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)uVar5;
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 8);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x18);
		//                 lVar6 = unaff_x19[5];
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)uVar5;
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 8);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 lVar8 = unaff_x19[2];
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x18);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)(uVar7 >> 8);
		//                 lVar6 = unaff_x19[5];
		//                 lVar8 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar6 + 1;
		//               *(char *)(lVar8 + lVar6) = (char)uVar7;
		//               FUN_004e761c();
		//               if (0 < (int)unaff_x19[6]) {
		//                 *(int *)(unaff_x19 + 6) = -(int)unaff_x19[6];
		//               }
		//               return unaff_x19[5] == 0;
		//             }
		//             return true;
		//           }
		//           goto LAB_004e7400;
		//         }
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//         if (2 < in_w8) goto LAB_004e7048;
		//         in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//       }
		//       else {
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//         in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//           pcVar9 = (char *)(unaff_x19[0xc] + in_x9);
		//           cVar2 = pcVar9[-1];
		//           if (((cVar2 == *pcVar9) && (cVar2 == pcVar9[1])) &&
		//              (in_x11 = pcVar9 + 2, cVar2 == *in_x11)) {
		//             in_x10 = pcVar9 + 0x102;
		//             pcVar3 = (char *)(unaff_x19[0xc] + in_x9 + 10);
		//             goto LAB_004e7090;
		//           }
		//         }
		//       }
		// LAB_004e71e0:
		//       bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar4 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar4 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar4) = bVar1;
		//       *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//       in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// LAB_004e7090:
		//   pcVar9 = pcVar3;
		//   if (cVar2 != pcVar9[-7]) goto code_r0x004e7104;
		//   if (cVar2 != pcVar9[-6]) {
		//     pcVar9 = in_x11 + 2;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-5]) {
		//     pcVar9 = in_x11 + 3;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-4]) {
		//     pcVar9 = in_x11 + 4;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-3]) {
		//     pcVar9 = in_x11 + 5;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-2]) {
		//     pcVar9 = in_x11 + 6;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-1]) {
		//     pcVar9 = in_x11 + 7;
		//     goto LAB_004e7138;
		//   }
		//   if ((in_x10 <= pcVar9) || (in_x11 = in_x11 + 8, pcVar3 = pcVar9 + 8, cVar2 != *pcVar9))
		//   goto LAB_004e7138;
		//   goto LAB_004e7090;
		// }
	}

	// RVA: 0x4E710C
	public string[] get_Scopes() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$get_Scopes @ 0x4E710C
		// // public string[] get_Scopes() { }
		//
		// bool FUN_004e710c(void)
		//
		// {
		//   byte bVar1;
		//   char cVar2;
		//   char *pcVar3;
		//   uint in_w8;
		//   uint uVar4;
		//   undefined8 uVar5;
		//   ulong in_x9;
		//   long lVar6;
		//   char *in_x10;
		//   ulong uVar7;
		//   long lVar8;
		//   char *in_x11;
		//   char *pcVar9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e710c:
		//   pcVar9 = in_x11 + 2;
		// LAB_004e7138:
		//   uVar4 = unaff_w22 - ((int)in_x10 - (int)pcVar9);
		//   if (uVar4 <= in_w8) {
		//     in_w8 = uVar4;
		//   }
		//   *(uint *)(unaff_x19 + 0x14) = in_w8;
		//   if (in_w8 < 3) goto LAB_004e71e0;
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24;
		//   uVar4 = *(uint *)((long)unaff_x19 + 0x170c);
		//   bVar1 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar4 + 1;
		//   uVar7 = (ulong)bVar1 | 0x100;
		//   bVar1 = *unaff_x25;
		//   *(char *)(unaff_x19[0x2e0] + (ulong)uVar4) = (char)(in_w8 + 0xfd);
		//   *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) =
		//        *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) + 1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1) goto LAB_004e700c;
		//   do {
		//     FUN_004fe984();
		//     unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//     FUN_004e761c(*unaff_x19);
		//     if (*(int *)(*unaff_x19 + 0x20) == 0) {
		// LAB_004e735c:
		//       if (*(int *)(unaff_x20 + 0x20) == 0) {
		// LAB_004e7400:
		//         *(undefined4 *)((long)unaff_x19 + 0x4c) = 0xffffffff;
		//       }
		//       return false;
		//     }
		//     in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//     do {
		//       if (in_w8 < 0x103) {
		//         FUN_004e6334();
		//         in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		//         if ((unaff_w21 == 0) && (in_w8 < 0x103)) goto LAB_004e735c;
		//         if (in_w8 == 0) {
		//           *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//           if (unaff_w21 == 4) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             uVar4 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar4 = 3;
		//             }
		//             if ((uVar4 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar4 | 2) == 2) goto LAB_004e735c;
		//             if (uVar4 != 1) goto LAB_004e73f0;
		//           }
		//           else if (*(int *)((long)unaff_x19 + 0x170c) != 0) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             if (*(int *)(*unaff_x19 + 0x20) == 0) goto LAB_004e735c;
		//           }
		//           if (unaff_w21 != 5) {
		//             if (unaff_w21 == 1) {
		//               FUN_004fe8bc();
		//             }
		//             else {
		//               FUN_004fe698();
		//               if (unaff_w21 == 3) {
		//                 *(undefined2 *)(unaff_x19[0xf] + (ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) * 2)
		//                      = 0;
		//                 memset((void *)unaff_x19[0xf],0,(ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) << 1);
		//                 if (*(int *)((long)unaff_x19 + 0xb4) == 0) {
		//                   *(undefined4 *)((long)unaff_x19 + 0xac) = 0;
		//                   unaff_x19[0x13] = 0;
		//                   *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//                 }
		//               }
		//             }
		//           }
		//           FUN_004e761c();
		//           if (*(int *)(unaff_x20 + 0x20) != 0) {
		// LAB_004e73f0:
		//             if (unaff_w21 != 4) {
		//               return false;
		//             }
		//             if (0 < (int)unaff_x19[6]) {
		//               uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)uVar5;
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 8);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x18);
		//                 lVar6 = unaff_x19[5];
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)uVar5;
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 8);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 lVar8 = unaff_x19[2];
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x18);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)(uVar7 >> 8);
		//                 lVar6 = unaff_x19[5];
		//                 lVar8 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar6 + 1;
		//               *(char *)(lVar8 + lVar6) = (char)uVar7;
		//               FUN_004e761c();
		//               if (0 < (int)unaff_x19[6]) {
		//                 *(int *)(unaff_x19 + 6) = -(int)unaff_x19[6];
		//               }
		//               return unaff_x19[5] == 0;
		//             }
		//             return true;
		//           }
		//           goto LAB_004e7400;
		//         }
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//         if (2 < in_w8) goto LAB_004e7048;
		//         in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//       }
		//       else {
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//         in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//           pcVar9 = (char *)(unaff_x19[0xc] + in_x9);
		//           cVar2 = pcVar9[-1];
		//           if (((cVar2 == *pcVar9) && (cVar2 == pcVar9[1])) &&
		//              (in_x11 = pcVar9 + 2, cVar2 == *in_x11)) {
		//             in_x10 = pcVar9 + 0x102;
		//             pcVar3 = (char *)(unaff_x19[0xc] + in_x9 + 10);
		//             goto LAB_004e7090;
		//           }
		//         }
		//       }
		// LAB_004e71e0:
		//       bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar4 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar4 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar4) = bVar1;
		//       *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//       in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// LAB_004e7090:
		//   pcVar9 = pcVar3;
		//   if (cVar2 != pcVar9[-7]) {
		//     pcVar9 = in_x11 + 1;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-6]) goto code_r0x004e710c;
		//   if (cVar2 != pcVar9[-5]) {
		//     pcVar9 = in_x11 + 3;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-4]) {
		//     pcVar9 = in_x11 + 4;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-3]) {
		//     pcVar9 = in_x11 + 5;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-2]) {
		//     pcVar9 = in_x11 + 6;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-1]) {
		//     pcVar9 = in_x11 + 7;
		//     goto LAB_004e7138;
		//   }
		//   if ((in_x10 <= pcVar9) || (in_x11 = in_x11 + 8, pcVar3 = pcVar9 + 8, cVar2 != *pcVar9))
		//   goto LAB_004e7138;
		//   goto LAB_004e7090;
		// }
	}

	// RVA: 0x6DD394
	public static bool op_Equality(PlayGamesClientConfiguration c1, PlayGamesClientConfiguration c2) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$op_Equality @ 0x6DD394
		// // public static bool op_Equality(PlayGamesClientConfiguration c1, PlayGamesClientConfiguration c2) { }
		//
		// void FUN_006dd394(void)
		//
		// {
		//   long unaff_x19;
		//   long unaff_x20;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_01426138);
		//   *(undefined1 *)(unaff_x20 + 0xaa2) = 1;
		//   if (*(long *)(unaff_x19 + 0x3c8) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00e3e1ec(*(long *)(unaff_x19 + 0x3c8),*(undefined8 *)PTR_DAT_01456e60);
		//   return;
		// }
	}

	// RVA: 0x6DD4BC
	public static bool op_Inequality(PlayGamesClientConfiguration c1, PlayGamesClientConfiguration c2) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$op_Inequality @ 0x6DD4BC
		// // public static bool op_Inequality(PlayGamesClientConfiguration c1, PlayGamesClientConfiguration c2) { }
		//
		// void FUN_006dd4bc(void)
		//
		// {
		//   long unaff_x19;
		//
		//   if (*(long *)(unaff_x19 + 0x3c8) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00e3c504(*(long *)(unaff_x19 + 0x3c8),*(undefined8 *)PTR_DAT_014488e0);
		//   return;
		// }
	}

	// RVA: 0x4E7114
	public InvitationReceivedDelegate get_InvitationDelegate() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$get_InvitationDelegate @ 0x4E7114
		// // public InvitationReceivedDelegate get_InvitationDelegate() { }
		//
		// bool FUN_004e7114(void)
		//
		// {
		//   byte bVar1;
		//   char cVar2;
		//   char *pcVar3;
		//   uint in_w8;
		//   uint uVar4;
		//   undefined8 uVar5;
		//   ulong in_x9;
		//   long lVar6;
		//   char *in_x10;
		//   ulong uVar7;
		//   long lVar8;
		//   char *in_x11;
		//   char *pcVar9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e7114:
		//   pcVar9 = in_x11 + 3;
		// LAB_004e7138:
		//   uVar4 = unaff_w22 - ((int)in_x10 - (int)pcVar9);
		//   if (uVar4 <= in_w8) {
		//     in_w8 = uVar4;
		//   }
		//   *(uint *)(unaff_x19 + 0x14) = in_w8;
		//   if (in_w8 < 3) goto LAB_004e71e0;
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24;
		//   uVar4 = *(uint *)((long)unaff_x19 + 0x170c);
		//   bVar1 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar4 + 1;
		//   uVar7 = (ulong)bVar1 | 0x100;
		//   bVar1 = *unaff_x25;
		//   *(char *)(unaff_x19[0x2e0] + (ulong)uVar4) = (char)(in_w8 + 0xfd);
		//   *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) =
		//        *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) + 1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1) goto LAB_004e700c;
		//   do {
		//     FUN_004fe984();
		//     unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//     FUN_004e761c(*unaff_x19);
		//     if (*(int *)(*unaff_x19 + 0x20) == 0) {
		// LAB_004e735c:
		//       if (*(int *)(unaff_x20 + 0x20) == 0) {
		// LAB_004e7400:
		//         *(undefined4 *)((long)unaff_x19 + 0x4c) = 0xffffffff;
		//       }
		//       return false;
		//     }
		//     in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//     do {
		//       if (in_w8 < 0x103) {
		//         FUN_004e6334();
		//         in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		//         if ((unaff_w21 == 0) && (in_w8 < 0x103)) goto LAB_004e735c;
		//         if (in_w8 == 0) {
		//           *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//           if (unaff_w21 == 4) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             uVar4 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar4 = 3;
		//             }
		//             if ((uVar4 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar4 | 2) == 2) goto LAB_004e735c;
		//             if (uVar4 != 1) goto LAB_004e73f0;
		//           }
		//           else if (*(int *)((long)unaff_x19 + 0x170c) != 0) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             if (*(int *)(*unaff_x19 + 0x20) == 0) goto LAB_004e735c;
		//           }
		//           if (unaff_w21 != 5) {
		//             if (unaff_w21 == 1) {
		//               FUN_004fe8bc();
		//             }
		//             else {
		//               FUN_004fe698();
		//               if (unaff_w21 == 3) {
		//                 *(undefined2 *)(unaff_x19[0xf] + (ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) * 2)
		//                      = 0;
		//                 memset((void *)unaff_x19[0xf],0,(ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) << 1);
		//                 if (*(int *)((long)unaff_x19 + 0xb4) == 0) {
		//                   *(undefined4 *)((long)unaff_x19 + 0xac) = 0;
		//                   unaff_x19[0x13] = 0;
		//                   *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//                 }
		//               }
		//             }
		//           }
		//           FUN_004e761c();
		//           if (*(int *)(unaff_x20 + 0x20) != 0) {
		// LAB_004e73f0:
		//             if (unaff_w21 != 4) {
		//               return false;
		//             }
		//             if (0 < (int)unaff_x19[6]) {
		//               uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)uVar5;
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 8);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x18);
		//                 lVar6 = unaff_x19[5];
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)uVar5;
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 8);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 lVar8 = unaff_x19[2];
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x18);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)(uVar7 >> 8);
		//                 lVar6 = unaff_x19[5];
		//                 lVar8 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar6 + 1;
		//               *(char *)(lVar8 + lVar6) = (char)uVar7;
		//               FUN_004e761c();
		//               if (0 < (int)unaff_x19[6]) {
		//                 *(int *)(unaff_x19 + 6) = -(int)unaff_x19[6];
		//               }
		//               return unaff_x19[5] == 0;
		//             }
		//             return true;
		//           }
		//           goto LAB_004e7400;
		//         }
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//         if (2 < in_w8) goto LAB_004e7048;
		//         in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//       }
		//       else {
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//         in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//           pcVar9 = (char *)(unaff_x19[0xc] + in_x9);
		//           cVar2 = pcVar9[-1];
		//           if (((cVar2 == *pcVar9) && (cVar2 == pcVar9[1])) &&
		//              (in_x11 = pcVar9 + 2, cVar2 == *in_x11)) {
		//             in_x10 = pcVar9 + 0x102;
		//             pcVar3 = (char *)(unaff_x19[0xc] + in_x9 + 10);
		//             goto LAB_004e7090;
		//           }
		//         }
		//       }
		// LAB_004e71e0:
		//       bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar4 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar4 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar4) = bVar1;
		//       *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//       in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// LAB_004e7090:
		//   pcVar9 = pcVar3;
		//   if (cVar2 != pcVar9[-7]) {
		//     pcVar9 = in_x11 + 1;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-6]) {
		//     pcVar9 = in_x11 + 2;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-5]) goto code_r0x004e7114;
		//   if (cVar2 != pcVar9[-4]) {
		//     pcVar9 = in_x11 + 4;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-3]) {
		//     pcVar9 = in_x11 + 5;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-2]) {
		//     pcVar9 = in_x11 + 6;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-1]) {
		//     pcVar9 = in_x11 + 7;
		//     goto LAB_004e7138;
		//   }
		//   if ((in_x10 <= pcVar9) || (in_x11 = in_x11 + 8, pcVar3 = pcVar9 + 8, cVar2 != *pcVar9))
		//   goto LAB_004e7138;
		//   goto LAB_004e7090;
		// }
	}

	// RVA: 0x4E711C
	public MatchDelegate get_MatchDelegate() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$get_MatchDelegate @ 0x4E711C
		// // public MatchDelegate get_MatchDelegate() { }
		//
		// bool FUN_004e711c(void)
		//
		// {
		//   byte bVar1;
		//   char cVar2;
		//   char *pcVar3;
		//   uint in_w8;
		//   uint uVar4;
		//   undefined8 uVar5;
		//   ulong in_x9;
		//   long lVar6;
		//   char *in_x10;
		//   ulong uVar7;
		//   long lVar8;
		//   char *in_x11;
		//   char *pcVar9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e711c:
		//   pcVar9 = in_x11 + 4;
		// LAB_004e7138:
		//   uVar4 = unaff_w22 - ((int)in_x10 - (int)pcVar9);
		//   if (uVar4 <= in_w8) {
		//     in_w8 = uVar4;
		//   }
		//   *(uint *)(unaff_x19 + 0x14) = in_w8;
		//   if (in_w8 < 3) goto LAB_004e71e0;
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24;
		//   uVar4 = *(uint *)((long)unaff_x19 + 0x170c);
		//   bVar1 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar4 + 1;
		//   uVar7 = (ulong)bVar1 | 0x100;
		//   bVar1 = *unaff_x25;
		//   *(char *)(unaff_x19[0x2e0] + (ulong)uVar4) = (char)(in_w8 + 0xfd);
		//   *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) =
		//        *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) + 1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1) goto LAB_004e700c;
		//   do {
		//     FUN_004fe984();
		//     unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//     FUN_004e761c(*unaff_x19);
		//     if (*(int *)(*unaff_x19 + 0x20) == 0) {
		// LAB_004e735c:
		//       if (*(int *)(unaff_x20 + 0x20) == 0) {
		// LAB_004e7400:
		//         *(undefined4 *)((long)unaff_x19 + 0x4c) = 0xffffffff;
		//       }
		//       return false;
		//     }
		//     in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//     do {
		//       if (in_w8 < 0x103) {
		//         FUN_004e6334();
		//         in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		//         if ((unaff_w21 == 0) && (in_w8 < 0x103)) goto LAB_004e735c;
		//         if (in_w8 == 0) {
		//           *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//           if (unaff_w21 == 4) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             uVar4 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar4 = 3;
		//             }
		//             if ((uVar4 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar4 | 2) == 2) goto LAB_004e735c;
		//             if (uVar4 != 1) goto LAB_004e73f0;
		//           }
		//           else if (*(int *)((long)unaff_x19 + 0x170c) != 0) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             if (*(int *)(*unaff_x19 + 0x20) == 0) goto LAB_004e735c;
		//           }
		//           if (unaff_w21 != 5) {
		//             if (unaff_w21 == 1) {
		//               FUN_004fe8bc();
		//             }
		//             else {
		//               FUN_004fe698();
		//               if (unaff_w21 == 3) {
		//                 *(undefined2 *)(unaff_x19[0xf] + (ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) * 2)
		//                      = 0;
		//                 memset((void *)unaff_x19[0xf],0,(ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) << 1);
		//                 if (*(int *)((long)unaff_x19 + 0xb4) == 0) {
		//                   *(undefined4 *)((long)unaff_x19 + 0xac) = 0;
		//                   unaff_x19[0x13] = 0;
		//                   *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//                 }
		//               }
		//             }
		//           }
		//           FUN_004e761c();
		//           if (*(int *)(unaff_x20 + 0x20) != 0) {
		// LAB_004e73f0:
		//             if (unaff_w21 != 4) {
		//               return false;
		//             }
		//             if (0 < (int)unaff_x19[6]) {
		//               uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)uVar5;
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 8);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x18);
		//                 lVar6 = unaff_x19[5];
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)uVar5;
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 8);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 lVar8 = unaff_x19[2];
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x18);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)(uVar7 >> 8);
		//                 lVar6 = unaff_x19[5];
		//                 lVar8 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar6 + 1;
		//               *(char *)(lVar8 + lVar6) = (char)uVar7;
		//               FUN_004e761c();
		//               if (0 < (int)unaff_x19[6]) {
		//                 *(int *)(unaff_x19 + 6) = -(int)unaff_x19[6];
		//               }
		//               return unaff_x19[5] == 0;
		//             }
		//             return true;
		//           }
		//           goto LAB_004e7400;
		//         }
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//         if (2 < in_w8) goto LAB_004e7048;
		//         in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//       }
		//       else {
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//         in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//           pcVar9 = (char *)(unaff_x19[0xc] + in_x9);
		//           cVar2 = pcVar9[-1];
		//           if (((cVar2 == *pcVar9) && (cVar2 == pcVar9[1])) &&
		//              (in_x11 = pcVar9 + 2, cVar2 == *in_x11)) {
		//             in_x10 = pcVar9 + 0x102;
		//             pcVar3 = (char *)(unaff_x19[0xc] + in_x9 + 10);
		//             goto LAB_004e7090;
		//           }
		//         }
		//       }
		// LAB_004e71e0:
		//       bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar4 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar4 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar4) = bVar1;
		//       *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//       in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// LAB_004e7090:
		//   pcVar9 = pcVar3;
		//   if (cVar2 != pcVar9[-7]) {
		//     pcVar9 = in_x11 + 1;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-6]) {
		//     pcVar9 = in_x11 + 2;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-5]) {
		//     pcVar9 = in_x11 + 3;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-4]) goto code_r0x004e711c;
		//   if (cVar2 != pcVar9[-3]) {
		//     pcVar9 = in_x11 + 5;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-2]) {
		//     pcVar9 = in_x11 + 6;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-1]) {
		//     pcVar9 = in_x11 + 7;
		//     goto LAB_004e7138;
		//   }
		//   if ((in_x10 <= pcVar9) || (in_x11 = in_x11 + 8, pcVar3 = pcVar9 + 8, cVar2 != *pcVar9))
		//   goto LAB_004e7138;
		//   goto LAB_004e7090;
		// }
	}

	// RVA: 0x4E7124
	public override int GetHashCode() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$GetHashCode @ 0x4E7124
		// // public override int GetHashCode() { }
		//
		// bool FUN_004e7124(void)
		//
		// {
		//   byte bVar1;
		//   char cVar2;
		//   char *pcVar3;
		//   uint in_w8;
		//   uint uVar4;
		//   undefined8 uVar5;
		//   ulong in_x9;
		//   long lVar6;
		//   char *in_x10;
		//   ulong uVar7;
		//   long lVar8;
		//   char *in_x11;
		//   char *pcVar9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e7124:
		//   pcVar9 = in_x11 + 5;
		// LAB_004e7138:
		//   uVar4 = unaff_w22 - ((int)in_x10 - (int)pcVar9);
		//   if (uVar4 <= in_w8) {
		//     in_w8 = uVar4;
		//   }
		//   *(uint *)(unaff_x19 + 0x14) = in_w8;
		//   if (in_w8 < 3) goto LAB_004e71e0;
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24;
		//   uVar4 = *(uint *)((long)unaff_x19 + 0x170c);
		//   bVar1 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar4 + 1;
		//   uVar7 = (ulong)bVar1 | 0x100;
		//   bVar1 = *unaff_x25;
		//   *(char *)(unaff_x19[0x2e0] + (ulong)uVar4) = (char)(in_w8 + 0xfd);
		//   *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) =
		//        *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) + 1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1) goto LAB_004e700c;
		//   do {
		//     FUN_004fe984();
		//     unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//     FUN_004e761c(*unaff_x19);
		//     if (*(int *)(*unaff_x19 + 0x20) == 0) {
		// LAB_004e735c:
		//       if (*(int *)(unaff_x20 + 0x20) == 0) {
		// LAB_004e7400:
		//         *(undefined4 *)((long)unaff_x19 + 0x4c) = 0xffffffff;
		//       }
		//       return false;
		//     }
		//     in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//     do {
		//       if (in_w8 < 0x103) {
		//         FUN_004e6334();
		//         in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		//         if ((unaff_w21 == 0) && (in_w8 < 0x103)) goto LAB_004e735c;
		//         if (in_w8 == 0) {
		//           *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//           if (unaff_w21 == 4) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             uVar4 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar4 = 3;
		//             }
		//             if ((uVar4 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar4 | 2) == 2) goto LAB_004e735c;
		//             if (uVar4 != 1) goto LAB_004e73f0;
		//           }
		//           else if (*(int *)((long)unaff_x19 + 0x170c) != 0) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             if (*(int *)(*unaff_x19 + 0x20) == 0) goto LAB_004e735c;
		//           }
		//           if (unaff_w21 != 5) {
		//             if (unaff_w21 == 1) {
		//               FUN_004fe8bc();
		//             }
		//             else {
		//               FUN_004fe698();
		//               if (unaff_w21 == 3) {
		//                 *(undefined2 *)(unaff_x19[0xf] + (ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) * 2)
		//                      = 0;
		//                 memset((void *)unaff_x19[0xf],0,(ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) << 1);
		//                 if (*(int *)((long)unaff_x19 + 0xb4) == 0) {
		//                   *(undefined4 *)((long)unaff_x19 + 0xac) = 0;
		//                   unaff_x19[0x13] = 0;
		//                   *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//                 }
		//               }
		//             }
		//           }
		//           FUN_004e761c();
		//           if (*(int *)(unaff_x20 + 0x20) != 0) {
		// LAB_004e73f0:
		//             if (unaff_w21 != 4) {
		//               return false;
		//             }
		//             if (0 < (int)unaff_x19[6]) {
		//               uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)uVar5;
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 8);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x18);
		//                 lVar6 = unaff_x19[5];
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)uVar5;
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 8);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 lVar8 = unaff_x19[2];
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x18);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)(uVar7 >> 8);
		//                 lVar6 = unaff_x19[5];
		//                 lVar8 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar6 + 1;
		//               *(char *)(lVar8 + lVar6) = (char)uVar7;
		//               FUN_004e761c();
		//               if (0 < (int)unaff_x19[6]) {
		//                 *(int *)(unaff_x19 + 6) = -(int)unaff_x19[6];
		//               }
		//               return unaff_x19[5] == 0;
		//             }
		//             return true;
		//           }
		//           goto LAB_004e7400;
		//         }
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//         if (2 < in_w8) goto LAB_004e7048;
		//         in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//       }
		//       else {
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//         in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//           pcVar9 = (char *)(unaff_x19[0xc] + in_x9);
		//           cVar2 = pcVar9[-1];
		//           if (((cVar2 == *pcVar9) && (cVar2 == pcVar9[1])) &&
		//              (in_x11 = pcVar9 + 2, cVar2 == *in_x11)) {
		//             in_x10 = pcVar9 + 0x102;
		//             pcVar3 = (char *)(unaff_x19[0xc] + in_x9 + 10);
		//             goto LAB_004e7090;
		//           }
		//         }
		//       }
		// LAB_004e71e0:
		//       bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar4 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar4 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar4) = bVar1;
		//       *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//       in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// LAB_004e7090:
		//   pcVar9 = pcVar3;
		//   if (cVar2 != pcVar9[-7]) {
		//     pcVar9 = in_x11 + 1;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-6]) {
		//     pcVar9 = in_x11 + 2;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-5]) {
		//     pcVar9 = in_x11 + 3;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-4]) {
		//     pcVar9 = in_x11 + 4;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-3]) goto code_r0x004e7124;
		//   if (cVar2 != pcVar9[-2]) {
		//     pcVar9 = in_x11 + 6;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-1]) {
		//     pcVar9 = in_x11 + 7;
		//     goto LAB_004e7138;
		//   }
		//   if ((in_x10 <= pcVar9) || (in_x11 = in_x11 + 8, pcVar3 = pcVar9 + 8, cVar2 != *pcVar9))
		//   goto LAB_004e7138;
		//   goto LAB_004e7090;
		// }
	}

	// RVA: 0x4E712C
	public override bool Equals(object obj) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$Equals @ 0x4E712C
		// // public override bool Equals(object obj) { }
		//
		// bool FUN_004e712c(void)
		//
		// {
		//   byte bVar1;
		//   char cVar2;
		//   char *pcVar3;
		//   uint in_w8;
		//   uint uVar4;
		//   undefined8 uVar5;
		//   ulong in_x9;
		//   long lVar6;
		//   char *in_x10;
		//   ulong uVar7;
		//   long lVar8;
		//   char *in_x11;
		//   char *pcVar9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e712c:
		//   pcVar9 = in_x11 + 6;
		// LAB_004e7138:
		//   uVar4 = unaff_w22 - ((int)in_x10 - (int)pcVar9);
		//   if (uVar4 <= in_w8) {
		//     in_w8 = uVar4;
		//   }
		//   *(uint *)(unaff_x19 + 0x14) = in_w8;
		//   if (in_w8 < 3) goto LAB_004e71e0;
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24;
		//   uVar4 = *(uint *)((long)unaff_x19 + 0x170c);
		//   bVar1 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar4 + 1;
		//   uVar7 = (ulong)bVar1 | 0x100;
		//   bVar1 = *unaff_x25;
		//   *(char *)(unaff_x19[0x2e0] + (ulong)uVar4) = (char)(in_w8 + 0xfd);
		//   *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) =
		//        *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) + 1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0x9c8) + 1;
		//   in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1) goto LAB_004e700c;
		//   do {
		//     FUN_004fe984();
		//     unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//     FUN_004e761c(*unaff_x19);
		//     if (*(int *)(*unaff_x19 + 0x20) == 0) {
		// LAB_004e735c:
		//       if (*(int *)(unaff_x20 + 0x20) == 0) {
		// LAB_004e7400:
		//         *(undefined4 *)((long)unaff_x19 + 0x4c) = 0xffffffff;
		//       }
		//       return false;
		//     }
		//     in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//     do {
		//       if (in_w8 < 0x103) {
		//         FUN_004e6334();
		//         in_w8 = *(uint *)((long)unaff_x19 + 0xb4);
		//         if ((unaff_w21 == 0) && (in_w8 < 0x103)) goto LAB_004e735c;
		//         if (in_w8 == 0) {
		//           *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//           if (unaff_w21 == 4) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             uVar4 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar4 = 3;
		//             }
		//             if ((uVar4 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar4 | 2) == 2) goto LAB_004e735c;
		//             if (uVar4 != 1) goto LAB_004e73f0;
		//           }
		//           else if (*(int *)((long)unaff_x19 + 0x170c) != 0) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             if (*(int *)(*unaff_x19 + 0x20) == 0) goto LAB_004e735c;
		//           }
		//           if (unaff_w21 != 5) {
		//             if (unaff_w21 == 1) {
		//               FUN_004fe8bc();
		//             }
		//             else {
		//               FUN_004fe698();
		//               if (unaff_w21 == 3) {
		//                 *(undefined2 *)(unaff_x19[0xf] + (ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) * 2)
		//                      = 0;
		//                 memset((void *)unaff_x19[0xf],0,(ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) << 1);
		//                 if (*(int *)((long)unaff_x19 + 0xb4) == 0) {
		//                   *(undefined4 *)((long)unaff_x19 + 0xac) = 0;
		//                   unaff_x19[0x13] = 0;
		//                   *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//                 }
		//               }
		//             }
		//           }
		//           FUN_004e761c();
		//           if (*(int *)(unaff_x20 + 0x20) != 0) {
		// LAB_004e73f0:
		//             if (unaff_w21 != 4) {
		//               return false;
		//             }
		//             if (0 < (int)unaff_x19[6]) {
		//               uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)uVar5;
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 8);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x18);
		//                 lVar6 = unaff_x19[5];
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)uVar5;
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 8);
		//                 uVar5 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 lVar6 = unaff_x19[5];
		//                 lVar8 = unaff_x19[2];
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x18);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)((ulong)uVar5 >> 0x10);
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar6 = unaff_x19[5];
		//                 unaff_x19[5] = lVar6 + 1;
		//                 *(char *)(unaff_x19[2] + lVar6) = (char)(uVar7 >> 8);
		//                 lVar6 = unaff_x19[5];
		//                 lVar8 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar6 + 1;
		//               *(char *)(lVar8 + lVar6) = (char)uVar7;
		//               FUN_004e761c();
		//               if (0 < (int)unaff_x19[6]) {
		//                 *(int *)(unaff_x19 + 6) = -(int)unaff_x19[6];
		//               }
		//               return unaff_x19[5] == 0;
		//             }
		//             return true;
		//           }
		//           goto LAB_004e7400;
		//         }
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//         if (2 < in_w8) goto LAB_004e7048;
		//         in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//       }
		//       else {
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//         in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//           pcVar9 = (char *)(unaff_x19[0xc] + in_x9);
		//           cVar2 = pcVar9[-1];
		//           if (((cVar2 == *pcVar9) && (cVar2 == pcVar9[1])) &&
		//              (in_x11 = pcVar9 + 2, cVar2 == *in_x11)) {
		//             in_x10 = pcVar9 + 0x102;
		//             pcVar3 = (char *)(unaff_x19[0xc] + in_x9 + 10);
		//             goto LAB_004e7090;
		//           }
		//         }
		//       }
		// LAB_004e71e0:
		//       bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar4 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar4 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar4) = bVar1;
		//       *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//       in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// LAB_004e7090:
		//   pcVar9 = pcVar3;
		//   if (cVar2 != pcVar9[-7]) {
		//     pcVar9 = in_x11 + 1;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-6]) {
		//     pcVar9 = in_x11 + 2;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-5]) {
		//     pcVar9 = in_x11 + 3;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-4]) {
		//     pcVar9 = in_x11 + 4;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-3]) {
		//     pcVar9 = in_x11 + 5;
		//     goto LAB_004e7138;
		//   }
		//   if (cVar2 != pcVar9[-2]) goto code_r0x004e712c;
		//   if (cVar2 != pcVar9[-1]) {
		//     pcVar9 = in_x11 + 7;
		//     goto LAB_004e7138;
		//   }
		//   if ((in_x10 <= pcVar9) || (in_x11 = in_x11 + 8, pcVar3 = pcVar9 + 8, cVar2 != *pcVar9))
		//   goto LAB_004e7138;
		//   goto LAB_004e7090;
		// }
	}

	// RVA: 0x6DD820
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration$$.cctor @ 0x6DD820
		// // private static void .cctor() { }
		//
		// void FUN_006dd820(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined8 *puVar1;
		//   ulong in_x9;
		//   ulong uVar2;
		//   uint *puVar3;
		//
		//   uVar2 = 0;
		//   puVar3 = (uint *)(*(long *)(param_1 + 0xb0) + 8);
		//   do {
		//     if (*(long *)(puVar3 + -2) == param_3) {
		//       puVar1 = (undefined8 *)(param_1 + (ulong)*puVar3 * 0x10 + 0x128);
		//       goto LAB_006dd9a0;
		//     }
		//     uVar2 = uVar2 + 1;
		//     puVar3 = puVar3 + 4;
		//   } while (uVar2 < in_x9);
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_006dd9a0:
		//   (*(code *)*puVar1)();
		//   FUN_006dd66c();
		//   return;
		// }
	}
}
}
