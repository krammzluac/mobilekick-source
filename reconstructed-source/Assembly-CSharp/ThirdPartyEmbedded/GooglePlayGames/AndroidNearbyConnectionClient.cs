// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4041 | Namespace: GooglePlayGames.Android | Type: AndroidNearbyConnectionClient
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.Android
{
public class AndroidNearbyConnectionClient : INearbyConnectionClient
{
	// Fields
	private AndroidJavaObject mClient; // 0x10
	private static readonly long NearbyClientId; // 0x0
	private static readonly int ApplicationInfoFlags; // 0x8
	private static readonly string ServiceId; // 0x10
	protected IMessageListener mAdvertisingMessageListener; // 0x18

	// Methods

	// RVA: 0x7548AC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$.ctor @ 0x7548AC
		// // public void .ctor() { }
		//
		// void FUN_007548ac(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x7548ac);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x754AE4
	public int MaxUnreliableMessagePayloadLength() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$MaxUnreliableMessagePayloadLength @ 0x754AE4
		// // public int MaxUnreliableMessagePayloadLength() { }
		//
		// void FUN_00754ae4(long param_1)
		//
		// {
		//   if ((DAT_014c917c & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01433320);
		//     DAT_014c917c = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01444ad8 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01444ad8 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00a3f1bc(param_1,0);
		//   *(undefined4 *)(param_1 + 0x14) = 8;
		//   return;
		// }
	}

	// RVA: 0x754AEC
	public int MaxReliableMessagePayloadLength() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$MaxReliableMessagePayloadLength @ 0x754AEC
		// // public int MaxReliableMessagePayloadLength() { }
		//
		// void FUN_00754aec(long param_1)
		//
		// {
		//   if ((DAT_014c917c & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01433320);
		//     DAT_014c917c = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01444ad8 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01444ad8 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00a3f1bc(param_1,0);
		//   *(undefined4 *)(param_1 + 0x14) = 8;
		//   return;
		// }
	}

	// RVA: 0x754AF4
	public void SendReliable(List<string> recipientEndpointIds, byte[] payload) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$SendReliable @ 0x754AF4
		// // public void SendReliable(List<string> recipientEndpointIds, byte[] payload) { }
		//
		// void FUN_00754af4(ulong param_1,long param_2)
		//
		// {
		//   long unaff_x20;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01433320);
		//     *(undefined1 *)(unaff_x20 + 0x17c) = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01444ad8 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01444ad8 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00a3f1bc(param_2,0);
		//   *(undefined4 *)(param_2 + 0x14) = 8;
		//   return;
		// }
	}

	// RVA: 0x754F20
	public void SendUnreliable(List<string> recipientEndpointIds, byte[] payload) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$SendUnreliable @ 0x754F20
		// // public void SendUnreliable(List<string> recipientEndpointIds, byte[] payload) { }
		//
		// void FUN_00754f20(undefined8 param_1)
		//
		// {
		//   undefined4 uVar1;
		//   byte bVar2;
		//   byte bVar3;
		//   byte bVar4;
		//   byte bVar5;
		//   undefined *puVar6;
		//   uint uVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   uint uVar10;
		//   uint uVar11;
		//   long unaff_x20;
		//   int iVar12;
		//   int unaff_w22;
		//   int iVar13;
		//   undefined4 *puVar14;
		//   uint *puVar15;
		//   uint unaff_w24;
		//   long lVar16;
		//   long lVar17;
		//   int iVar18;
		//   long unaff_x25;
		//   uint *unaff_x26;
		//   long *unaff_x27;
		//   long lVar19;
		//   long lVar20;
		//   ulong in_stack_00000008;
		//   long in_stack_00000010;
		//   long in_stack_00000018;
		//
		//   while( true ) {
		//     if (*(uint *)(unaff_x20 + 0x18) <= unaff_w24 - 1) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     iVar12 = *(int *)(in_stack_00000010 + 0x60);
		//     uVar7 = *(uint *)(unaff_x20 + (long)(int)(unaff_w24 - 1) * 4 + 0x20);
		//     iVar13 = 0;
		//     if (iVar12 != 0) {
		//       iVar13 = (int)unaff_w24 / iVar12;
		//     }
		//     if (unaff_w24 == iVar13 * iVar12) {
		//       param_1 = FUN_007562c4(param_1,uVar7 >> 0x18 | uVar7 << 8);
		//       lVar9 = *unaff_x27;
		//       uVar7 = (uint)param_1;
		//       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//         param_1 = FUN_005013d0(lVar9);
		//         lVar9 = *unaff_x27;
		//       }
		//       lVar9 = **(long **)(lVar9 + 0xb8);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = 0;
		//       if (*(int *)(in_stack_00000010 + 0x60) != 0) {
		//         uVar11 = (int)unaff_w24 / *(int *)(in_stack_00000010 + 0x60);
		//       }
		//       if (*(uint *)(lVar9 + 0x18) <= uVar11) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar7 = *(uint *)(lVar9 + (long)(int)uVar11 * 4 + 0x20) ^ uVar7;
		//       unaff_x20 = in_stack_00000018;
		//     }
		//     else if ((6 < iVar12) && (unaff_w24 - iVar13 * iVar12 == 4)) {
		//       param_1 = FUN_007562c4(param_1,uVar7);
		//       uVar7 = (uint)param_1;
		//     }
		//     uVar11 = unaff_w24 - *(int *)(in_stack_00000010 + 0x60);
		//     uVar10 = (uint)*(undefined8 *)(unaff_x20 + 0x18);
		//     if (uVar10 <= uVar11) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if (uVar10 <= unaff_w24) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     *unaff_x26 = *(uint *)(unaff_x20 + (long)(int)uVar11 * 4 + 0x20) ^ uVar7;
		//     unaff_x25 = unaff_x25 + -1;
		//     unaff_w24 = unaff_w24 + 1;
		//     if (unaff_x25 == 0) break;
		//     unaff_x26 = unaff_x26 + 1;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   if ((in_stack_00000008 & 1) == 0) {
		//     iVar12 = 0;
		//     iVar13 = unaff_w22 + -4;
		//     lVar9 = unaff_x20;
		//     do {
		//       lVar16 = 0;
		//       iVar18 = 0;
		//       lVar17 = unaff_x20 + 0x20 + (long)iVar12 * 4;
		//       do {
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = (uint)*(undefined8 *)(lVar9 + 0x18);
		//         if (uVar7 <= (uint)(iVar12 + iVar18)) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar1 = *(undefined4 *)(lVar17 + lVar16);
		//         uVar11 = iVar13 + iVar18;
		//         if (uVar7 <= uVar11) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         puVar14 = (undefined4 *)(lVar9 + (long)(int)uVar11 * 4 + 0x20);
		//         if (uVar7 <= (uint)(iVar12 + iVar18)) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         *(undefined4 *)(lVar17 + lVar16) = *puVar14;
		//         if (*(uint *)(in_stack_00000018 + 0x18) <= uVar11) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         lVar16 = lVar16 + 4;
		//         iVar18 = iVar18 + 1;
		//         *puVar14 = uVar1;
		//         puVar6 = PTR_DAT_0143e410;
		//         lVar9 = in_stack_00000018;
		//       } while (lVar16 != 0x10);
		//       iVar12 = iVar12 + 4;
		//       iVar13 = iVar13 + -4;
		//     } while (iVar12 < iVar13);
		//     uVar8 = *(undefined8 *)(in_stack_00000018 + 0x18);
		//     unaff_x20 = in_stack_00000018;
		//     if (4 < (int)uVar8 + -4) {
		//       uVar7 = 4;
		//       do {
		//         uVar11 = (uint)uVar8;
		//         lVar9 = *(long *)puVar6;
		//         if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar9 = *(long *)puVar6;
		//           uVar11 = (uint)*(undefined8 *)(in_stack_00000018 + 0x18);
		//         }
		//         lVar17 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x38);
		//         lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 8);
		//         if (uVar11 <= uVar7) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         puVar15 = (uint *)(in_stack_00000018 + (long)(int)uVar7 * 4 + 0x20);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar9 + 0x18) <= *puVar15 >> 0x18) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         bVar2 = *(byte *)(lVar9 + (ulong)(*puVar15 >> 0x18) + 0x20);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar17 + 0x18) <= (uint)bVar2) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         lVar9 = *(long *)(*(long *)(*(long *)puVar6 + 0xb8) + 0x40);
		//         lVar16 = *(long *)(*(long *)(*(long *)puVar6 + 0xb8) + 8);
		//         if (*(uint *)(in_stack_00000018 + 0x18) <= uVar7) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = *puVar15 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar16 + 0x18) <= uVar11) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         bVar3 = *(byte *)(lVar16 + (ulong)uVar11 + 0x20);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar9 + 0x18) <= (uint)bVar3) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)puVar6 + 0xb8) + 0x48);
		//         lVar19 = *(long *)(*(long *)(*(long *)puVar6 + 0xb8) + 8);
		//         if (*(uint *)(in_stack_00000018 + 0x18) <= uVar7) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = *puVar15 >> 8 & 0xff;
		//         if (*(uint *)(lVar19 + 0x18) <= uVar11) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         bVar4 = *(byte *)(lVar19 + (ulong)uVar11 + 0x20);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar16 + 0x18) <= (uint)bVar4) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         lVar19 = *(long *)(*(long *)(*(long *)puVar6 + 0xb8) + 0x50);
		//         lVar20 = *(long *)(*(long *)(*(long *)puVar6 + 0xb8) + 8);
		//         if (*(uint *)(in_stack_00000018 + 0x18) <= uVar7) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar20 + 0x18) <= (uint)*(byte *)puVar15) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         bVar5 = *(byte *)(lVar20 + (ulong)*(byte *)puVar15 + 0x20);
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar19 + 0x18) <= (uint)bVar5) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000018 + 0x18) <= uVar7) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         *puVar15 = *(uint *)(lVar9 + (ulong)bVar3 * 4 + 0x20) ^
		//                    *(uint *)(lVar17 + (ulong)bVar2 * 4 + 0x20) ^
		//                    *(uint *)(lVar16 + (ulong)bVar4 * 4 + 0x20) ^
		//                    *(uint *)(lVar19 + (ulong)bVar5 * 4 + 0x20);
		//         uVar8 = *(undefined8 *)(in_stack_00000018 + 0x18);
		//         uVar7 = uVar7 + 1;
		//       } while ((int)uVar7 < (int)uVar8 + -4);
		//     }
		//   }
		//   *(long *)(in_stack_00000010 + 0x58) = unaff_x20;
		//   return;
		// }
	}

	// RVA: 0x754AF8
	private void InternalSend(List<string> recipientEndpointIds, byte[] payload) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$InternalSend @ 0x754AF8
		// // private void InternalSend(List<string> recipientEndpointIds, byte[] payload) { }
		//
		// void FUN_00754af8(ulong param_1)
		//
		// {
		//   long unaff_x19;
		//   long unaff_x20;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01433320);
		//     *(undefined1 *)(unaff_x20 + 0x17c) = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01444ad8 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01444ad8 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00a3f1bc();
		//   *(undefined4 *)(unaff_x19 + 0x14) = 8;
		//   return;
		// }
	}

	// RVA: 0x754F24
	public void StartAdvertising(string name, List<string> appIdentifiers, Nullable<TimeSpan> advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$StartAdvertising @ 0x754F24
		// // public void StartAdvertising(string name, List<string> appIdentifiers, Nullable<TimeSpan> advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback) { }
		//
		// void FUN_00754f24(undefined8 param_1)
		//
		// {
		//   undefined4 uVar1;
		//   byte bVar2;
		//   byte bVar3;
		//   byte bVar4;
		//   byte bVar5;
		//   undefined *puVar6;
		//   uint uVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   uint in_w8;
		//   uint uVar10;
		//   uint uVar11;
		//   long unaff_x20;
		//   int iVar12;
		//   int unaff_w22;
		//   int iVar13;
		//   undefined4 *puVar14;
		//   uint *puVar15;
		//   uint unaff_w24;
		//   long lVar16;
		//   long lVar17;
		//   int iVar18;
		//   long unaff_x25;
		//   uint *unaff_x26;
		//   long *unaff_x27;
		//   long lVar19;
		//   long lVar20;
		//   ulong in_stack_00000008;
		//   long in_stack_00000010;
		//   long in_stack_00000018;
		//
		//   while( true ) {
		//     if (in_w8 <= unaff_w24 - 1) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     iVar12 = *(int *)(in_stack_00000010 + 0x60);
		//     uVar7 = *(uint *)(unaff_x20 + (long)(int)(unaff_w24 - 1) * 4 + 0x20);
		//     iVar13 = 0;
		//     if (iVar12 != 0) {
		//       iVar13 = (int)unaff_w24 / iVar12;
		//     }
		//     if (unaff_w24 == iVar13 * iVar12) {
		//       param_1 = FUN_007562c4(param_1,uVar7 >> 0x18 | uVar7 << 8);
		//       lVar9 = *unaff_x27;
		//       uVar7 = (uint)param_1;
		//       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//         param_1 = FUN_005013d0(lVar9);
		//         lVar9 = *unaff_x27;
		//       }
		//       lVar9 = **(long **)(lVar9 + 0xb8);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = 0;
		//       if (*(int *)(in_stack_00000010 + 0x60) != 0) {
		//         uVar11 = (int)unaff_w24 / *(int *)(in_stack_00000010 + 0x60);
		//       }
		//       if (*(uint *)(lVar9 + 0x18) <= uVar11) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar7 = *(uint *)(lVar9 + (long)(int)uVar11 * 4 + 0x20) ^ uVar7;
		//       unaff_x20 = in_stack_00000018;
		//     }
		//     else if ((6 < iVar12) && (unaff_w24 - iVar13 * iVar12 == 4)) {
		//       param_1 = FUN_007562c4(param_1,uVar7);
		//       uVar7 = (uint)param_1;
		//     }
		//     uVar11 = unaff_w24 - *(int *)(in_stack_00000010 + 0x60);
		//     uVar10 = (uint)*(undefined8 *)(unaff_x20 + 0x18);
		//     if (uVar10 <= uVar11) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if (uVar10 <= unaff_w24) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     *unaff_x26 = *(uint *)(unaff_x20 + (long)(int)uVar11 * 4 + 0x20) ^ uVar7;
		//     unaff_x25 = unaff_x25 + -1;
		//     unaff_w24 = unaff_w24 + 1;
		//     if (unaff_x25 == 0) break;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     in_w8 = *(uint *)(unaff_x20 + 0x18);
		//     unaff_x26 = unaff_x26 + 1;
		//   }
		//   if ((in_stack_00000008 & 1) == 0) {
		//     iVar12 = 0;
		//     iVar13 = unaff_w22 + -4;
		//     lVar9 = unaff_x20;
		//     do {
		//       lVar16 = 0;
		//       iVar18 = 0;
		//       lVar17 = unaff_x20 + 0x20 + (long)iVar12 * 4;
		//       do {
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = (uint)*(undefined8 *)(lVar9 + 0x18);
		//         if (uVar7 <= (uint)(iVar12 + iVar18)) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar1 = *(undefined4 *)(lVar17 + lVar16);
		//         uVar11 = iVar13 + iVar18;
		//         if (uVar7 <= uVar11) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         puVar14 = (undefined4 *)(lVar9 + (long)(int)uVar11 * 4 + 0x20);
		//         if (uVar7 <= (uint)(iVar12 + iVar18)) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         *(undefined4 *)(lVar17 + lVar16) = *puVar14;
		//         if (*(uint *)(in_stack_00000018 + 0x18) <= uVar11) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         lVar16 = lVar16 + 4;
		//         iVar18 = iVar18 + 1;
		//         *puVar14 = uVar1;
		//         puVar6 = PTR_DAT_0143e410;
		//         lVar9 = in_stack_00000018;
		//       } while (lVar16 != 0x10);
		//       iVar12 = iVar12 + 4;
		//       iVar13 = iVar13 + -4;
		//     } while (iVar12 < iVar13);
		//     uVar8 = *(undefined8 *)(in_stack_00000018 + 0x18);
		//     unaff_x20 = in_stack_00000018;
		//     if (4 < (int)uVar8 + -4) {
		//       uVar7 = 4;
		//       do {
		//         uVar11 = (uint)uVar8;
		//         lVar9 = *(long *)puVar6;
		//         if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar9 = *(long *)puVar6;
		//           uVar11 = (uint)*(undefined8 *)(in_stack_00000018 + 0x18);
		//         }
		//         lVar17 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x38);
		//         lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 8);
		//         if (uVar11 <= uVar7) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         puVar15 = (uint *)(in_stack_00000018 + (long)(int)uVar7 * 4 + 0x20);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar9 + 0x18) <= *puVar15 >> 0x18) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         bVar2 = *(byte *)(lVar9 + (ulong)(*puVar15 >> 0x18) + 0x20);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar17 + 0x18) <= (uint)bVar2) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         lVar9 = *(long *)(*(long *)(*(long *)puVar6 + 0xb8) + 0x40);
		//         lVar16 = *(long *)(*(long *)(*(long *)puVar6 + 0xb8) + 8);
		//         if (*(uint *)(in_stack_00000018 + 0x18) <= uVar7) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = *puVar15 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar16 + 0x18) <= uVar11) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         bVar3 = *(byte *)(lVar16 + (ulong)uVar11 + 0x20);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar9 + 0x18) <= (uint)bVar3) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)puVar6 + 0xb8) + 0x48);
		//         lVar19 = *(long *)(*(long *)(*(long *)puVar6 + 0xb8) + 8);
		//         if (*(uint *)(in_stack_00000018 + 0x18) <= uVar7) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = *puVar15 >> 8 & 0xff;
		//         if (*(uint *)(lVar19 + 0x18) <= uVar11) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         bVar4 = *(byte *)(lVar19 + (ulong)uVar11 + 0x20);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar16 + 0x18) <= (uint)bVar4) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         lVar19 = *(long *)(*(long *)(*(long *)puVar6 + 0xb8) + 0x50);
		//         lVar20 = *(long *)(*(long *)(*(long *)puVar6 + 0xb8) + 8);
		//         if (*(uint *)(in_stack_00000018 + 0x18) <= uVar7) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar20 + 0x18) <= (uint)*(byte *)puVar15) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         bVar5 = *(byte *)(lVar20 + (ulong)*(byte *)puVar15 + 0x20);
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar19 + 0x18) <= (uint)bVar5) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000018 + 0x18) <= uVar7) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         *puVar15 = *(uint *)(lVar9 + (ulong)bVar3 * 4 + 0x20) ^
		//                    *(uint *)(lVar17 + (ulong)bVar2 * 4 + 0x20) ^
		//                    *(uint *)(lVar16 + (ulong)bVar4 * 4 + 0x20) ^
		//                    *(uint *)(lVar19 + (ulong)bVar5 * 4 + 0x20);
		//         uVar8 = *(undefined8 *)(in_stack_00000018 + 0x18);
		//         uVar7 = uVar7 + 1;
		//       } while ((int)uVar7 < (int)uVar8 + -4);
		//     }
		//   }
		//   *(long *)(in_stack_00000010 + 0x58) = unaff_x20;
		//   return;
		// }
	}

	// RVA: 0x755658
	private AndroidJavaObject CreateAdvertisingOptions() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$CreateAdvertisingOptions @ 0x755658
		// // private AndroidJavaObject CreateAdvertisingOptions() { }
		//
		// void FUN_00755658(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//
		//   FUN_004e2a50();
		//   uVar1 = FUN_00a0fbac(*(undefined8 *)PTR_DAT_01439798);
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01436600);
		//   FUN_00a3f7ec(uVar2,uVar1,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_01421ad8);
		// }
	}

	// RVA: 0x755ACC
	public void StopAdvertising() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$StopAdvertising @ 0x755ACC
		// // public void StopAdvertising() { }
		//
		// void FUN_00755acc(void)
		//
		// {
		//   long *unaff_x19;
		//
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00755aec. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*unaff_x19 + 0x1a8))();
		//   return;
		// }
	}

	// RVA: 0x755B5C
	public void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$SendConnectionRequest @ 0x755B5C
		// // public void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener) { }
		//
		// void FUN_00755b5c(undefined8 param_1,undefined8 param_2,code *UNRECOVERED_JUMPTABLE)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x00755b5c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x756028
	public void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$AcceptConnectionRequest @ 0x756028
		// // public void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener) { }
		//
		// void FUN_00756028(void)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   undefined8 uVar2;
		//   long unaff_x21;
		//   long *plVar3;
		//
		//   if (*(int *)(unaff_x19 + 0x18) << 3 != *(int *)(unaff_x21 + 0x10)) {
		//     uVar2 = *(undefined8 *)PTR_DAT_0142f250;
		//     uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//     FUN_009e2b00(uVar1,uVar2,*(undefined8 *)PTR_DAT_0143baa0,0);
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_014510d0);
		//   }
		//   plVar3 = *(long **)(unaff_x21 + 0x48);
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00756070. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*plVar3 + 0x298))(plVar3);
		//   return;
		// }
	}

	// RVA: 0x75640C
	public void StartDiscovery(string serviceId, Nullable<TimeSpan> advertisingDuration, IDiscoveryListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$StartDiscovery @ 0x75640C
		// // public void StartDiscovery(string serviceId, Nullable<TimeSpan> advertisingDuration, IDiscoveryListener listener) { }
		//
		// void FUN_0075640c(undefined8 param_1)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0,0);
		// }
	}

	// RVA: 0x756AC0
	private AndroidJavaObject CreateDiscoveryOptions() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$CreateDiscoveryOptions @ 0x756AC0
		// // private AndroidJavaObject CreateDiscoveryOptions() { }
		//
		// void FUN_00756ac0(void)
		//
		// {
		//   int *piVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   uint uVar7;
		//   uint uVar8;
		//   uint uVar9;
		//   undefined *puVar10;
		//   undefined *puVar11;
		//   undefined8 uVar12;
		//   long unaff_x19;
		//   long lVar13;
		//   long lVar14;
		//   long lVar15;
		//   long lVar16;
		//   long lVar17;
		//   long lVar18;
		//   long lVar19;
		//   long lVar20;
		//   undefined4 *puVar21;
		//   long unaff_x20;
		//   uint uVar22;
		//   ulong uVar23;
		//   long lVar24;
		//   uint unaff_w22;
		//   long *unaff_x23;
		//   long lVar25;
		//   long lVar26;
		//   uint unaff_w24;
		//   long lVar27;
		//   uint unaff_w25;
		//   uint uVar28;
		//   long lVar29;
		//   long lVar30;
		//   ulong unaff_x26;
		//   long lVar31;
		//   uint unaff_w27;
		//   uint uVar32;
		//   uint unaff_w28;
		//   long in_stack_00000008;
		//   uint uStack0000000000000014;
		//   uint uStack000000000000001c;
		//   uint uStack0000000000000024;
		//   uint uStack000000000000002c;
		//   uint uStack0000000000000030;
		//   uint uStack0000000000000034;
		//   uint uStack0000000000000038;
		//   uint uStack000000000000003c;
		//   uint uStack0000000000000040;
		//   uint uStack0000000000000044;
		//   uint uStack0000000000000048;
		//   uint uStack000000000000004c;
		//   uint uStack0000000000000050;
		//   long in_stack_00000058;
		//
		//   puVar10 = PTR_DAT_0143e410;
		//   uVar23 = unaff_x26 >> 0x18 & 0xff;
		//   if (*(uint *)(unaff_x19 + 0x18) <= (uint)uVar23) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(unaff_x19 + uVar23 * 4 + 0x20);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar28 = unaff_w28 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar28) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar32 = unaff_w22 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar32) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar14 + (ulong)uVar32 * 4 + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (unaff_w25 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar15 + (ulong)(unaff_w25 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(unaff_x20 + 0x18) < 7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= unaff_w28 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar32 = unaff_w22 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar32) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar22 = unaff_w25 >> 8 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar22) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = (uint)unaff_x26 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 0x18) < 8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000048 =
		//        unaff_w24 ^ uStack000000000000004c ^ unaff_w27 ^ uStack0000000000000044 ^
		//        uStack0000000000000048;
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar29 + 0x18) <= uStack0000000000000048 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000034 =
		//        uStack000000000000003c ^ uStack0000000000000040 ^ uStack0000000000000038 ^
		//        uStack0000000000000030 ^ uStack0000000000000034;
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uStack0000000000000034 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar31 + 0x18) <= uVar3) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar28 = *(uint *)(lVar13 + (ulong)uVar28 * 4 + 0x20) ^ uStack000000000000002c ^
		//            uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(unaff_x20 + 0x38);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar28 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar4) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar32 = *(uint *)(lVar15 + (ulong)uVar32 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(unaff_w28 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)uVar22 * 4 + 0x20) ^
		//            *(uint *)(lVar25 + (ulong)uVar2 * 4 + 0x20) ^ *(uint *)(unaff_x20 + 0x3c);
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= (uVar32 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 9) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= uStack0000000000000034 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar22 = uVar28 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar22) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar32 >> 8 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar25 + 0x18) <= (uStack0000000000000048 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 10) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar28 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar17 + (ulong)(uVar28 >> 0x18) * 4 + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar32 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uStack0000000000000048 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar17 + (ulong)uVar6 * 4 + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uStack0000000000000034 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar19 + (ulong)(uStack0000000000000034 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xb) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar32 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uStack0000000000000048 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uStack0000000000000034 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar26 + 0x18) <= (uVar28 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xc) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar3 = *(uint *)(lVar31 + (ulong)uVar3 * 4 + 0x20) ^
		//           *(uint *)(lVar29 + (ulong)(uStack0000000000000048 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar24 + (ulong)uVar4 * 4 + 0x20) ^
		//           *(uint *)(lVar13 + (ulong)(uVar32 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x40);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar3 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar22 = *(uint *)(lVar15 + (ulong)uVar22 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uStack0000000000000034 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar25 + (ulong)(uStack0000000000000048 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x44);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar22 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar4 = *(uint *)(lVar18 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x48);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar28 = *(uint *)(lVar19 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar32 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar26 + (ulong)(uVar28 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x4c);
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar28 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xd) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= uVar22 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar32 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar32) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar28 >> 8 & 0xff;
		//   if (*(uint *)(lVar29 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar31 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xe) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar4 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar24 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar28 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar24 + (ulong)uVar8 * 4 + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= (uVar22 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar18 + (ulong)(uVar22 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xf) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar28 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar22 >> 8 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar9) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x10) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar2 = *(uint *)(lVar13 + (ulong)uVar2 * 4 + 0x20) ^
		//           *(uint *)(lVar30 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar15 + (ulong)(uVar28 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x50);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar26 + 0x18) <= uVar2 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar32 = *(uint *)(lVar25 + (ulong)uVar32 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar22 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar29 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar31 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x54);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar22 = uVar32 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar22) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar3 = *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x58);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar28 = *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar28 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x5c);
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar28 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x11) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= uVar32 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar4) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar28 >> 8 & 0xff;
		//   if (*(uint *)(lVar29 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar31 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x12) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar3 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar24 + (ulong)(uVar3 >> 0x18) * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar28 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar24 + (ulong)uVar8 * 4 + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= (uVar32 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar18 + (ulong)(uVar32 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x13) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar28 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar32 >> 8 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar9) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x14) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar22 = *(uint *)(lVar13 + (ulong)uVar22 * 4 + 0x20) ^
		//            *(uint *)(lVar26 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)(uVar28 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x60);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar22 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar32 = *(uint *)(lVar25 + (ulong)uVar4 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar32 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar29 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar31 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 100)
		//   ;
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar32 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar4 = *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x68);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar28 = *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar28 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x6c);
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar28 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x15) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= uVar32 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar3) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar28 >> 8 & 0xff;
		//   if (*(uint *)(lVar29 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar31 + 0x18) <= (uVar22 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x16) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar4 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar24 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar28 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar22 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar24 + (ulong)uVar8 * 4 + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= (uVar32 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar18 + (ulong)(uVar32 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x17) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar28 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar22 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar32 >> 8 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar9) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar2 = *(uint *)(lVar13 + (ulong)uVar2 * 4 + 0x20) ^
		//           *(uint *)(lVar30 + (ulong)(uVar22 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar15 + (ulong)(uVar28 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x70);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar26 + 0x18) <= uVar2 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar32 = *(uint *)(lVar25 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar32 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar29 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar31 + (ulong)(uVar22 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x74);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar22 = uVar32 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar22) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar3 = *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x78);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar28 = *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar28 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x7c);
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar28 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x19) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= uVar32 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar4) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar28 >> 8 & 0xff;
		//   if (*(uint *)(lVar29 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar31 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1a) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar3 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar24 + (ulong)(uVar3 >> 0x18) * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar28 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar24 + (ulong)uVar8 * 4 + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= (uVar32 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar18 + (ulong)(uVar32 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1b) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar28 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar32 >> 8 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar9) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1c) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar22 = *(uint *)(lVar13 + (ulong)uVar22 * 4 + 0x20) ^
		//            *(uint *)(lVar26 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)(uVar28 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x80);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar22 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar32 = *(uint *)(lVar25 + (ulong)uVar4 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar32 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar29 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar31 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x84);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar32 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar4 = *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x88);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar28 = *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar28 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x8c);
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar28 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1d) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= uVar32 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar3) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar28 >> 8 & 0xff;
		//   if (*(uint *)(lVar29 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar31 + 0x18) <= (uVar22 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1e) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar4 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar24 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar28 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar22 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar24 + (ulong)uVar8 * 4 + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= (uVar32 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar18 + (ulong)(uVar32 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1f) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar28 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar22 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar32 >> 8 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar9) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x20) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar2 = *(uint *)(lVar13 + (ulong)uVar2 * 4 + 0x20) ^
		//           *(uint *)(lVar30 + (ulong)(uVar22 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar15 + (ulong)(uVar28 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x90);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar26 + 0x18) <= uVar2 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar32 = *(uint *)(lVar25 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar32 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar29 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar31 + (ulong)(uVar22 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x94);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar22 = uVar32 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar22) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar3 = *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x98);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar28 = *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar28 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x9c);
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar28 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x21) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= uVar32 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar4) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar28 >> 8 & 0xff;
		//   if (*(uint *)(lVar29 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar31 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000002c = *(uint *)(lVar31 + (ulong)(uVar2 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x22) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar31 + 0x18) <= uVar3 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar28 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack0000000000000024 = *(uint *)(lVar24 + (ulong)uVar7 * 4 + 0x20);
		//   if (lVar17 != 0) {
		//     uVar7 = uVar2 >> 8 & 0xff;
		//     if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar24 + 0x18) <= (uVar32 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x23) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uStack000000000000001c = *(uint *)(in_stack_00000058 + 0xa8);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= uVar28 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uStack0000000000000014 = *(uint *)(lVar18 + (ulong)(uVar28 >> 0x18) * 4 + 0x20);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uVar2 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar9 = uVar32 >> 8 & 0xff;
		//     if (*(uint *)(lVar18 + 0x18) <= uVar9) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar20 + 0x18) <= (uVar3 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x24) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     uVar28 = *(uint *)(lVar13 + (ulong)uVar22 * 4 + 0x20) ^
		//              *(uint *)(lVar26 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//              *(uint *)(lVar15 + (ulong)(uVar28 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xa0);
		//     lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= uVar28 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uVar22 = *(uint *)(lVar25 + (ulong)uVar4 * 4 + 0x20) ^
		//              *(uint *)(lVar16 + (ulong)(uVar32 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar29 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000002c ^
		//              *(uint *)(in_stack_00000058 + 0xa4);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar22 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uVar32 = uStack0000000000000024 ^ *(uint *)(lVar31 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20) ^
		//              *(uint *)(lVar24 + (ulong)(uVar32 & 0xff) * 4 + 0x20) ^ uStack000000000000001c;
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar32 >> 8 & 0xff;
		//     if (*(uint *)(lVar15 + 0x18) <= uVar4) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     uVar3 = *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^ uStack0000000000000014 ^
		//             *(uint *)(lVar18 + (ulong)uVar9 * 4 + 0x20) ^
		//             *(uint *)(lVar20 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//             *(uint *)(in_stack_00000058 + 0xac);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar16 + 0x18) <= (uVar3 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x25) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar25 + 0x18) <= uVar22 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar32 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar29 + 0x18) <= uVar5) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar3 >> 8 & 0xff;
		//     if (*(uint *)(lVar31 + 0x18) <= uVar6) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar24 + 0x18) <= (uVar28 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     uStack000000000000002c = *(uint *)(lVar24 + (ulong)(uVar28 & 0xff) * 4 + 0x20);
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x26) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar24 + 0x18) <= uVar32 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uStack0000000000000024 = *(uint *)(lVar24 + (ulong)(uVar32 >> 0x18) * 4 + 0x20);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar3 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uVar28 >> 8 & 0xff;
		//     if (*(uint *)(lVar24 + 0x18) <= uVar8) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     uStack000000000000001c = *(uint *)(lVar24 + (ulong)uVar8 * 4 + 0x20);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= (uVar22 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x27) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xb8);
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar24 + 0x18) <= uVar3 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uVar28 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar9 = uVar22 >> 8 & 0xff;
		//     if (*(uint *)(lVar20 + 0x18) <= uVar9) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar26 + 0x18) <= (uVar32 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x28) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     uStack000000000000004c =
		//          *(uint *)(lVar14 + (ulong)uVar2 * 4 + 0x20) ^
		//          *(uint *)(lVar13 + (ulong)(uVar28 >> 0x18) * 4 + 0x20) ^
		//          *(uint *)(lVar15 + (ulong)uVar4 * 4 + 0x20) ^
		//          *(uint *)(lVar16 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xb0);
		//     uVar28 = *(uint *)(lVar29 + (ulong)uVar5 * 4 + 0x20) ^
		//              *(uint *)(lVar25 + (ulong)(uVar22 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar31 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000002c ^
		//              *(uint *)(in_stack_00000058 + 0xb4);
		//     uVar22 = *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20) ^ uStack0000000000000024 ^
		//              uStack000000000000001c ^ *(uint *)(lVar18 + (ulong)(uVar22 & 0xff) * 4 + 0x20) ^
		//              uStack0000000000000014;
		//     uVar32 = *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//              *(uint *)(lVar24 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar20 + (ulong)uVar9 * 4 + 0x20) ^
		//              *(uint *)(lVar26 + (ulong)(uVar32 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xbc);
		//     if (*(int *)(_uStack0000000000000050 + 100) < 0xb) {
		//       lVar13 = 0x28;
		//       uStack0000000000000050 = uVar22;
		//     }
		//     else {
		//       lVar13 = *(long *)PTR_DAT_0143e410;
		//       if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar13 = *(long *)puVar10;
		//       }
		//       puVar11 = PTR_DAT_0143e410;
		//       lVar13 = *(long *)(*(long *)(lVar13 + 0xb8) + 0x18);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar13 + 0x18) <= uStack000000000000004c >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uVar28 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar22 >> 8 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar3) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= (uVar32 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x29) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar25 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//       if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar25 + 0x18) <= uVar28 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar29 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//       if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uVar22 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar29 + 0x18) <= uVar4) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar31 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//       if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar32 >> 8 & 0xff;
		//       if (*(uint *)(lVar31 + 0x18) <= uVar5) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar24 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       uStack000000000000002c = *(uint *)(lVar24 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20)
		//       ;
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2a) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar24 + 0x18) <= uVar22 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar32 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar6) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//       uStack0000000000000024 = *(uint *)(lVar17 + (ulong)uVar6 * 4 + 0x20);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uStack000000000000004c >> 8 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar6) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= (uVar28 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2b) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//       uStack000000000000001c = *(uint *)(in_stack_00000058 + 200);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar19 + 0x18) <= uVar32 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar20 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//       uStack0000000000000014 = *(uint *)(lVar19 + (ulong)(uVar32 >> 0x18) * 4 + 0x20);
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uStack000000000000004c >> 0x10 & 0xff;
		//       if (*(uint *)(lVar20 + 0x18) <= uVar7) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar28 >> 8 & 0xff;
		//       if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar26 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//       if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar26 + 0x18) <= (uVar22 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2c) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uVar32 = *(uint *)(lVar14 + (ulong)uVar2 * 4 + 0x20) ^
		//                *(uint *)(lVar13 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar15 + (ulong)uVar3 * 4 + 0x20) ^
		//                *(uint *)(lVar16 + (ulong)(uVar32 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xc0);
		//       if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar30 + 0x18) <= uVar32 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uVar2 = *(uint *)(lVar29 + (ulong)uVar4 * 4 + 0x20) ^
		//               *(uint *)(lVar25 + (ulong)(uVar28 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar31 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000002c ^
		//               *(uint *)(in_stack_00000058 + 0xc4);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar2 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uVar4 = uStack0000000000000024 ^ *(uint *)(lVar24 + (ulong)(uVar22 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar18 + (ulong)uVar6 * 4 + 0x20) ^
		//               *(uint *)(lVar17 + (ulong)(uVar28 & 0xff) * 4 + 0x20) ^ uStack000000000000001c;
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar28 = uVar4 >> 8 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar28) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       uVar22 = *(uint *)(lVar20 + (ulong)uVar7 * 4 + 0x20) ^ uStack0000000000000014 ^
		//                *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//                *(uint *)(lVar26 + (ulong)(uVar22 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xcc);
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar15 + 0x18) <= (uVar22 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2d) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= uVar2 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar4 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar25 + 0x18) <= uVar5) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar22 >> 8 & 0xff;
		//       if (*(uint *)(lVar29 + 0x18) <= uVar6) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar31 + 0x18) <= (uVar32 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       uStack000000000000002c = *(uint *)(lVar31 + (ulong)(uVar32 & 0xff) * 4 + 0x20);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2e) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar31 + 0x18) <= uVar4 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uStack0000000000000024 = *(uint *)(lVar31 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar22 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar24 + 0x18) <= uVar7) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar32 >> 8 & 0xff;
		//       if (*(uint *)(lVar31 + 0x18) <= uVar8) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uStack000000000000001c = *(uint *)(lVar31 + (ulong)uVar8 * 4 + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= (uVar2 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2f) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xd8);
		//       if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar31 + 0x18) <= uVar22 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar32 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = uVar2 >> 8 & 0xff;
		//       if (*(uint *)(lVar19 + 0x18) <= uVar9) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar20 + 0x18) <= (uVar4 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x30) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       uStack000000000000004c =
		//            *(uint *)(lVar13 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar30 + (ulong)(uVar32 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)uVar28 * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)(uVar22 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xd0);
		//       piVar1 = (int *)(_uStack0000000000000050 + 100);
		//       uVar28 = *(uint *)(lVar25 + (ulong)uVar5 * 4 + 0x20) ^
		//                *(uint *)(lVar16 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar29 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000002c ^
		//                *(uint *)(in_stack_00000058 + 0xd4);
		//       uStack0000000000000050 =
		//            *(uint *)(lVar24 + (ulong)uVar7 * 4 + 0x20) ^ uStack0000000000000024 ^
		//            uStack000000000000001c ^ *(uint *)(lVar17 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            uStack0000000000000014;
		//       uVar32 = *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//                *(uint *)(lVar31 + (ulong)(uVar22 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar19 + (ulong)uVar9 * 4 + 0x20) ^
		//                *(uint *)(lVar20 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xdc);
		//       if (*piVar1 < 0xd) {
		//         lVar13 = 0x30;
		//       }
		//       else {
		//         lVar13 = *(long *)PTR_DAT_0143e410;
		//         if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar13 = *(long *)puVar11;
		//         }
		//         lVar13 = *(long *)(*(long *)(lVar13 + 0xb8) + 0x18);
		//         if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar13 + 0x18) <= uStack000000000000004c >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//         if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar22 = uVar28 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar14 + 0x18) <= uVar22) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar15 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//         if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//         if (*(uint *)(lVar15 + 0x18) <= uVar2) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar16 + 0x18) <= (uVar32 & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x31) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar25 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//         if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar25 + 0x18) <= uVar28 >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar29 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar29 + 0x18) <= uVar3) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar31 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//         if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = uVar32 >> 8 & 0xff;
		//         if (*(uint *)(lVar31 + 0x18) <= uVar4) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar24 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//         if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar24 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x32) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar17 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar17 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = uVar32 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar18 + 0x18) <= uVar5) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar19 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//         uStack000000000000002c = *(uint *)(lVar18 + (ulong)uVar5 * 4 + 0x20);
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = uStack000000000000004c >> 8 & 0xff;
		//         if (*(uint *)(lVar19 + 0x18) <= uVar5) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar18 + 0x18) <= (uVar28 & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x33) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar20 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//         uStack0000000000000024 = *(uint *)(in_stack_00000058 + 0xe8);
		//         if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar20 + 0x18) <= uVar32 >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar26 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//         uStack000000000000001c = *(uint *)(lVar20 + (ulong)(uVar32 >> 0x18) * 4 + 0x20);
		//         if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = uStack000000000000004c >> 0x10 & 0xff;
		//         if (*(uint *)(lVar26 + 0x18) <= uVar6) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar20 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//         if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = uVar28 >> 8 & 0xff;
		//         if (*(uint *)(lVar20 + 0x18) <= uVar7) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//         if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar30 + 0x18) <= (uStack0000000000000050 & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x34) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         uVar32 = *(uint *)(lVar14 + (ulong)uVar22 * 4 + 0x20) ^
		//                  *(uint *)(lVar13 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar15 + (ulong)uVar2 * 4 + 0x20) ^
		//                  *(uint *)(lVar16 + (ulong)(uVar32 & 0xff) * 4 + 0x20) ^
		//                  *(uint *)(in_stack_00000058 + 0xe0);
		//         if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar27 + 0x18) <= uVar32 >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         uVar22 = *(uint *)(lVar29 + (ulong)uVar3 * 4 + 0x20) ^
		//                  *(uint *)(lVar25 + (ulong)(uVar28 >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar31 + (ulong)uVar4 * 4 + 0x20) ^
		//                  *(uint *)(lVar24 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20) ^
		//                  *(uint *)(in_stack_00000058 + 0xe4);
		//         if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = uVar22 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         uVar3 = uStack000000000000002c ^
		//                 *(uint *)(lVar17 + (ulong)(uStack0000000000000050 >> 0x18) * 4 + 0x20) ^
		//                 *(uint *)(lVar19 + (ulong)uVar5 * 4 + 0x20) ^
		//                 *(uint *)(lVar18 + (ulong)(uVar28 & 0xff) * 4 + 0x20) ^ uStack0000000000000024;
		//         if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar28 = uVar3 >> 8 & 0xff;
		//         if (*(uint *)(lVar14 + 0x18) <= uVar28) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         uVar4 = *(uint *)(lVar26 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000001c ^
		//                 *(uint *)(lVar20 + (ulong)uVar7 * 4 + 0x20) ^
		//                 *(uint *)(lVar30 + (ulong)(uStack0000000000000050 & 0xff) * 4 + 0x20) ^
		//                 *(uint *)(in_stack_00000058 + 0xec);
		//         if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar15 + 0x18) <= (uVar4 & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x35) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar16 + 0x18) <= uVar22 >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = uVar3 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar25 + 0x18) <= uVar5) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = uVar4 >> 8 & 0xff;
		//         if (*(uint *)(lVar29 + 0x18) <= uVar6) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar31 + 0x18) <= (uVar32 & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         uStack000000000000002c = *(uint *)(lVar31 + (ulong)(uVar32 & 0xff) * 4 + 0x20);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x36) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar31 + 0x18) <= uVar3 >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = uVar4 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar24 + 0x18) <= uVar7) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar8 = uVar32 >> 8 & 0xff;
		//         if (*(uint *)(lVar17 + 0x18) <= uVar8) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         uStack0000000000000024 = *(uint *)(lVar17 + (ulong)uVar8 * 4 + 0x20);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar18 + 0x18) <= (uVar22 & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         uStack000000000000001c = *(uint *)(lVar18 + (ulong)(uVar22 & 0xff) * 4 + 0x20);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x37) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar17 + 0x18) <= uVar4 >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar8 = uVar32 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar9 = uVar22 >> 8 & 0xff;
		//         if (*(uint *)(lVar19 + 0x18) <= uVar9) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar20 + 0x18) <= (uVar3 & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         uStack000000000000004c =
		//              *(uint *)(lVar13 + (ulong)uVar2 * 4 + 0x20) ^
		//              *(uint *)(lVar27 + (ulong)(uVar32 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)uVar28 * 4 + 0x20) ^
		//              *(uint *)(lVar15 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xf0);
		//         uVar28 = *(uint *)(lVar25 + (ulong)uVar5 * 4 + 0x20) ^
		//                  *(uint *)(lVar16 + (ulong)(uVar22 >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar29 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000002c ^
		//                  *(uint *)(in_stack_00000058 + 0xf4);
		//         uStack0000000000000050 =
		//              *(uint *)(lVar24 + (ulong)uVar7 * 4 + 0x20) ^
		//              *(uint *)(lVar31 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^ uStack0000000000000024 ^
		//              uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0xf8);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x38) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar13 = 0x38;
		//         uVar32 = *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//                  *(uint *)(lVar17 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar19 + (ulong)uVar9 * 4 + 0x20) ^
		//                  *(uint *)(lVar20 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//                  *(uint *)(in_stack_00000058 + 0xfc);
		//       }
		//     }
		//     puVar10 = PTR_DAT_0143e410;
		//     lVar14 = *(long *)PTR_DAT_0143e410;
		//     if (((*(byte *)(lVar14 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar14 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar14 = *(long *)puVar10;
		//     }
		//     lVar14 = *(long *)(*(long *)(lVar14 + 0xb8) + 8);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar14 + 0x18) <= uStack000000000000004c >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     uVar22 = (uint)lVar13;
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar13 = in_stack_00000058 + lVar13 * 4;
		//     puVar21 = (undefined4 *)(lVar13 + 0x20);
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(in_stack_00000008 + 0x18) == 0) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x20) =
		//          *(byte *)(lVar14 + (ulong)(uStack000000000000004c >> 0x18) + 0x20) ^
		//          (byte)((uint)*puVar21 >> 0x18);
		//     lVar14 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar28 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x21) =
		//          (byte)*(undefined2 *)(lVar13 + 0x22) ^ *(byte *)(lVar14 + (ulong)uVar2 + 0x20);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 3) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x22) =
		//          *(byte *)(lVar13 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*puVar21 >> 8);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= (uVar32 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 4) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x23) =
		//          (byte)*puVar21 ^ *(byte *)(lVar13 + (ulong)(uVar32 & 0xff) + 0x20);
		//     uVar2 = uVar22 | 1;
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= uVar28 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar14 = in_stack_00000058 + (ulong)uVar2 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 5) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x24) =
		//          *(byte *)(lVar14 + 0x23) ^ *(byte *)(lVar13 + (ulong)(uVar28 >> 0x18) + 0x20);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 6) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x25) =
		//          (byte)*(undefined2 *)(lVar14 + 0x22) ^ *(byte *)(lVar13 + (ulong)uVar3 + 0x20);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar32 >> 8 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 7) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x26) =
		//          *(byte *)(lVar13 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar14 + 0x20) >> 8)
		//     ;
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 8) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x27) =
		//          (byte)*(undefined4 *)(lVar14 + 0x20) ^
		//          *(byte *)(lVar13 + (ulong)(uStack000000000000004c & 0xff) + 0x20);
		//     uVar2 = uVar2 + 1;
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar14 = in_stack_00000058 + (ulong)uVar2 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 9) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x28) =
		//          *(byte *)(lVar14 + 0x23) ^
		//          *(byte *)(lVar13 + (ulong)(uStack0000000000000050 >> 0x18) + 0x20);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar32 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 10) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x29) =
		//          (byte)*(undefined2 *)(lVar14 + 0x22) ^ *(byte *)(lVar13 + (ulong)uVar3 + 0x20);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uStack000000000000004c >> 8 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xb) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2a) =
		//          *(byte *)(lVar13 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar14 + 0x20) >> 8)
		//     ;
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= (uVar28 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xc) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2b) =
		//          (byte)*(undefined4 *)(lVar14 + 0x20) ^ *(byte *)(lVar13 + (ulong)(uVar28 & 0xff) + 0x20);
		//     uVar22 = uVar22 | 3;
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= uVar32 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar14 = in_stack_00000058 + (ulong)uVar22 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xd) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2c) =
		//          *(byte *)(lVar14 + 0x23) ^ *(byte *)(lVar13 + (ulong)(uVar32 >> 0x18) + 0x20);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar32 = uStack000000000000004c >> 0x10 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar32) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xe) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2d) =
		//          (byte)*(undefined2 *)(lVar14 + 0x22) ^ *(byte *)(lVar13 + (ulong)uVar32 + 0x20);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar28 = uVar28 >> 8 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar28) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xf) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2e) =
		//          *(byte *)(lVar13 + (ulong)uVar28 + 0x20) ^
		//          (byte)((uint)*(undefined4 *)(lVar14 + 0x20) >> 8);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((uStack0000000000000050 & 0xff) < *(uint *)(lVar13 + 0x18)) {
		//       if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (0xf < *(uint *)(in_stack_00000008 + 0x18)) {
		//         *(byte *)(in_stack_00000008 + 0x2f) =
		//              (byte)*(undefined4 *)(lVar14 + 0x20) ^
		//              *(byte *)(lVar13 + (ulong)(uStack0000000000000050 & 0xff) + 0x20);
		//         return;
		//       }
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x756ECC
	public void StopDiscovery(string serviceId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$StopDiscovery @ 0x756ECC
		// // public void StopDiscovery(string serviceId) { }
		//
		// void FUN_00756ecc(void)
		//
		// {
		//   int *piVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   uint uVar7;
		//   uint uVar8;
		//   undefined *puVar9;
		//   undefined *puVar10;
		//   undefined8 uVar11;
		//   long unaff_x19;
		//   long lVar12;
		//   long lVar13;
		//   long lVar14;
		//   long lVar15;
		//   long lVar16;
		//   long lVar17;
		//   long lVar18;
		//   long lVar19;
		//   undefined4 *puVar20;
		//   long unaff_x20;
		//   uint uVar21;
		//   ulong uVar22;
		//   uint unaff_w22;
		//   long *unaff_x23;
		//   long lVar23;
		//   long lVar24;
		//   ulong unaff_x24;
		//   uint unaff_w25;
		//   uint uVar25;
		//   long lVar26;
		//   long lVar27;
		//   uint unaff_w26;
		//   long lVar28;
		//   uint unaff_w27;
		//   uint uVar29;
		//   uint unaff_w28;
		//   long in_stack_00000008;
		//   uint uStack0000000000000014;
		//   uint uStack000000000000001c;
		//   uint uStack0000000000000024;
		//   uint uStack000000000000002c;
		//   uint uStack0000000000000034;
		//   uint uStack000000000000003c;
		//   uint uStack0000000000000044;
		//   uint uStack0000000000000048;
		//   uint uStack000000000000004c;
		//   uint uStack0000000000000050;
		//   long in_stack_00000058;
		//
		//   puVar9 = PTR_DAT_0143e410;
		//   uStack0000000000000044 = *(uint *)(unaff_x20 + 0x40);
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar22 = unaff_x24 >> 0x18 & 0xff;
		//   if (*(uint *)(unaff_x19 + 0x18) <= (uint)uVar22) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar29 = unaff_w26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar29) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar12 + (ulong)uVar29 * 4 + 0x20);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar29 = unaff_w28 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar29) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar12 + 0x18) <= (unaff_w22 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 0x18) < 10) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(unaff_x20 + 0x44);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= unaff_w26 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar14 + (ulong)(unaff_w26 >> 0x18) * 4 + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar25 = unaff_w28 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar25) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar21 = unaff_w22 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar14 + (ulong)uVar21 * 4 + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar21 = (uint)unaff_x24 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar16 + (ulong)uVar21 * 4 + 0x20);
		//   if (*(uint *)(unaff_x20 + 0x18) < 0xb) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= unaff_w28 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar21 = unaff_w22 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = (uint)unaff_x24 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar3) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= (unaff_w26 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 0x18) < 0xc) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar2 = unaff_w25 ^ uStack000000000000004c ^ uStack0000000000000048 ^ unaff_w27 ^
		//           uStack0000000000000044;
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar26 + 0x18) <= uVar2 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar29 = uStack000000000000003c ^ *(uint *)(unaff_x19 + uVar22 * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)uVar29 * 4 + 0x20) ^
		//            *(uint *)(lVar12 + (ulong)(unaff_w22 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar4) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar25 = *(uint *)(lVar15 + (ulong)uVar25 * 4 + 0x20) ^ uStack000000000000002c ^
		//            uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(unaff_x20 + 0x48);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar25 >> 8 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar21 = *(uint *)(lVar16 + (ulong)uVar21 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(unaff_w28 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)(unaff_w26 & 0xff) * 4 + 0x20) ^ *(uint *)(unaff_x20 + 0x4c);
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= (uVar21 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xd) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000044 = *(uint *)(in_stack_00000058 + 0x50);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= uVar29 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar25 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar3) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar15 + (ulong)uVar3 * 4 + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar21 >> 8 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar3) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xe) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x54);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar25 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar17 + (ulong)(uVar25 >> 0x18) * 4 + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar21 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar18 + (ulong)(uVar29 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xf) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar21 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= (uVar25 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x10) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar4 = *(uint *)(lVar28 + (ulong)uVar4 * 4 + 0x20) ^
		//           *(uint *)(lVar26 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar12 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar13 + (ulong)(uVar21 & 0xff) * 4 + 0x20) ^ uStack0000000000000044;
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= uVar4 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar29 = uStack000000000000003c ^ *(uint *)(lVar14 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar3) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar2 = *(uint *)(lVar23 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x58);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar25 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar21 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x5c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar25 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x11) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000044 = *(uint *)(in_stack_00000058 + 0x60);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar29 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar21 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar16 + (ulong)uVar21 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar21 = uVar25 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x12) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 100);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar2 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar23 + (ulong)(uVar2 >> 0x18) * 4 + 0x20);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar25 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar26 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar28 + (ulong)(uVar29 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x13) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar25 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x14) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar3 = *(uint *)(lVar12 + (ulong)uVar3 * 4 + 0x20) ^
		//           *(uint *)(lVar27 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar13 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^ uStack0000000000000044;
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar3 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar29 = uStack000000000000003c ^ *(uint *)(lVar15 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar21 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar21 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar4 = *(uint *)(lVar26 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x68);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar25 = *(uint *)(lVar28 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)(uVar25 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x6c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar25 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x15) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000044 = *(uint *)(in_stack_00000058 + 0x70);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar29 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar2) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar16 + (ulong)uVar2 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar25 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar2) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x16) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x74);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar4 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar23 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar25 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar26 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar28 + (ulong)(uVar29 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x17) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar25 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar21 = *(uint *)(lVar12 + (ulong)uVar21 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^ uStack0000000000000044;
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= uVar21 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar29 = uStack000000000000003c ^ *(uint *)(lVar15 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar3) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar2 = *(uint *)(lVar26 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x78);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar25 = *(uint *)(lVar28 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)(uVar25 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x7c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar25 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x19) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000044 = *(uint *)(in_stack_00000058 + 0x80);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar29 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar4) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar16 + (ulong)uVar4 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar25 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar4) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar21 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1a) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x84);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar2 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar23 + (ulong)(uVar2 >> 0x18) * 4 + 0x20);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar25 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar26 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar21 >> 8 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar28 + (ulong)(uVar29 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1b) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar25 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar21 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1c) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar3 = *(uint *)(lVar12 + (ulong)uVar3 * 4 + 0x20) ^
		//           *(uint *)(lVar27 + (ulong)(uVar21 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar13 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^ uStack0000000000000044;
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar3 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar29 = uStack000000000000003c ^ *(uint *)(lVar15 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar4 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar21 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar21 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar4 = *(uint *)(lVar26 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x88);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar25 = *(uint *)(lVar28 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)(uVar25 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x8c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar25 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1d) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000044 = *(uint *)(in_stack_00000058 + 0x90);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar29 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar2) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar16 + (ulong)uVar2 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar25 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar2) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1e) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x94);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar4 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar23 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar25 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar26 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar28 + (ulong)(uVar29 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1f) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar25 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x20) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar21 = *(uint *)(lVar12 + (ulong)uVar21 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^ uStack0000000000000044;
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= uVar21 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar29 = uStack000000000000003c ^ *(uint *)(lVar15 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar3) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar2 = *(uint *)(lVar26 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x98);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar25 = *(uint *)(lVar28 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)(uVar25 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x9c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000044 = *(uint *)(lVar13 + (ulong)uVar5 * 4 + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar25 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= uVar29 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000003c = *(uint *)(lVar13 + (ulong)(uVar29 >> 0x18) * 4 + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar4) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar25 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000034 = *(uint *)(lVar13 + (ulong)uVar5 * 4 + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar21 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000002c = *(uint *)(lVar16 + (ulong)(uVar21 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x22) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= uVar2 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar25 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack0000000000000024 = *(uint *)(lVar16 + (ulong)uVar5 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar21 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x23) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack000000000000001c = *(uint *)(in_stack_00000058 + 0xa8);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar25 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000014 = *(uint *)(lVar23 + (ulong)(uVar25 >> 0x18) * 4 + 0x20);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar21 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar26 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x24) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar25 = *(uint *)(lVar12 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)(uVar21 >> 0x18) * 4 + 0x20) ^ uStack0000000000000044 ^
		//            *(uint *)(lVar14 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa0);
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar12 + 0x18) <= uVar25 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar21 = *(uint *)(lVar15 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000003c ^
		//            uStack0000000000000034 ^ uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xa4);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar21 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar3) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar29 = uStack0000000000000024 ^ *(uint *)(lVar13 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^ uStack000000000000001c;
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar4) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000044 = *(uint *)(lVar15 + (ulong)uVar4 * 4 + 0x20);
		//   uVar2 = *(uint *)(lVar26 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000014 ^
		//           *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20) ^
		//           *(uint *)(lVar28 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xac)
		//   ;
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000003c = *(uint *)(lVar13 + (ulong)(uVar2 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x25) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= uVar21 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar29 >> 0x10 & 0xff;
		//   if (uVar4 < *(uint *)(lVar15 + 0x18)) {
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uStack0000000000000034 = *(uint *)(lVar15 + (ulong)uVar4 * 4 + 0x20);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar2 >> 8 & 0xff;
		//     if (*(uint *)(lVar16 + 0x18) <= uVar4) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar15 + 0x18) <= (uVar25 & 0xff)) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     uStack000000000000002c = *(uint *)(lVar15 + (ulong)(uVar25 & 0xff) * 4 + 0x20);
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x26) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar15 + 0x18) <= uVar29 >> 0x18) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uStack0000000000000024 = *(uint *)(lVar15 + (ulong)(uVar29 >> 0x18) * 4 + 0x20);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar2 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar17 + 0x18) <= uVar5) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar25 >> 8 & 0xff;
		//     if (*(uint *)(lVar15 + 0x18) <= uVar6) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     uStack000000000000001c = *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20);
		//     if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar23 + 0x18) <= (uVar21 & 0xff)) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x27) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xb8);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar15 + 0x18) <= uVar2 >> 0x18) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar25 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar26 + 0x18) <= uVar6) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar21 >> 8 & 0xff;
		//     if (*(uint *)(lVar28 + 0x18) <= uVar7) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= (uVar29 & 0xff)) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x28) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     uStack000000000000004c =
		//          *(uint *)(lVar14 + (ulong)uVar3 * 4 + 0x20) ^
		//          *(uint *)(lVar12 + (ulong)(uVar25 >> 0x18) * 4 + 0x20) ^ uStack0000000000000044 ^
		//          uStack000000000000003c ^ *(uint *)(in_stack_00000058 + 0xb0);
		//     uVar25 = uStack0000000000000034 ^ *(uint *)(lVar13 + (ulong)(uVar21 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar16 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000002c ^
		//              *(uint *)(in_stack_00000058 + 0xb4);
		//     uVar21 = *(uint *)(lVar17 + (ulong)uVar5 * 4 + 0x20) ^ uStack0000000000000024 ^
		//              uStack000000000000001c ^ *(uint *)(lVar23 + (ulong)(uVar21 & 0xff) * 4 + 0x20) ^
		//              uStack0000000000000014;
		//     uVar29 = *(uint *)(lVar26 + (ulong)uVar6 * 4 + 0x20) ^
		//              *(uint *)(lVar15 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar28 + (ulong)uVar7 * 4 + 0x20) ^
		//              *(uint *)(lVar18 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xbc);
		//     if (*(int *)(_uStack0000000000000050 + 100) < 0xb) {
		//       lVar12 = 0x28;
		//       uStack0000000000000050 = uVar21;
		//     }
		//     else {
		//       lVar12 = *(long *)PTR_DAT_0143e410;
		//       if (((*(byte *)(lVar12 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar12 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar12 = *(long *)puVar9;
		//       }
		//       puVar10 = PTR_DAT_0143e410;
		//       lVar12 = *(long *)(*(long *)(lVar12 + 0xb8) + 0x18);
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar12 + 0x18) <= uStack000000000000004c >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar25 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uVar21 >> 8 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar15 + 0x18) <= (uVar29 & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x29) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x18);
		//       uStack0000000000000044 = *(uint *)(in_stack_00000058 + 0xc0);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= uVar25 >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       uStack000000000000003c = *(uint *)(lVar16 + (ulong)(uVar25 >> 0x18) * 4 + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uVar21 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar4) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar29 >> 8 & 0xff;
		//       if (*(uint *)(lVar16 + 0x18) <= uVar5) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       uStack0000000000000034 = *(uint *)(lVar16 + (ulong)uVar5 * 4 + 0x20);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar23 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       uStack000000000000002c = *(uint *)(lVar23 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20)
		//       ;
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2a) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x18);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= uVar21 >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar29 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar23 + 0x18) <= uVar5) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar26 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       uStack0000000000000024 = *(uint *)(lVar23 + (ulong)uVar5 * 4 + 0x20);
		//       if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uStack000000000000004c >> 8 & 0xff;
		//       if (*(uint *)(lVar26 + 0x18) <= uVar5) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar23 + 0x18) <= (uVar25 & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2b) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x18);
		//       uStack000000000000001c = *(uint *)(in_stack_00000058 + 200);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar28 + 0x18) <= uVar29 >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       uStack0000000000000014 = *(uint *)(lVar28 + (ulong)(uVar29 >> 0x18) * 4 + 0x20);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uStack000000000000004c >> 0x10 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar6) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar25 >> 8 & 0xff;
		//       if (*(uint *)(lVar28 + 0x18) <= uVar7) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar19 + 0x18) <= (uVar21 & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2c) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uVar29 = *(uint *)(lVar13 + (ulong)uVar3 * 4 + 0x20) ^
		//                *(uint *)(lVar12 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar14 + (ulong)uVar2 * 4 + 0x20) ^
		//                *(uint *)(lVar15 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^ uStack0000000000000044;
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar24 + 0x18) <= uVar29 >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uVar3 = *(uint *)(lVar17 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000003c ^
		//               uStack0000000000000034 ^ uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xc4);
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uVar3 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar12 + 0x18) <= uVar2) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uVar4 = uStack0000000000000024 ^ *(uint *)(lVar16 + (ulong)(uVar21 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar26 + (ulong)uVar5 * 4 + 0x20) ^
		//               *(uint *)(lVar23 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^ uStack000000000000001c;
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar25 = uVar4 >> 8 & 0xff;
		//       if (*(uint *)(lVar13 + 0x18) <= uVar25) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       uVar21 = *(uint *)(lVar18 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000014 ^
		//                *(uint *)(lVar28 + (ulong)uVar7 * 4 + 0x20) ^
		//                *(uint *)(lVar19 + (ulong)(uVar21 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xcc);
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uStack0000000000000044 = *(uint *)(lVar13 + (ulong)uVar25 * 4 + 0x20);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= (uVar21 & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       uStack000000000000003c = *(uint *)(lVar14 + (ulong)(uVar21 & 0xff) * 4 + 0x20);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2d) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar13 + 0x18) <= uVar3 >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar25 = uVar4 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar25) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uStack0000000000000034 = *(uint *)(lVar14 + (ulong)uVar25 * 4 + 0x20);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar25 = uVar21 >> 8 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar25) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= (uVar29 & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       uStack000000000000002c = *(uint *)(lVar14 + (ulong)(uVar29 & 0xff) * 4 + 0x20);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2e) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= uVar4 >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uStack0000000000000024 = *(uint *)(lVar14 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar21 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar16 + 0x18) <= uVar5) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar29 >> 8 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar6) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uStack000000000000001c = *(uint *)(lVar14 + (ulong)uVar6 * 4 + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= (uVar3 & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2f) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xd8);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= uVar21 >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar29 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar23 + 0x18) <= uVar6) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar3 >> 8 & 0xff;
		//       if (*(uint *)(lVar26 + 0x18) <= uVar7) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar28 + 0x18) <= (uVar4 & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x30) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       uStack000000000000004c =
		//            *(uint *)(lVar12 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^ uStack0000000000000044 ^
		//            uStack000000000000003c ^ *(uint *)(in_stack_00000058 + 0xd0);
		//       piVar1 = (int *)(_uStack0000000000000050 + 100);
		//       uVar25 = uStack0000000000000034 ^ *(uint *)(lVar13 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar15 + (ulong)uVar25 * 4 + 0x20) ^ uStack000000000000002c ^
		//                *(uint *)(in_stack_00000058 + 0xd4);
		//       uStack0000000000000050 =
		//            *(uint *)(lVar16 + (ulong)uVar5 * 4 + 0x20) ^ uStack0000000000000024 ^
		//            uStack000000000000001c ^ *(uint *)(lVar17 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//            uStack0000000000000014;
		//       uVar29 = *(uint *)(lVar23 + (ulong)uVar6 * 4 + 0x20) ^
		//                *(uint *)(lVar14 + (ulong)(uVar21 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar26 + (ulong)uVar7 * 4 + 0x20) ^
		//                *(uint *)(lVar28 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xdc);
		//       if (*piVar1 < 0xd) {
		//         lVar12 = 0x30;
		//       }
		//       else {
		//         lVar12 = *(long *)PTR_DAT_0143e410;
		//         if (((*(byte *)(lVar12 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar12 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar12 = *(long *)puVar10;
		//         }
		//         lVar12 = *(long *)(*(long *)(lVar12 + 0xb8) + 0x18);
		//         if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar12 + 0x18) <= uStack000000000000004c >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//         if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar21 = uVar25 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar13 + 0x18) <= uVar21) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar14 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//         if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = uStack0000000000000050 >> 8 & 0xff;
		//         if (*(uint *)(lVar14 + 0x18) <= uVar3) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar15 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//         if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar15 + 0x18) <= (uVar29 & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x31) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar16 + 0x18) <= uVar25 >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar17 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//         uStack0000000000000044 = *(uint *)(lVar16 + (ulong)(uVar25 >> 0x18) * 4 + 0x20);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = uStack0000000000000050 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar17 + 0x18) <= uVar2) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = uVar29 >> 8 & 0xff;
		//         if (*(uint *)(lVar16 + 0x18) <= uVar4) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar23 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//         uStack000000000000003c = *(uint *)(lVar16 + (ulong)uVar4 * 4 + 0x20);
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar23 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         uStack0000000000000034 =
		//              *(uint *)(lVar23 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x32) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar16 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar23 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = uVar29 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar23 + 0x18) <= uVar4) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar26 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//         uStack000000000000002c = *(uint *)(lVar23 + (ulong)uVar4 * 4 + 0x20);
		//         if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = uStack000000000000004c >> 8 & 0xff;
		//         if (*(uint *)(lVar26 + 0x18) <= uVar4) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar23 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar23 + 0x18) <= (uVar25 & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x33) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar28 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//         uStack0000000000000024 = *(uint *)(in_stack_00000058 + 0xe8);
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar28 + 0x18) <= uVar29 >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//         uStack000000000000001c = *(uint *)(lVar28 + (ulong)(uVar29 >> 0x18) * 4 + 0x20);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = uStack000000000000004c >> 0x10 & 0xff;
		//         if (*(uint *)(lVar18 + 0x18) <= uVar5) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar28 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = uVar25 >> 8 & 0xff;
		//         if (*(uint *)(lVar28 + 0x18) <= uVar6) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar19 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar19 + 0x18) <= (uStack0000000000000050 & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         uVar2 = *(uint *)(lVar17 + (ulong)uVar2 * 4 + 0x20) ^ uStack0000000000000044;
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x34) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         uStack0000000000000044 = *(uint *)(in_stack_00000058 + 0xec);
		//         uVar29 = *(uint *)(lVar13 + (ulong)uVar21 * 4 + 0x20) ^
		//                  *(uint *)(lVar12 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar14 + (ulong)uVar3 * 4 + 0x20) ^
		//                  *(uint *)(lVar15 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//                  *(uint *)(in_stack_00000058 + 0xe0);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar17 + 0x18) <= uVar29 >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         uVar21 = uVar2 ^ uStack000000000000003c ^ uStack0000000000000034 ^
		//                  *(uint *)(in_stack_00000058 + 0xe4);
		//         if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = uVar21 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar12 + 0x18) <= uVar3) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         uVar2 = uStack000000000000002c ^
		//                 *(uint *)(lVar16 + (ulong)(uStack0000000000000050 >> 0x18) * 4 + 0x20) ^
		//                 *(uint *)(lVar26 + (ulong)uVar4 * 4 + 0x20) ^
		//                 *(uint *)(lVar23 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^ uStack0000000000000024;
		//         if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar25 = uVar2 >> 8 & 0xff;
		//         if (*(uint *)(lVar13 + 0x18) <= uVar25) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         uVar4 = *(uint *)(lVar18 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000001c ^
		//                 *(uint *)(lVar28 + (ulong)uVar6 * 4 + 0x20) ^
		//                 *(uint *)(lVar19 + (ulong)(uStack0000000000000050 & 0xff) * 4 + 0x20) ^
		//                 uStack0000000000000044;
		//         if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar14 + 0x18) <= (uVar4 & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         uStack0000000000000044 = *(uint *)(lVar14 + (ulong)(uVar4 & 0xff) * 4 + 0x20);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x35) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar14 + 0x18) <= uVar21 >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         uStack000000000000003c = *(uint *)(lVar14 + (ulong)(uVar21 >> 0x18) * 4 + 0x20);
		//         if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = uVar2 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar15 + 0x18) <= uVar5) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = uVar4 >> 8 & 0xff;
		//         if (*(uint *)(lVar14 + 0x18) <= uVar6) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         uStack0000000000000034 = *(uint *)(lVar14 + (ulong)uVar6 * 4 + 0x20);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar16 + 0x18) <= (uVar29 & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         uStack000000000000002c = *(uint *)(lVar16 + (ulong)(uVar29 & 0xff) * 4 + 0x20);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x36) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar14 + 0x18) <= uVar2 >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = uVar4 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar16 + 0x18) <= uVar6) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = uVar29 >> 8 & 0xff;
		//         if (*(uint *)(lVar23 + 0x18) <= uVar7) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         uStack0000000000000024 = *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20);
		//         if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar26 + 0x18) <= (uVar21 & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         uStack000000000000001c = *(uint *)(lVar26 + (ulong)(uVar21 & 0xff) * 4 + 0x20);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x37) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar23 + 0x18) <= uVar4 >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = uVar29 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar26 + 0x18) <= uVar7) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar21 = uVar21 >> 8 & 0xff;
		//         if (*(uint *)(lVar28 + 0x18) <= uVar21) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar18 + 0x18) <= (uVar2 & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         uStack000000000000004c =
		//              *(uint *)(lVar12 + (ulong)uVar3 * 4 + 0x20) ^
		//              *(uint *)(lVar17 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar13 + (ulong)uVar25 * 4 + 0x20) ^ uStack0000000000000044 ^
		//              *(uint *)(in_stack_00000058 + 0xf0);
		//         uVar25 = *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000003c ^
		//                  uStack0000000000000034 ^ uStack000000000000002c ^
		//                  *(uint *)(in_stack_00000058 + 0xf4);
		//         uStack0000000000000050 =
		//              *(uint *)(lVar16 + (ulong)uVar6 * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^ uStack0000000000000024 ^
		//              uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0xf8);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x38) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar12 = 0x38;
		//         uVar29 = *(uint *)(lVar26 + (ulong)uVar7 * 4 + 0x20) ^
		//                  *(uint *)(lVar23 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar28 + (ulong)uVar21 * 4 + 0x20) ^
		//                  *(uint *)(lVar18 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//                  *(uint *)(in_stack_00000058 + 0xfc);
		//       }
		//     }
		//     puVar9 = PTR_DAT_0143e410;
		//     lVar13 = *(long *)PTR_DAT_0143e410;
		//     if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar13 = *(long *)puVar9;
		//     }
		//     lVar13 = *(long *)(*(long *)(lVar13 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= uStack000000000000004c >> 0x18) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     uVar21 = (uint)lVar12;
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar12 = in_stack_00000058 + lVar12 * 4;
		//     puVar20 = (undefined4 *)(lVar12 + 0x20);
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(in_stack_00000008 + 0x18) == 0) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x20) =
		//          *(byte *)(lVar13 + (ulong)(uStack000000000000004c >> 0x18) + 0x20) ^
		//          (byte)((uint)*puVar20 >> 0x18);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar25 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 2) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x21) =
		//          (byte)*(undefined2 *)(lVar12 + 0x22) ^ *(byte *)(lVar13 + (ulong)uVar3 + 0x20);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uStack0000000000000050 >> 8 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x22) =
		//          *(byte *)(lVar12 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*puVar20 >> 8);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= (uVar29 & 0xff)) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 4) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x23) =
		//          (byte)*puVar20 ^ *(byte *)(lVar12 + (ulong)(uVar29 & 0xff) + 0x20);
		//     uVar3 = uVar21 | 1;
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= uVar25 >> 0x18) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar13 = in_stack_00000058 + (ulong)uVar3 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 5) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x24) =
		//          *(byte *)(lVar13 + 0x23) ^ *(byte *)(lVar12 + (ulong)(uVar25 >> 0x18) + 0x20);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uStack0000000000000050 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar2) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 6) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x25) =
		//          (byte)*(undefined2 *)(lVar13 + 0x22) ^ *(byte *)(lVar12 + (ulong)uVar2 + 0x20);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar29 >> 8 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar2) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 7) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x26) =
		//          *(byte *)(lVar12 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar13 + 0x20) >> 8)
		//     ;
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 8) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x27) =
		//          (byte)*(undefined4 *)(lVar13 + 0x20) ^
		//          *(byte *)(lVar12 + (ulong)(uStack000000000000004c & 0xff) + 0x20);
		//     uVar3 = uVar3 + 1;
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar13 = in_stack_00000058 + (ulong)uVar3 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 9) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x28) =
		//          *(byte *)(lVar13 + 0x23) ^
		//          *(byte *)(lVar12 + (ulong)(uStack0000000000000050 >> 0x18) + 0x20);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar29 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar2) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 10) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x29) =
		//          (byte)*(undefined2 *)(lVar13 + 0x22) ^ *(byte *)(lVar12 + (ulong)uVar2 + 0x20);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uStack000000000000004c >> 8 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar2) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xb) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2a) =
		//          *(byte *)(lVar12 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar13 + 0x20) >> 8)
		//     ;
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= (uVar25 & 0xff)) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xc) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2b) =
		//          (byte)*(undefined4 *)(lVar13 + 0x20) ^ *(byte *)(lVar12 + (ulong)(uVar25 & 0xff) + 0x20);
		//     uVar21 = uVar21 | 3;
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= uVar29 >> 0x18) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar13 = in_stack_00000058 + (ulong)uVar21 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xd) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2c) =
		//          *(byte *)(lVar13 + 0x23) ^ *(byte *)(lVar12 + (ulong)(uVar29 >> 0x18) + 0x20);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar29 = uStack000000000000004c >> 0x10 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar29) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xe) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2d) =
		//          (byte)*(undefined2 *)(lVar13 + 0x22) ^ *(byte *)(lVar12 + (ulong)uVar29 + 0x20);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar29 = uVar25 >> 8 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar29) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xf) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2e) =
		//          *(byte *)(lVar12 + (ulong)uVar29 + 0x20) ^
		//          (byte)((uint)*(undefined4 *)(lVar13 + 0x20) >> 8);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((uStack0000000000000050 & 0xff) < *(uint *)(lVar12 + 0x18)) {
		//       if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       if (0xf < *(uint *)(in_stack_00000008 + 0x18)) {
		//         *(byte *)(in_stack_00000008 + 0x2f) =
		//              (byte)*(undefined4 *)(lVar13 + 0x20) ^
		//              *(byte *)(lVar12 + (ulong)(uStack0000000000000050 & 0xff) + 0x20);
		//         return;
		//       }
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar11,0,0);
		// }
	}

	// RVA: 0x756F4C
	public void RejectConnectionRequest(string requestingEndpointId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$RejectConnectionRequest @ 0x756F4C
		// // public void RejectConnectionRequest(string requestingEndpointId) { }
		//
		// void FUN_00756f4c(long param_1)
		//
		// {
		//   int *piVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   uint uVar7;
		//   uint uVar8;
		//   undefined *puVar9;
		//   undefined *puVar10;
		//   undefined8 uVar11;
		//   long in_x9;
		//   long lVar12;
		//   long lVar13;
		//   long lVar14;
		//   long lVar15;
		//   long lVar16;
		//   long lVar17;
		//   long lVar18;
		//   long lVar19;
		//   undefined4 *puVar20;
		//   long unaff_x20;
		//   uint uVar21;
		//   ulong uVar22;
		//   uint unaff_w22;
		//   long *unaff_x23;
		//   long lVar23;
		//   long lVar24;
		//   uint unaff_w24;
		//   uint unaff_w25;
		//   uint uVar25;
		//   long lVar26;
		//   long lVar27;
		//   ulong unaff_x26;
		//   long lVar28;
		//   uint unaff_w27;
		//   uint uVar29;
		//   uint unaff_w28;
		//   long in_stack_00000008;
		//   uint uStack0000000000000014;
		//   uint uStack000000000000001c;
		//   uint uStack0000000000000024;
		//   uint uStack000000000000002c;
		//   uint uStack0000000000000034;
		//   uint uStack000000000000003c;
		//   uint uStack0000000000000040;
		//   uint uStack0000000000000044;
		//   uint uStack0000000000000048;
		//   uint uStack000000000000004c;
		//   uint uStack0000000000000050;
		//   long in_stack_00000058;
		//
		//   puVar9 = PTR_DAT_0143e410;
		//   lVar12 = *(long *)(*(long *)(param_1 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(in_x9 + 0x20);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar29 = unaff_w28 >> 8 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar29) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= (unaff_w22 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 0x18) < 10) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(unaff_x20 + 0x44);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar22 = unaff_x26 >> 0x18 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= (uint)uVar22) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar14 + uVar22 * 4 + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar25 = unaff_w28 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar25) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar21 = unaff_w22 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar14 + (ulong)uVar21 * 4 + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (unaff_w24 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar16 + (ulong)(unaff_w24 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(unaff_x20 + 0x18) < 0xb) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= unaff_w28 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar21 = unaff_w22 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = unaff_w24 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar3) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = (uint)unaff_x26 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar2) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 0x18) < 0xc) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000044 =
		//        unaff_w25 ^ uStack000000000000004c ^ uStack0000000000000048 ^ unaff_w27 ^
		//        uStack0000000000000044;
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar26 + 0x18) <= uStack0000000000000044 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar29 = uStack000000000000003c ^ uStack0000000000000040 ^
		//            *(uint *)(lVar12 + (ulong)uVar29 * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)(unaff_w22 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar4) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar25 = *(uint *)(lVar15 + (ulong)uVar25 * 4 + 0x20) ^ uStack000000000000002c ^
		//            uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(unaff_x20 + 0x48);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar25 >> 8 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar21 = *(uint *)(lVar16 + (ulong)uVar21 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(unaff_w28 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar3 * 4 + 0x20) ^ *(uint *)(lVar23 + (ulong)uVar2 * 4 + 0x20)
		//            ^ *(uint *)(unaff_x20 + 0x4c);
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= (uVar21 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xd) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= uVar29 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar25 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar3) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar15 + (ulong)uVar3 * 4 + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar21 >> 8 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar3) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uStack0000000000000044 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xe) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x54);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar25 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar17 + (ulong)(uVar25 >> 0x18) * 4 + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar21 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar2) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uStack0000000000000044 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar17 + (ulong)uVar6 * 4 + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar18 + (ulong)(uVar29 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xf) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar21 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uStack0000000000000044 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= (uVar25 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x10) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar4 = *(uint *)(lVar28 + (ulong)uVar4 * 4 + 0x20) ^
		//           *(uint *)(lVar26 + (ulong)(uStack0000000000000044 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar12 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar13 + (ulong)(uVar21 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x50);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= uVar4 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar29 = uStack000000000000003c ^ *(uint *)(lVar14 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)(uStack0000000000000044 & 0xff) * 4 + 0x20) ^
		//            uStack0000000000000034;
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar3) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar2 = *(uint *)(lVar23 + (ulong)uVar2 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x58);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar25 = *(uint *)(lVar18 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar21 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x5c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar25 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x11) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar29 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar21 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar16 + (ulong)uVar21 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar21 = uVar25 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x12) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 100);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar2 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar23 + (ulong)(uVar2 >> 0x18) * 4 + 0x20);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar25 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar26 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar28 + (ulong)(uVar29 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x13) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar25 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x14) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar3 = *(uint *)(lVar12 + (ulong)uVar3 * 4 + 0x20) ^
		//           *(uint *)(lVar27 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar13 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x60);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar3 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar29 = uStack000000000000003c ^ *(uint *)(lVar15 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar21 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar21 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar4 = *(uint *)(lVar26 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x68);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar25 = *(uint *)(lVar28 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)(uVar25 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x6c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar25 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x15) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar29 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar2) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar16 + (ulong)uVar2 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar25 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar2) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x16) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x74);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar4 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar23 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar25 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar26 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar28 + (ulong)(uVar29 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x17) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar25 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar21 = *(uint *)(lVar12 + (ulong)uVar21 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x70);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= uVar21 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar29 = uStack000000000000003c ^ *(uint *)(lVar15 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar3) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar2 = *(uint *)(lVar26 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x78);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar25 = *(uint *)(lVar28 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)(uVar25 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x7c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar25 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x19) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar29 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar4) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar16 + (ulong)uVar4 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar25 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar4) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar21 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1a) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x84);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar2 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar23 + (ulong)(uVar2 >> 0x18) * 4 + 0x20);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar25 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar26 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar21 >> 8 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar28 + (ulong)(uVar29 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1b) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar25 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar21 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1c) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar3 = *(uint *)(lVar12 + (ulong)uVar3 * 4 + 0x20) ^
		//           *(uint *)(lVar27 + (ulong)(uVar21 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar13 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x80);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar3 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar29 = uStack000000000000003c ^ *(uint *)(lVar15 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar4 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar21 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar21 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar4 = *(uint *)(lVar26 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x88);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar25 = *(uint *)(lVar28 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)(uVar25 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x8c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar25 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1d) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar29 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar2) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar16 + (ulong)uVar2 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar25 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar2) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1e) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x94);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar4 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar23 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar25 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar26 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar28 + (ulong)(uVar29 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1f) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= uVar25 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x20) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar21 = *(uint *)(lVar12 + (ulong)uVar21 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x90);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= uVar21 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar29 = uStack000000000000003c ^ *(uint *)(lVar15 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar3) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar2 = *(uint *)(lVar26 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x98);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar25 = *(uint *)(lVar28 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)(uVar25 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x9c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar25 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x21) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar29 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000003c = *(uint *)(lVar15 + (ulong)(uVar29 >> 0x18) * 4 + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar4) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar25 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000034 = *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= (uVar21 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000002c = *(uint *)(lVar17 + (ulong)(uVar21 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x22) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar2 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar25 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack0000000000000024 = *(uint *)(lVar17 + (ulong)uVar6 * 4 + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar21 >> 8 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar6) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x23) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack000000000000001c = *(uint *)(in_stack_00000058 + 0xa8);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar26 + 0x18) <= uVar25 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000014 = *(uint *)(lVar26 + (ulong)(uVar25 >> 0x18) * 4 + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar21 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar7) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar26 + 0x18) <= uVar8) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x24) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar25 = *(uint *)(lVar12 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)(uVar21 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa0);
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar12 + 0x18) <= uVar25 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar21 = *(uint *)(lVar16 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000003c ^
		//            uStack0000000000000034 ^ uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xa4);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar21 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar29 = uStack0000000000000024 ^ *(uint *)(lVar15 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^ uStack000000000000001c;
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar4) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uVar2 = *(uint *)(lVar28 + (ulong)uVar7 * 4 + 0x20) ^ uStack0000000000000014 ^
		//           *(uint *)(lVar26 + (ulong)uVar8 * 4 + 0x20) ^
		//           *(uint *)(lVar18 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xac)
		//   ;
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uStack000000000000003c = *(uint *)(lVar15 + (ulong)(uVar2 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x25) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar21 >> 0x18) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack0000000000000034 = *(uint *)(lVar16 + (ulong)uVar5 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar5) {
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar25 & 0xff) < *(uint *)(lVar16 + 0x18)) {
		//     uStack000000000000002c = *(uint *)(lVar16 + (ulong)(uVar25 & 0xff) * 4 + 0x20);
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x26) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar16 + 0x18) <= uVar29 >> 0x18) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uStack0000000000000024 = *(uint *)(lVar16 + (ulong)(uVar29 >> 0x18) * 4 + 0x20);
		//     if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar2 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar23 + 0x18) <= uVar6) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar25 >> 8 & 0xff;
		//     if (*(uint *)(lVar16 + 0x18) <= uVar7) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     uStack000000000000001c = *(uint *)(lVar16 + (ulong)uVar7 * 4 + 0x20);
		//     if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar26 + 0x18) <= (uVar21 & 0xff)) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x27) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xb8);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar16 + 0x18) <= uVar2 >> 0x18) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar25 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar28 + 0x18) <= uVar7) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uVar21 >> 8 & 0xff;
		//     if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar19 + 0x18) <= (uVar29 & 0xff)) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x28) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     uStack000000000000004c =
		//          *(uint *)(lVar13 + (ulong)uVar3 * 4 + 0x20) ^
		//          *(uint *)(lVar12 + (ulong)(uVar25 >> 0x18) * 4 + 0x20) ^
		//          *(uint *)(lVar14 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000003c ^
		//          *(uint *)(in_stack_00000058 + 0xb0);
		//     uVar25 = uStack0000000000000034 ^ *(uint *)(lVar15 + (ulong)(uVar21 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar17 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000002c ^
		//              *(uint *)(in_stack_00000058 + 0xb4);
		//     uVar21 = *(uint *)(lVar23 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000024 ^
		//              uStack000000000000001c ^ *(uint *)(lVar26 + (ulong)(uVar21 & 0xff) * 4 + 0x20) ^
		//              uStack0000000000000014;
		//     uVar29 = *(uint *)(lVar28 + (ulong)uVar7 * 4 + 0x20) ^
		//              *(uint *)(lVar16 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//              *(uint *)(lVar19 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xbc);
		//     if (*(int *)(_uStack0000000000000050 + 100) < 0xb) {
		//       lVar12 = 0x28;
		//       uStack0000000000000050 = uVar21;
		//     }
		//     else {
		//       lVar12 = *(long *)PTR_DAT_0143e410;
		//       if (((*(byte *)(lVar12 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar12 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar12 = *(long *)puVar9;
		//       }
		//       puVar10 = PTR_DAT_0143e410;
		//       lVar12 = *(long *)(*(long *)(lVar12 + 0xb8) + 0x18);
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar12 + 0x18) <= uStack000000000000004c >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar25 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uVar21 >> 8 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar15 + 0x18) <= (uVar29 & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x29) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x18);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= uVar25 >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       uStack000000000000003c = *(uint *)(lVar16 + (ulong)(uVar25 >> 0x18) * 4 + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uVar21 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar4) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar29 >> 8 & 0xff;
		//       if (*(uint *)(lVar16 + 0x18) <= uVar5) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       uStack0000000000000034 = *(uint *)(lVar16 + (ulong)uVar5 * 4 + 0x20);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar23 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       uStack000000000000002c = *(uint *)(lVar23 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20)
		//       ;
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2a) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x18);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= uVar21 >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar29 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar23 + 0x18) <= uVar5) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar26 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       uStack0000000000000024 = *(uint *)(lVar23 + (ulong)uVar5 * 4 + 0x20);
		//       if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uStack000000000000004c >> 8 & 0xff;
		//       if (*(uint *)(lVar26 + 0x18) <= uVar5) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar23 + 0x18) <= (uVar25 & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2b) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x18);
		//       uStack000000000000001c = *(uint *)(in_stack_00000058 + 200);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar28 + 0x18) <= uVar29 >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       uStack0000000000000014 = *(uint *)(lVar28 + (ulong)(uVar29 >> 0x18) * 4 + 0x20);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uStack000000000000004c >> 0x10 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar6) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar25 >> 8 & 0xff;
		//       if (*(uint *)(lVar28 + 0x18) <= uVar7) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar19 + 0x18) <= (uVar21 & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2c) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uVar29 = *(uint *)(lVar13 + (ulong)uVar3 * 4 + 0x20) ^
		//                *(uint *)(lVar12 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar14 + (ulong)uVar2 * 4 + 0x20) ^
		//                *(uint *)(lVar15 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xc0);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar24 + 0x18) <= uVar29 >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uVar3 = *(uint *)(lVar17 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000003c ^
		//               uStack0000000000000034 ^ uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xc4);
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uVar3 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar12 + 0x18) <= uVar2) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uVar4 = uStack0000000000000024 ^ *(uint *)(lVar16 + (ulong)(uVar21 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar26 + (ulong)uVar5 * 4 + 0x20) ^
		//               *(uint *)(lVar23 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^ uStack000000000000001c;
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar25 = uVar4 >> 8 & 0xff;
		//       if (*(uint *)(lVar13 + 0x18) <= uVar25) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       uVar21 = *(uint *)(lVar18 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000014 ^
		//                *(uint *)(lVar28 + (ulong)uVar7 * 4 + 0x20) ^
		//                *(uint *)(lVar19 + (ulong)(uVar21 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xcc);
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= (uVar21 & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       uStack000000000000003c = *(uint *)(lVar14 + (ulong)(uVar21 & 0xff) * 4 + 0x20);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2d) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= uVar3 >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar4 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar5) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uStack0000000000000034 = *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar21 >> 8 & 0xff;
		//       if (*(uint *)(lVar16 + 0x18) <= uVar5) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar15 + 0x18) <= (uVar29 & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       uStack000000000000002c = *(uint *)(lVar15 + (ulong)(uVar29 & 0xff) * 4 + 0x20);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2e) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar15 + 0x18) <= uVar4 >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uStack0000000000000024 = *(uint *)(lVar15 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar21 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar6) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar29 >> 8 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar7) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uStack000000000000001c = *(uint *)(lVar15 + (ulong)uVar7 * 4 + 0x20);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar23 + 0x18) <= (uVar3 & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2f) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xd8);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar15 + 0x18) <= uVar21 >> 0x18) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar29 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar26 + 0x18) <= uVar7) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar3 >> 8 & 0xff;
		//       if (*(uint *)(lVar28 + 0x18) <= uVar8) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar18 + 0x18) <= (uVar4 & 0xff)) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x30) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       uStack000000000000004c =
		//            *(uint *)(lVar12 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)uVar25 * 4 + 0x20) ^ uStack000000000000003c ^
		//            *(uint *)(in_stack_00000058 + 0xd0);
		//       piVar1 = (int *)(_uStack0000000000000050 + 100);
		//       uVar25 = uStack0000000000000034 ^ *(uint *)(lVar14 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar16 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000002c ^
		//                *(uint *)(in_stack_00000058 + 0xd4);
		//       uStack0000000000000050 =
		//            *(uint *)(lVar17 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000024 ^
		//            uStack000000000000001c ^ *(uint *)(lVar23 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//            uStack0000000000000014;
		//       uVar29 = *(uint *)(lVar26 + (ulong)uVar7 * 4 + 0x20) ^
		//                *(uint *)(lVar15 + (ulong)(uVar21 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar28 + (ulong)uVar8 * 4 + 0x20) ^
		//                *(uint *)(lVar18 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xdc);
		//       if (*piVar1 < 0xd) {
		//         lVar12 = 0x30;
		//       }
		//       else {
		//         lVar12 = *(long *)PTR_DAT_0143e410;
		//         if (((*(byte *)(lVar12 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar12 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar12 = *(long *)puVar10;
		//         }
		//         lVar12 = *(long *)(*(long *)(lVar12 + 0xb8) + 0x18);
		//         if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar12 + 0x18) <= uStack000000000000004c >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//         if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar21 = uVar25 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar13 + 0x18) <= uVar21) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar14 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//         if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = uStack0000000000000050 >> 8 & 0xff;
		//         if (*(uint *)(lVar14 + 0x18) <= uVar3) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar15 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//         if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar15 + 0x18) <= (uVar29 & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x31) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar16 + 0x18) <= uVar25 >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar17 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = uStack0000000000000050 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar17 + 0x18) <= uVar2) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar23 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = uVar29 >> 8 & 0xff;
		//         if (*(uint *)(lVar23 + 0x18) <= uVar4) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar26 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//         uStack000000000000003c = *(uint *)(lVar23 + (ulong)uVar4 * 4 + 0x20);
		//         if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar26 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         uStack0000000000000034 =
		//              *(uint *)(lVar26 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x32) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar23 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar23 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar26 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//         if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = uVar29 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar26 + 0x18) <= uVar4) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar28 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//         uStack000000000000002c = *(uint *)(lVar26 + (ulong)uVar4 * 4 + 0x20);
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = uStack000000000000004c >> 8 & 0xff;
		//         if (*(uint *)(lVar28 + 0x18) <= uVar4) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar26 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//         if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar26 + 0x18) <= (uVar25 & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x33) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//         uStack0000000000000024 = *(uint *)(in_stack_00000058 + 0xe8);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar18 + 0x18) <= uVar29 >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar19 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//         uStack000000000000001c = *(uint *)(lVar18 + (ulong)(uVar29 >> 0x18) * 4 + 0x20);
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = uStack000000000000004c >> 0x10 & 0xff;
		//         if (*(uint *)(lVar19 + 0x18) <= uVar5) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = uVar25 >> 8 & 0xff;
		//         if (*(uint *)(lVar18 + 0x18) <= uVar6) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar24 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//         if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar24 + 0x18) <= (uStack0000000000000050 & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x34) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         uVar29 = *(uint *)(lVar13 + (ulong)uVar21 * 4 + 0x20) ^
		//                  *(uint *)(lVar12 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar14 + (ulong)uVar3 * 4 + 0x20) ^
		//                  *(uint *)(lVar15 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//                  *(uint *)(in_stack_00000058 + 0xe0);
		//         if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar27 + 0x18) <= uVar29 >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         uVar21 = *(uint *)(lVar17 + (ulong)uVar2 * 4 + 0x20) ^
		//                  *(uint *)(lVar16 + (ulong)(uVar25 >> 0x18) * 4 + 0x20) ^ uStack000000000000003c ^
		//                  uStack0000000000000034 ^ *(uint *)(in_stack_00000058 + 0xe4);
		//         if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = uVar21 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar12 + 0x18) <= uVar3) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         uVar2 = uStack000000000000002c ^
		//                 *(uint *)(lVar23 + (ulong)(uStack0000000000000050 >> 0x18) * 4 + 0x20) ^
		//                 *(uint *)(lVar28 + (ulong)uVar4 * 4 + 0x20) ^
		//                 *(uint *)(lVar26 + (ulong)(uVar25 & 0xff) * 4 + 0x20) ^ uStack0000000000000024;
		//         if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar25 = uVar2 >> 8 & 0xff;
		//         if (*(uint *)(lVar13 + 0x18) <= uVar25) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         uVar4 = *(uint *)(lVar19 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000001c ^
		//                 *(uint *)(lVar18 + (ulong)uVar6 * 4 + 0x20) ^
		//                 *(uint *)(lVar24 + (ulong)(uStack0000000000000050 & 0xff) * 4 + 0x20) ^
		//                 *(uint *)(in_stack_00000058 + 0xec);
		//         if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar14 + 0x18) <= (uVar4 & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x35) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar15 + 0x18) <= uVar21 >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         uStack000000000000003c = *(uint *)(lVar15 + (ulong)(uVar21 >> 0x18) * 4 + 0x20);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = uVar2 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar16 + 0x18) <= uVar5) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = uVar4 >> 8 & 0xff;
		//         if (*(uint *)(lVar15 + 0x18) <= uVar6) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         uStack0000000000000034 = *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar17 + 0x18) <= (uVar29 & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         uStack000000000000002c = *(uint *)(lVar17 + (ulong)(uVar29 & 0xff) * 4 + 0x20);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x36) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar15 + 0x18) <= uVar2 >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = uVar4 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar17 + 0x18) <= uVar6) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = uVar29 >> 8 & 0xff;
		//         if (*(uint *)(lVar23 + 0x18) <= uVar7) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         uStack0000000000000024 = *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20);
		//         if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar26 + 0x18) <= (uVar21 & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         uStack000000000000001c = *(uint *)(lVar26 + (ulong)(uVar21 & 0xff) * 4 + 0x20);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x37) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar23 + 0x18) <= uVar4 >> 0x18) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = uVar29 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar26 + 0x18) <= uVar7) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar21 = uVar21 >> 8 & 0xff;
		//         if (*(uint *)(lVar28 + 0x18) <= uVar21) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar18 + 0x18) <= (uVar2 & 0xff)) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         uStack000000000000004c =
		//              *(uint *)(lVar12 + (ulong)uVar3 * 4 + 0x20) ^
		//              *(uint *)(lVar27 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar13 + (ulong)uVar25 * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xf0);
		//         uVar25 = *(uint *)(lVar16 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000003c ^
		//                  uStack0000000000000034 ^ uStack000000000000002c ^
		//                  *(uint *)(in_stack_00000058 + 0xf4);
		//         uStack0000000000000050 =
		//              *(uint *)(lVar17 + (ulong)uVar6 * 4 + 0x20) ^
		//              *(uint *)(lVar15 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^ uStack0000000000000024 ^
		//              uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0xf8);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x38) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         lVar12 = 0x38;
		//         uVar29 = *(uint *)(lVar26 + (ulong)uVar7 * 4 + 0x20) ^
		//                  *(uint *)(lVar23 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar28 + (ulong)uVar21 * 4 + 0x20) ^
		//                  *(uint *)(lVar18 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//                  *(uint *)(in_stack_00000058 + 0xfc);
		//       }
		//     }
		//     puVar9 = PTR_DAT_0143e410;
		//     lVar13 = *(long *)PTR_DAT_0143e410;
		//     if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar13 = *(long *)puVar9;
		//     }
		//     lVar13 = *(long *)(*(long *)(lVar13 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= uStack000000000000004c >> 0x18) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     uVar21 = (uint)lVar12;
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar12 = in_stack_00000058 + lVar12 * 4;
		//     puVar20 = (undefined4 *)(lVar12 + 0x20);
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(in_stack_00000008 + 0x18) == 0) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x20) =
		//          *(byte *)(lVar13 + (ulong)(uStack000000000000004c >> 0x18) + 0x20) ^
		//          (byte)((uint)*puVar20 >> 0x18);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar25 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 2) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x21) =
		//          (byte)*(undefined2 *)(lVar12 + 0x22) ^ *(byte *)(lVar13 + (ulong)uVar3 + 0x20);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uStack0000000000000050 >> 8 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x22) =
		//          *(byte *)(lVar12 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*puVar20 >> 8);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= (uVar29 & 0xff)) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 4) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x23) =
		//          (byte)*puVar20 ^ *(byte *)(lVar12 + (ulong)(uVar29 & 0xff) + 0x20);
		//     uVar3 = uVar21 | 1;
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= uVar25 >> 0x18) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar13 = in_stack_00000058 + (ulong)uVar3 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 5) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x24) =
		//          *(byte *)(lVar13 + 0x23) ^ *(byte *)(lVar12 + (ulong)(uVar25 >> 0x18) + 0x20);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uStack0000000000000050 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar2) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 6) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x25) =
		//          (byte)*(undefined2 *)(lVar13 + 0x22) ^ *(byte *)(lVar12 + (ulong)uVar2 + 0x20);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar29 >> 8 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar2) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 7) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x26) =
		//          *(byte *)(lVar12 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar13 + 0x20) >> 8)
		//     ;
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 8) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x27) =
		//          (byte)*(undefined4 *)(lVar13 + 0x20) ^
		//          *(byte *)(lVar12 + (ulong)(uStack000000000000004c & 0xff) + 0x20);
		//     uVar3 = uVar3 + 1;
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar13 = in_stack_00000058 + (ulong)uVar3 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 9) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x28) =
		//          *(byte *)(lVar13 + 0x23) ^
		//          *(byte *)(lVar12 + (ulong)(uStack0000000000000050 >> 0x18) + 0x20);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar29 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar2) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 10) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x29) =
		//          (byte)*(undefined2 *)(lVar13 + 0x22) ^ *(byte *)(lVar12 + (ulong)uVar2 + 0x20);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uStack000000000000004c >> 8 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar2) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xb) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2a) =
		//          *(byte *)(lVar12 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar13 + 0x20) >> 8)
		//     ;
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= (uVar25 & 0xff)) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xc) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2b) =
		//          (byte)*(undefined4 *)(lVar13 + 0x20) ^ *(byte *)(lVar12 + (ulong)(uVar25 & 0xff) + 0x20);
		//     uVar21 = uVar21 | 3;
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= uVar29 >> 0x18) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     lVar13 = in_stack_00000058 + (ulong)uVar21 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xd) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2c) =
		//          *(byte *)(lVar13 + 0x23) ^ *(byte *)(lVar12 + (ulong)(uVar29 >> 0x18) + 0x20);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar29 = uStack000000000000004c >> 0x10 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar29) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xe) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2d) =
		//          (byte)*(undefined2 *)(lVar13 + 0x22) ^ *(byte *)(lVar12 + (ulong)uVar29 + 0x20);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar29 = uVar25 >> 8 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar29) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xf) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2e) =
		//          *(byte *)(lVar12 + (ulong)uVar29 + 0x20) ^
		//          (byte)((uint)*(undefined4 *)(lVar13 + 0x20) >> 8);
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((uStack0000000000000050 & 0xff) < *(uint *)(lVar12 + 0x18)) {
		//       if (*(uint *)(in_stack_00000058 + 0x18) <= uVar21) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       if (0xf < *(uint *)(in_stack_00000008 + 0x18)) {
		//         *(byte *)(in_stack_00000008 + 0x2f) =
		//              (byte)*(undefined4 *)(lVar13 + 0x20) ^
		//              *(byte *)(lVar12 + (ulong)(uStack0000000000000050 & 0xff) + 0x20);
		//         return;
		//       }
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar11,0,0);
		//   }
		//   uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar11,0,0);
		// }
	}

	// RVA: 0x7570D8
	public void DisconnectFromEndpoint(string remoteEndpointId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$DisconnectFromEndpoint @ 0x7570D8
		// // public void DisconnectFromEndpoint(string remoteEndpointId) { }
		//
		// void FUN_007570d8(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x7571BC
	public void StopAllConnections() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$StopAllConnections @ 0x7571BC
		// // public void StopAllConnections() { }
		//
		// void FUN_007571bc(void)
		//
		// {
		//   int *piVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   uint uVar7;
		//   uint uVar8;
		//   uint uVar9;
		//   uint uVar10;
		//   undefined *puVar11;
		//   undefined *puVar12;
		//   undefined8 uVar13;
		//   long unaff_x19;
		//   long lVar14;
		//   long lVar15;
		//   long lVar16;
		//   long lVar17;
		//   long lVar18;
		//   long lVar19;
		//   long lVar20;
		//   long lVar21;
		//   long lVar22;
		//   long lVar23;
		//   long lVar24;
		//   undefined4 *puVar25;
		//   long unaff_x20;
		//   uint unaff_w21;
		//   uint uVar26;
		//   long lVar27;
		//   long *unaff_x23;
		//   long lVar28;
		//   long lVar29;
		//   uint unaff_w24;
		//   uint unaff_w25;
		//   uint uVar30;
		//   long lVar31;
		//   long lVar32;
		//   uint unaff_w26;
		//   long lVar33;
		//   uint unaff_w27;
		//   uint uVar34;
		//   uint unaff_w28;
		//   long in_stack_00000008;
		//   uint uStack0000000000000014;
		//   undefined8 in_stack_00000018;
		//   uint uStack0000000000000020;
		//   uint uStack0000000000000024;
		//   uint uStack0000000000000028;
		//   uint uStack000000000000002c;
		//   uint uStack0000000000000030;
		//   uint uStack0000000000000034;
		//   uint uStack0000000000000038;
		//   uint uStack000000000000003c;
		//   uint uStack0000000000000040;
		//   uint uStack0000000000000044;
		//   uint uStack0000000000000048;
		//   uint uStack000000000000004c;
		//   uint uStack0000000000000050;
		//   long in_stack_00000058;
		//
		//   puVar11 = PTR_DAT_0143e410;
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar30 = unaff_w24 >> 8 & 0xff;
		//   if (*(uint *)(unaff_x19 + 0x18) <= uVar30) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (unaff_w26 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 0x18) < 0xc) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000044 =
		//        unaff_w25 ^ uStack000000000000004c ^ uStack0000000000000048 ^ unaff_w27 ^
		//        uStack0000000000000044;
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar31 + 0x18) <= uStack0000000000000044 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000034 =
		//        uStack000000000000003c ^ uStack0000000000000040 ^ uStack0000000000000038 ^
		//        uStack0000000000000030 ^ uStack0000000000000034;
		//   if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar34 = uStack0000000000000034 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar33 + 0x18) <= uVar34) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack0000000000000020 =
		//        uStack0000000000000028 ^ uStack000000000000002c ^ uStack0000000000000024 ^
		//        in_stack_00000018._4_4_ ^ uStack0000000000000020;
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar26 = uStack0000000000000020 >> 8 & 0xff;
		//   if (*(uint *)(lVar27 + 0x18) <= uVar26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar30 = unaff_w21 ^ unaff_w28 ^ *(uint *)(unaff_x19 + (ulong)uVar30 * 4 + 0x20) ^
		//            *(uint *)(lVar28 + (ulong)(unaff_w26 & 0xff) * 4 + 0x20) ^ *(uint *)(unaff_x20 + 0x4c);
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar30 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xd) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= uStack0000000000000034 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uStack0000000000000020 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar30 >> 8 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= (uStack0000000000000044 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xe) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= uStack0000000000000020 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar30 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar4) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uStack0000000000000044 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uStack0000000000000034 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xf) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= uVar30 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uStack0000000000000044 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uStack0000000000000034 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar29 + 0x18) <= (uStack0000000000000020 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar34 = *(uint *)(lVar33 + (ulong)uVar34 * 4 + 0x20) ^
		//            *(uint *)(lVar31 + (ulong)(uStack0000000000000044 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)uVar26 * 4 + 0x20) ^
		//            *(uint *)(lVar28 + (ulong)(uVar30 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x50);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar32 + 0x18) <= uVar34 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar26 = *(uint *)(lVar15 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uStack0000000000000034 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uStack0000000000000044 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x54);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar3 = *(uint *)(lVar19 + (ulong)uVar4 * 4 + 0x20) ^
		//           *(uint *)(lVar18 + (ulong)(uStack0000000000000020 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar20 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar21 + (ulong)(uStack0000000000000034 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x58);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar31 + 0x18) <= uVar4) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar30 = *(uint *)(lVar23 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(uVar30 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar29 + (ulong)(uStack0000000000000020 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x5c);
		//   lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar33 + 0x18) <= (uVar30 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x11) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= uVar26 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar30 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar34 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x12) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar3 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar30 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar34 >> 8 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x13) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= uVar30 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar34 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar10 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x14) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar2 = *(uint *)(lVar28 + (ulong)uVar2 * 4 + 0x20) ^
		//           *(uint *)(lVar32 + (ulong)(uVar34 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar31 + (ulong)uVar4 * 4 + 0x20) ^
		//           *(uint *)(lVar33 + (ulong)(uVar30 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x60);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar29 + 0x18) <= uVar2 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar34 = *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar34 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 100);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar34 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar4) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar26 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x68);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar31 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar30 = *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar30 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)uVar10 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x6c);
		//   lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar33 + 0x18) <= (uVar30 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x15) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= uVar34 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar30 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x16) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar26 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar30 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= (uVar34 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x17) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= uVar30 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar10 = uVar34 >> 8 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar4 = *(uint *)(lVar28 + (ulong)uVar4 * 4 + 0x20) ^
		//           *(uint *)(lVar29 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar31 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar33 + (ulong)(uVar30 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x70);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar32 + 0x18) <= uVar4 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar2 = *(uint *)(lVar14 + (ulong)uVar3 * 4 + 0x20) ^
		//           *(uint *)(lVar27 + (ulong)(uVar34 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20) ^
		//           *(uint *)(lVar16 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0x74)
		//   ;
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar34 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)(uVar34 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x78);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar34 >> 8 & 0xff;
		//   if (*(uint *)(lVar31 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar30 = *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar30 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)uVar10 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x7c);
		//   lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar33 + 0x18) <= (uVar30 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x19) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= uVar2 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar26 = uVar34 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar30 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1a) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar34 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar30 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1b) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= uVar30 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar10 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= (uVar34 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1c) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar3 = *(uint *)(lVar28 + (ulong)uVar3 * 4 + 0x20) ^
		//           *(uint *)(lVar32 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar31 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar33 + (ulong)(uVar30 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x80);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar29 + 0x18) <= uVar3 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar26 = *(uint *)(lVar14 + (ulong)uVar26 * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x84);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar4) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar2 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//           *(uint *)(lVar17 + (ulong)(uVar34 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//           *(uint *)(lVar20 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0x88)
		//   ;
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar31 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar30 = *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar30 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)uVar10 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar34 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x8c);
		//   lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar33 + 0x18) <= (uVar30 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1d) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= uVar26 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar34 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar34) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar30 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1e) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar2 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar30 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1f) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= uVar30 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar10 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x20) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar4 = *(uint *)(lVar28 + (ulong)uVar4 * 4 + 0x20) ^
		//           *(uint *)(lVar29 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar31 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar33 + (ulong)(uVar30 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x90);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar32 + 0x18) <= uVar4 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar34 = *(uint *)(lVar14 + (ulong)uVar34 * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x94);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar34 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar26 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x98);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar31 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar30 = *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar30 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)uVar10 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x9c);
		//   lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar33 + 0x18) <= (uVar30 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x21) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= uVar34 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar30 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x22) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar26 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar30 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= (uVar34 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x23) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= uVar30 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000014 = *(uint *)(lVar21 + (ulong)(uVar30 >> 0x18) * 4 + 0x20);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar10 = uVar34 >> 8 & 0xff;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x24) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar30 = *(uint *)(lVar28 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar32 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar31 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar33 + (ulong)(uVar30 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa0);
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= uVar30 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar2 = *(uint *)(lVar14 + (ulong)uVar2 * 4 + 0x20) ^
		//           *(uint *)(lVar27 + (ulong)(uVar34 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20) ^
		//           *(uint *)(lVar16 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xa4)
		//   ;
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar31 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar34 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)(uVar34 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa8);
		//   if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar34 >> 8 & 0xff;
		//   if (*(uint *)(lVar33 + 0x18) <= uVar4) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uVar26 = *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^ uStack0000000000000014 ^
		//            *(uint *)(lVar21 + (ulong)uVar10 * 4 + 0x20) ^
		//            *(uint *)(lVar23 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xac);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x25) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= uVar2 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar34 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= (uVar30 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= uVar34 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar30 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x27) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xb8);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= uVar26 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar30 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar10 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar34 & 0xff) < *(uint *)(lVar29 + 0x18)) {
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x28) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     uStack000000000000004c =
		//          *(uint *)(lVar31 + (ulong)uVar3 * 4 + 0x20) ^
		//          *(uint *)(lVar28 + (ulong)(uVar30 >> 0x18) * 4 + 0x20) ^
		//          *(uint *)(lVar33 + (ulong)uVar4 * 4 + 0x20) ^
		//          *(uint *)(lVar27 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xb0)
		//     ;
		//     uVar30 = *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar16 + (ulong)uVar6 * 4 + 0x20) ^
		//              *(uint *)(lVar17 + (ulong)(uVar30 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xb4);
		//     uVar2 = *(uint *)(lVar19 + (ulong)uVar7 * 4 + 0x20) ^
		//             *(uint *)(lVar18 + (ulong)(uVar34 >> 0x18) * 4 + 0x20) ^
		//             *(uint *)(lVar20 + (ulong)uVar8 * 4 + 0x20) ^
		//             *(uint *)(lVar21 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ uStack0000000000000014;
		//     uVar34 = *(uint *)(lVar23 + (ulong)uVar9 * 4 + 0x20) ^
		//              *(uint *)(lVar22 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar24 + (ulong)uVar10 * 4 + 0x20) ^
		//              *(uint *)(lVar29 + (ulong)(uVar34 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xbc);
		//     if (*(int *)(_uStack0000000000000050 + 100) < 0xb) {
		//       lVar28 = 0x28;
		//       uStack0000000000000050 = uVar2;
		//     }
		//     else {
		//       lVar28 = *(long *)PTR_DAT_0143e410;
		//       if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar28 = *(long *)puVar11;
		//       }
		//       puVar12 = PTR_DAT_0143e410;
		//       lVar28 = *(long *)(*(long *)(lVar28 + 0xb8) + 0x18);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar28 + 0x18) <= uStack000000000000004c >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar31 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//       if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar26 = uVar30 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar31 + 0x18) <= uVar26) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar33 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//       if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar2 >> 8 & 0xff;
		//       if (*(uint *)(lVar33 + 0x18) <= uVar3) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar27 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar27 + 0x18) <= (uVar34 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x29) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= uVar30 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uVar2 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar4) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar34 >> 8 & 0xff;
		//       if (*(uint *)(lVar16 + 0x18) <= uVar5) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2a) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar18 + 0x18) <= uVar2 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar34 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar19 + 0x18) <= uVar6) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar20 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uStack000000000000004c >> 8 & 0xff;
		//       if (*(uint *)(lVar20 + 0x18) <= uVar7) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar21 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar21 + 0x18) <= (uVar30 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2b) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar22 + 0x18) <= uVar34 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//       uStack0000000000000014 = *(uint *)(lVar22 + (ulong)(uVar34 >> 0x18) * 4 + 0x20);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uStack000000000000004c >> 0x10 & 0xff;
		//       if (*(uint *)(lVar23 + 0x18) <= uVar8) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = uVar30 >> 8 & 0xff;
		//       if (*(uint *)(lVar22 + 0x18) <= uVar9) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar24 + 0x18) <= (uVar2 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2c) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uVar34 = *(uint *)(lVar31 + (ulong)uVar26 * 4 + 0x20) ^
		//                *(uint *)(lVar28 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar33 + (ulong)uVar3 * 4 + 0x20) ^
		//                *(uint *)(lVar27 + (ulong)(uVar34 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xc0);
		//       if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar29 + 0x18) <= uVar34 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uVar26 = *(uint *)(lVar15 + (ulong)uVar4 * 4 + 0x20) ^
		//                *(uint *)(lVar14 + (ulong)(uVar30 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar16 + (ulong)uVar5 * 4 + 0x20) ^
		//                *(uint *)(lVar17 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xc4);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar26 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar28 + 0x18) <= uVar3) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uVar4 = *(uint *)(lVar19 + (ulong)uVar6 * 4 + 0x20) ^
		//               *(uint *)(lVar18 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar20 + (ulong)uVar7 * 4 + 0x20) ^
		//               *(uint *)(lVar21 + (ulong)(uVar30 & 0xff) * 4 + 0x20) ^
		//               *(uint *)(in_stack_00000058 + 200);
		//       if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar30 = uVar4 >> 8 & 0xff;
		//       if (*(uint *)(lVar31 + 0x18) <= uVar30) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       uVar2 = *(uint *)(lVar23 + (ulong)uVar8 * 4 + 0x20) ^ uStack0000000000000014 ^
		//               *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//               *(uint *)(lVar24 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//               *(uint *)(in_stack_00000058 + 0xcc);
		//       lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar33 + 0x18) <= (uVar2 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2d) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar27 + 0x18) <= uVar26 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar4 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar2 >> 8 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar6) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= (uVar34 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2e) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= uVar4 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar2 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar34 >> 8 & 0xff;
		//       if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar20 + 0x18) <= (uVar26 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2f) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xd8);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar21 + 0x18) <= uVar2 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = uVar34 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar22 + 0x18) <= uVar9) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar10 = uVar26 >> 8 & 0xff;
		//       if (*(uint *)(lVar23 + 0x18) <= uVar10) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar24 + 0x18) <= (uVar4 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x30) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       uStack000000000000004c =
		//            *(uint *)(lVar28 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar29 + (ulong)(uVar34 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar31 + (ulong)uVar30 * 4 + 0x20) ^
		//            *(uint *)(lVar33 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xd0);
		//       piVar1 = (int *)(_uStack0000000000000050 + 100);
		//       uVar30 = *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//                *(uint *)(lVar27 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20) ^
		//                *(uint *)(lVar16 + (ulong)(uVar34 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xd4);
		//       uStack0000000000000050 =
		//            *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^ uStack0000000000000014;
		//       uVar34 = *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//                *(uint *)(lVar21 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar23 + (ulong)uVar10 * 4 + 0x20) ^
		//                *(uint *)(lVar24 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xdc);
		//       if (*piVar1 < 0xd) {
		//         lVar28 = 0x30;
		//       }
		//       else {
		//         lVar28 = *(long *)PTR_DAT_0143e410;
		//         if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar28 = *(long *)puVar12;
		//         }
		//         lVar28 = *(long *)(*(long *)(lVar28 + 0xb8) + 0x18);
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar28 + 0x18) <= uStack000000000000004c >> 0x18) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar31 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//         if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar26 = uVar30 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar31 + 0x18) <= uVar26) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar33 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//         if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//         if (*(uint *)(lVar33 + 0x18) <= uVar2) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar27 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//         if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar27 + 0x18) <= (uVar34 & 0xff)) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x31) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar14 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x18);
		//         if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar14 + 0x18) <= uVar30 >> 0x18) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar15 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//         if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar15 + 0x18) <= uVar3) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = uVar34 >> 8 & 0xff;
		//         if (*(uint *)(lVar16 + 0x18) <= uVar4) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar17 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar17 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x32) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x18);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar18 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar19 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = uVar34 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar19 + 0x18) <= uVar5) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar20 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//         if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = uStack000000000000004c >> 8 & 0xff;
		//         if (*(uint *)(lVar20 + 0x18) <= uVar6) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar21 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//         if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar21 + 0x18) <= (uVar30 & 0xff)) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x33) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar22 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x18);
		//         if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar22 + 0x18) <= uVar34 >> 0x18) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar23 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = uStack000000000000004c >> 0x10 & 0xff;
		//         if (*(uint *)(lVar23 + 0x18) <= uVar7) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar24 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//         if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar8 = uVar30 >> 8 & 0xff;
		//         if (*(uint *)(lVar24 + 0x18) <= uVar8) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar29 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar29 + 0x18) <= (uStack0000000000000050 & 0xff)) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x34) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         uVar26 = *(uint *)(lVar31 + (ulong)uVar26 * 4 + 0x20) ^
		//                  *(uint *)(lVar28 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar33 + (ulong)uVar2 * 4 + 0x20) ^
		//                  *(uint *)(lVar27 + (ulong)(uVar34 & 0xff) * 4 + 0x20) ^
		//                  *(uint *)(in_stack_00000058 + 0xe0);
		//         if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar32 + 0x18) <= uVar26 >> 0x18) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         uVar2 = *(uint *)(lVar15 + (ulong)uVar3 * 4 + 0x20) ^
		//                 *(uint *)(lVar14 + (ulong)(uVar30 >> 0x18) * 4 + 0x20) ^
		//                 *(uint *)(lVar16 + (ulong)uVar4 * 4 + 0x20) ^
		//                 *(uint *)(lVar17 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20) ^
		//                 *(uint *)(in_stack_00000058 + 0xe4);
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = uVar2 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar28 + 0x18) <= uVar3) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         uVar4 = *(uint *)(lVar19 + (ulong)uVar5 * 4 + 0x20) ^
		//                 *(uint *)(lVar18 + (ulong)(uStack0000000000000050 >> 0x18) * 4 + 0x20) ^
		//                 *(uint *)(lVar20 + (ulong)uVar6 * 4 + 0x20) ^
		//                 *(uint *)(lVar21 + (ulong)(uVar30 & 0xff) * 4 + 0x20) ^
		//                 *(uint *)(in_stack_00000058 + 0xe8);
		//         if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar30 = uVar4 >> 8 & 0xff;
		//         if (*(uint *)(lVar31 + 0x18) <= uVar30) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         uVar34 = *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20) ^
		//                  *(uint *)(lVar22 + (ulong)(uVar34 >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar24 + (ulong)uVar8 * 4 + 0x20) ^
		//                  *(uint *)(lVar29 + (ulong)(uStack0000000000000050 & 0xff) * 4 + 0x20) ^
		//                  *(uint *)(in_stack_00000058 + 0xec);
		//         if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar33 + 0x18) <= (uVar34 & 0xff)) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x35) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar27 + 0x18) <= uVar2 >> 0x18) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = uVar4 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = uVar34 >> 8 & 0xff;
		//         if (*(uint *)(lVar15 + 0x18) <= uVar6) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar16 + 0x18) <= (uVar26 & 0xff)) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x36) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar17 + 0x18) <= uVar4 >> 0x18) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = uVar34 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar8 = uVar26 >> 8 & 0xff;
		//         if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar20 + 0x18) <= (uVar2 & 0xff)) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x37) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar21 + 0x18) <= uVar34 >> 0x18) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar9 = uVar26 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar22 + 0x18) <= uVar9) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar10 = uVar2 >> 8 & 0xff;
		//         if (*(uint *)(lVar23 + 0x18) <= uVar10) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar24 + 0x18) <= (uVar4 & 0xff)) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         uStack000000000000004c =
		//              *(uint *)(lVar28 + (ulong)uVar3 * 4 + 0x20) ^
		//              *(uint *)(lVar32 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar31 + (ulong)uVar30 * 4 + 0x20) ^
		//              *(uint *)(lVar33 + (ulong)(uVar34 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xf0);
		//         uVar30 = *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//                  *(uint *)(lVar27 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20) ^
		//                  *(uint *)(lVar16 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//                  *(uint *)(in_stack_00000058 + 0xf4);
		//         uStack0000000000000050 =
		//              *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//              *(uint *)(lVar17 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//              *(uint *)(lVar20 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xf8);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x38) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         lVar28 = 0x38;
		//         uVar34 = *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//                  *(uint *)(lVar21 + (ulong)(uVar34 >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar23 + (ulong)uVar10 * 4 + 0x20) ^
		//                  *(uint *)(lVar24 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//                  *(uint *)(in_stack_00000058 + 0xfc);
		//       }
		//     }
		//     puVar11 = PTR_DAT_0143e410;
		//     lVar31 = *(long *)PTR_DAT_0143e410;
		//     if (((*(byte *)(lVar31 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar31 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar31 = *(long *)puVar11;
		//     }
		//     lVar31 = *(long *)(*(long *)(lVar31 + 0xb8) + 8);
		//     if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar31 + 0x18) <= uStack000000000000004c >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     uVar26 = (uint)lVar28;
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar28 = in_stack_00000058 + lVar28 * 4;
		//     puVar25 = (undefined4 *)(lVar28 + 0x20);
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(in_stack_00000008 + 0x18) == 0) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x20) =
		//          *(byte *)(lVar31 + (ulong)(uStack000000000000004c >> 0x18) + 0x20) ^
		//          (byte)((uint)*puVar25 >> 0x18);
		//     lVar31 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar30 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar31 + 0x18) <= uVar2) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 2) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x21) =
		//          (byte)*(undefined2 *)(lVar28 + 0x22) ^ *(byte *)(lVar31 + (ulong)uVar2 + 0x20);
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//     if (*(uint *)(lVar28 + 0x18) <= uVar2) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 3) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x22) =
		//          *(byte *)(lVar28 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*puVar25 >> 8);
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar28 + 0x18) <= (uVar34 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 4) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x23) =
		//          (byte)*puVar25 ^ *(byte *)(lVar28 + (ulong)(uVar34 & 0xff) + 0x20);
		//     uVar2 = uVar26 | 1;
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar28 + 0x18) <= uVar30 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar31 = in_stack_00000058 + (ulong)uVar2 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 5) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x24) =
		//          *(byte *)(lVar31 + 0x23) ^ *(byte *)(lVar28 + (ulong)(uVar30 >> 0x18) + 0x20);
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar28 + 0x18) <= uVar3) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 6) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x25) =
		//          (byte)*(undefined2 *)(lVar31 + 0x22) ^ *(byte *)(lVar28 + (ulong)uVar3 + 0x20);
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar34 >> 8 & 0xff;
		//     if (*(uint *)(lVar28 + 0x18) <= uVar3) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 7) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x26) =
		//          *(byte *)(lVar28 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar31 + 0x20) >> 8)
		//     ;
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar28 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 8) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x27) =
		//          (byte)*(undefined4 *)(lVar31 + 0x20) ^
		//          *(byte *)(lVar28 + (ulong)(uStack000000000000004c & 0xff) + 0x20);
		//     uVar2 = uVar2 + 1;
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar28 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar31 = in_stack_00000058 + (ulong)uVar2 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 9) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x28) =
		//          *(byte *)(lVar31 + 0x23) ^
		//          *(byte *)(lVar28 + (ulong)(uStack0000000000000050 >> 0x18) + 0x20);
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar34 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar28 + 0x18) <= uVar3) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 10) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x29) =
		//          (byte)*(undefined2 *)(lVar31 + 0x22) ^ *(byte *)(lVar28 + (ulong)uVar3 + 0x20);
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uStack000000000000004c >> 8 & 0xff;
		//     if (*(uint *)(lVar28 + 0x18) <= uVar3) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xb) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2a) =
		//          *(byte *)(lVar28 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar31 + 0x20) >> 8)
		//     ;
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar28 + 0x18) <= (uVar30 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xc) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2b) =
		//          (byte)*(undefined4 *)(lVar31 + 0x20) ^ *(byte *)(lVar28 + (ulong)(uVar30 & 0xff) + 0x20);
		//     uVar26 = uVar26 | 3;
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar28 + 0x18) <= uVar34 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar31 = in_stack_00000058 + (ulong)uVar26 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xd) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2c) =
		//          *(byte *)(lVar31 + 0x23) ^ *(byte *)(lVar28 + (ulong)(uVar34 >> 0x18) + 0x20);
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar34 = uStack000000000000004c >> 0x10 & 0xff;
		//     if (*(uint *)(lVar28 + 0x18) <= uVar34) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xe) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2d) =
		//          (byte)*(undefined2 *)(lVar31 + 0x22) ^ *(byte *)(lVar28 + (ulong)uVar34 + 0x20);
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar30 = uVar30 >> 8 & 0xff;
		//     if (*(uint *)(lVar28 + 0x18) <= uVar30) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xf) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2e) =
		//          *(byte *)(lVar28 + (ulong)uVar30 + 0x20) ^
		//          (byte)((uint)*(undefined4 *)(lVar31 + 0x20) >> 8);
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((uStack0000000000000050 & 0xff) < *(uint *)(lVar28 + 0x18)) {
		//       if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (0xf < *(uint *)(in_stack_00000008 + 0x18)) {
		//         *(byte *)(in_stack_00000008 + 0x2f) =
		//              (byte)*(undefined4 *)(lVar31 + 0x20) ^
		//              *(byte *)(lVar28 + (ulong)(uStack0000000000000050 & 0xff) + 0x20);
		//         return;
		//       }
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar13,0,0);
		// }
	}

	// RVA: 0x75724C
	public string GetAppBundleId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$GetAppBundleId @ 0x75724C
		// // public string GetAppBundleId() { }
		//
		// void FUN_0075724c(void)
		//
		// {
		//   int *piVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   uint uVar7;
		//   uint uVar8;
		//   uint uVar9;
		//   uint uVar10;
		//   undefined *puVar11;
		//   undefined *puVar12;
		//   undefined8 uVar13;
		//   uint in_w8;
		//   uint in_w9;
		//   uint in_w10;
		//   uint unaff_w19;
		//   long lVar14;
		//   long lVar15;
		//   long lVar16;
		//   long lVar17;
		//   long lVar18;
		//   long lVar19;
		//   long lVar20;
		//   long lVar21;
		//   long lVar22;
		//   long lVar23;
		//   long lVar24;
		//   undefined4 *puVar25;
		//   long unaff_x20;
		//   uint unaff_w21;
		//   uint uVar26;
		//   uint unaff_w22;
		//   uint unaff_w23;
		//   long lVar27;
		//   long lVar28;
		//   uint uVar29;
		//   long lVar30;
		//   long lVar31;
		//   long lVar32;
		//   uint uVar33;
		//   uint unaff_w28;
		//   long in_stack_00000008;
		//   uint uStack0000000000000014;
		//   undefined8 in_stack_00000018;
		//   uint uStack0000000000000020;
		//   uint uStack0000000000000024;
		//   uint uStack0000000000000028;
		//   uint uStack000000000000002c;
		//   uint uStack0000000000000030;
		//   uint uStack0000000000000034;
		//   uint in_stack_00000038;
		//   uint uStack000000000000003c;
		//   undefined8 in_stack_00000040;
		//   uint uStack000000000000004c;
		//   uint uStack0000000000000050;
		//   long in_stack_00000058;
		//
		//   puVar11 = PTR_DAT_0143e410;
		//   if (in_w8 < 0xc) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   in_stack_00000040._4_4_ = unaff_w22 ^ in_stack_00000040._4_4_;
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= in_stack_00000040._4_4_ >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000004c = *(uint *)(lVar30 + (ulong)(in_stack_00000040._4_4_ >> 0x18) * 4 + 0x20);
		//   uStack0000000000000034 =
		//        in_w10 ^ in_w9 ^ in_stack_00000038 ^ uStack0000000000000030 ^ uStack0000000000000034;
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar29 = uStack0000000000000034 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar29) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack0000000000000020 =
		//        uStack0000000000000028 ^ uStack000000000000002c ^ uStack0000000000000024 ^
		//        in_stack_00000018._4_4_ ^ uStack0000000000000020;
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar33 = uStack0000000000000020 >> 8 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar33) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar26 = unaff_w21 ^ unaff_w28 ^ unaff_w19 ^ unaff_w23 ^ *(uint *)(unaff_x20 + 0x4c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xd) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uStack0000000000000034 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uStack0000000000000020 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar16 + (ulong)uVar2 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (in_stack_00000040._4_4_ & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xe) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= uStack0000000000000020 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = in_stack_00000040._4_4_ >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar4) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uStack0000000000000034 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xf) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= uVar26 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = in_stack_00000040._4_4_ >> 0x10 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uStack0000000000000034 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= (uStack0000000000000020 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar29 = *(uint *)(lVar32 + (ulong)uVar29 * 4 + 0x20) ^ uStack000000000000004c ^
		//            *(uint *)(lVar30 + (ulong)uVar33 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x50);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar31 + 0x18) <= uVar29 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000004c = *(uint *)(lVar31 + (ulong)(uVar29 >> 0x18) * 4 + 0x20);
		//   uVar33 = uStack000000000000003c ^
		//            *(uint *)(lVar15 + (ulong)(uStack0000000000000034 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(in_stack_00000040._4_4_ & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x54);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar33 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar3 = *(uint *)(lVar19 + (ulong)uVar3 * 4 + 0x20) ^
		//           *(uint *)(lVar18 + (ulong)(uStack0000000000000020 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar20 + (ulong)uVar4 * 4 + 0x20) ^
		//           *(uint *)(lVar21 + (ulong)(uStack0000000000000034 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x58);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar4) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar26 = *(uint *)(lVar23 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)(uStack0000000000000020 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x5c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x11) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar33 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar16 + (ulong)uVar5 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x12) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= uVar3 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar33 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x13) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= uVar26 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar33 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x14) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar2 = *(uint *)(lVar30 + (ulong)uVar2 * 4 + 0x20) ^ uStack000000000000004c ^
		//           *(uint *)(lVar32 + (ulong)uVar4 * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x60);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar31 + 0x18) <= uVar2 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000004c = *(uint *)(lVar31 + (ulong)(uVar2 >> 0x18) * 4 + 0x20);
		//   uVar29 = uStack000000000000003c ^ *(uint *)(lVar15 + (ulong)(uVar33 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 100);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar4) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar33 = *(uint *)(lVar19 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x68);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar33 >> 8 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar26 = *(uint *)(lVar23 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x6c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x15) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar29 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar33 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar16 + (ulong)uVar3 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x16) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= uVar33 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x17) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= uVar26 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= (uVar33 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar4 = *(uint *)(lVar30 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000004c ^
		//           *(uint *)(lVar32 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x70);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar31 + 0x18) <= uVar4 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000004c = *(uint *)(lVar31 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//   uVar2 = uStack000000000000003c ^ *(uint *)(lVar15 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar17 + (ulong)uVar3 * 4 + 0x20) ^
		//           *(uint *)(lVar16 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0x74)
		//   ;
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar29 = *(uint *)(lVar19 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)(uVar33 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x78);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar33 = *(uint *)(lVar23 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x7c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar33 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x19) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar2 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar26 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar16 + (ulong)uVar26 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar26 = uVar33 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1a) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= uVar29 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar33 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1b) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= uVar33 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1c) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar3 = *(uint *)(lVar30 + (ulong)uVar3 * 4 + 0x20) ^ uStack000000000000004c ^
		//           *(uint *)(lVar32 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x80);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar31 + 0x18) <= uVar3 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000004c = *(uint *)(lVar31 + (ulong)(uVar3 >> 0x18) * 4 + 0x20);
		//   uVar26 = uStack000000000000003c ^ *(uint *)(lVar15 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar26 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x84);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar4) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar2 = *(uint *)(lVar19 + (ulong)uVar6 * 4 + 0x20) ^
		//           *(uint *)(lVar18 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar20 + (ulong)uVar7 * 4 + 0x20) ^
		//           *(uint *)(lVar21 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0x88)
		//   ;
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar29 = *(uint *)(lVar23 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(uVar33 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x8c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1d) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar26 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar33 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar33) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar16 + (ulong)uVar33 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar33 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar33) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1e) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= uVar2 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1f) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= uVar29 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x20) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar4 = *(uint *)(lVar30 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000004c ^
		//           *(uint *)(lVar32 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x90);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar31 + 0x18) <= uVar4 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000004c = *(uint *)(lVar31 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//   uVar33 = uStack000000000000003c ^ *(uint *)(lVar15 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar33 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x94);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar33 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar26 = *(uint *)(lVar19 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x98);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar29 = *(uint *)(lVar23 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x9c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x21) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar33 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000003c = *(uint *)(lVar15 + (ulong)(uVar33 >> 0x18) * 4 + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x22) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= uVar26 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar33 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x23) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= uVar29 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000014 = *(uint *)(lVar22 + (ulong)(uVar29 >> 0x18) * 4 + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar10 = uVar33 >> 8 & 0xff;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x24) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar29 = *(uint *)(lVar30 + (ulong)uVar3 * 4 + 0x20) ^ uStack000000000000004c ^
		//            *(uint *)(lVar32 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa0);
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar29 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000004c = *(uint *)(lVar30 + (ulong)(uVar29 >> 0x18) * 4 + 0x20);
		//   uVar2 = *(uint *)(lVar16 + (ulong)uVar2 * 4 + 0x20) ^ uStack000000000000003c ^
		//           *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20) ^
		//           *(uint *)(lVar17 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xa4)
		//   ;
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar33 = *(uint *)(lVar19 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar33 >> 8 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar4) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uVar26 = *(uint *)(lVar23 + (ulong)uVar9 * 4 + 0x20) ^ uStack0000000000000014 ^
		//            *(uint *)(lVar22 + (ulong)uVar10 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xac);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uStack000000000000003c = *(uint *)(lVar14 + (ulong)(uVar26 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x25) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= uVar2 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar33 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= uVar33 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x27) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xb8);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= uVar26 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar10 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= (uVar33 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x28) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar3 = *(uint *)(lVar32 + (ulong)uVar3 * 4 + 0x20) ^ uStack000000000000004c ^
		//           *(uint *)(lVar30 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000003c ^
		//           *(uint *)(in_stack_00000058 + 0xb0);
		//   uVar29 = *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xb4);
		//   uVar2 = *(uint *)(lVar19 + (ulong)uVar7 * 4 + 0x20) ^
		//           *(uint *)(lVar18 + (ulong)(uVar33 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar20 + (ulong)uVar8 * 4 + 0x20) ^
		//           *(uint *)(lVar21 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ uStack0000000000000014;
		//   uVar33 = *(uint *)(lVar23 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)uVar10 * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xbc);
		//   if (*(int *)(_uStack0000000000000050 + 100) < 0xb) {
		//     lVar30 = 0x28;
		//     uStack000000000000004c = uVar3;
		//     uStack0000000000000050 = uVar2;
		//   }
		//   else {
		//     lVar30 = *(long *)PTR_DAT_0143e410;
		//     if (((*(byte *)(lVar30 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar30 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar30 = *(long *)puVar11;
		//     }
		//     puVar12 = PTR_DAT_0143e410;
		//     lVar30 = *(long *)(*(long *)(lVar30 + 0xb8) + 0x18);
		//     if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar30 + 0x18) <= uVar3 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar26 = uVar29 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar32 + 0x18) <= uVar26) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar2 >> 8 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar4) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//     uStack000000000000004c = *(uint *)(lVar14 + (ulong)uVar4 * 4 + 0x20);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar15 + 0x18) <= (uVar33 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x29) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar14 + 0x18) <= uVar29 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     uStack000000000000003c = *(uint *)(lVar14 + (ulong)(uVar29 >> 0x18) * 4 + 0x20);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar2 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar16 + 0x18) <= uVar4) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar33 >> 8 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar17 + 0x18) <= (uVar3 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2a) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= uVar2 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar33 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar19 + 0x18) <= uVar6) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar20 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar3 >> 8 & 0xff;
		//     if (*(uint *)(lVar20 + 0x18) <= uVar7) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar21 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//     if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar21 + 0x18) <= (uVar29 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2b) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar22 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar22 + 0x18) <= uVar33 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar23 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     uStack0000000000000014 = *(uint *)(lVar22 + (ulong)(uVar33 >> 0x18) * 4 + 0x20);
		//     if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uVar3 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar23 + 0x18) <= uVar8) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar22 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar9 = uVar29 >> 8 & 0xff;
		//     if (*(uint *)(lVar22 + 0x18) <= uVar9) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar24 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar24 + 0x18) <= (uVar2 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2c) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uVar33 = *(uint *)(lVar32 + (ulong)uVar26 * 4 + 0x20) ^
		//              *(uint *)(lVar30 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^ uStack000000000000004c ^
		//              *(uint *)(lVar15 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xc0);
		//     if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar27 + 0x18) <= uVar33 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uStack000000000000004c = *(uint *)(lVar27 + (ulong)(uVar33 >> 0x18) * 4 + 0x20);
		//     uVar26 = *(uint *)(lVar16 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000003c ^
		//              *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//              *(uint *)(lVar17 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xc4);
		//     if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar26 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar30 + 0x18) <= uVar3) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uVar4 = *(uint *)(lVar19 + (ulong)uVar6 * 4 + 0x20) ^
		//             *(uint *)(lVar18 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//             *(uint *)(lVar20 + (ulong)uVar7 * 4 + 0x20) ^
		//             *(uint *)(lVar21 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//             *(uint *)(in_stack_00000058 + 200);
		//     if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar29 = uVar4 >> 8 & 0xff;
		//     if (*(uint *)(lVar32 + 0x18) <= uVar29) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     uVar2 = *(uint *)(lVar23 + (ulong)uVar8 * 4 + 0x20) ^ uStack0000000000000014 ^
		//             *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//             *(uint *)(lVar24 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//             *(uint *)(in_stack_00000058 + 0xcc);
		//     lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar14 + 0x18) <= (uVar2 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     uStack000000000000003c = *(uint *)(lVar14 + (ulong)(uVar2 & 0xff) * 4 + 0x20);
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2d) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar14 + 0x18) <= uVar26 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar4 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar15 + 0x18) <= uVar5) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar2 >> 8 & 0xff;
		//     if (*(uint *)(lVar16 + 0x18) <= uVar6) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar17 + 0x18) <= (uVar33 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2e) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= uVar4 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar2 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar19 + 0x18) <= uVar7) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uVar33 >> 8 & 0xff;
		//     if (*(uint *)(lVar20 + 0x18) <= uVar8) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar21 + 0x18) <= (uVar26 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2f) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xd8);
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar22 + 0x18) <= uVar2 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar9 = uVar33 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar23 + 0x18) <= uVar9) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = uVar26 >> 8 & 0xff;
		//     if (*(uint *)(lVar24 + 0x18) <= uVar10) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar27 + 0x18) <= (uVar4 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x30) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     uVar3 = *(uint *)(lVar30 + (ulong)uVar3 * 4 + 0x20) ^ uStack000000000000004c ^
		//             *(uint *)(lVar32 + (ulong)uVar29 * 4 + 0x20) ^ uStack000000000000003c ^
		//             *(uint *)(in_stack_00000058 + 0xd0);
		//     piVar1 = (int *)(_uStack0000000000000050 + 100);
		//     uVar29 = *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar16 + (ulong)uVar6 * 4 + 0x20) ^
		//              *(uint *)(lVar17 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xd4);
		//     uStack0000000000000050 =
		//          *(uint *)(lVar19 + (ulong)uVar7 * 4 + 0x20) ^
		//          *(uint *)(lVar18 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//          *(uint *)(lVar20 + (ulong)uVar8 * 4 + 0x20) ^
		//          *(uint *)(lVar21 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^ uStack0000000000000014;
		//     uVar33 = *(uint *)(lVar23 + (ulong)uVar9 * 4 + 0x20) ^
		//              *(uint *)(lVar22 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar24 + (ulong)uVar10 * 4 + 0x20) ^
		//              *(uint *)(lVar27 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xdc);
		//     if (*piVar1 < 0xd) {
		//       lVar30 = 0x30;
		//       uStack000000000000004c = uVar3;
		//     }
		//     else {
		//       lVar30 = *(long *)PTR_DAT_0143e410;
		//       if (((*(byte *)(lVar30 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar30 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar30 = *(long *)puVar12;
		//       }
		//       lVar30 = *(long *)(*(long *)(lVar30 + 0xb8) + 0x18);
		//       if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar30 + 0x18) <= uVar3 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar32 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//       if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar26 = uVar29 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar32 + 0x18) <= uVar26) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar15 + 0x18) <= (uVar33 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x31) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x18);
		//       uStack000000000000004c = *(uint *)(in_stack_00000058 + 0xe0);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= uVar29 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uStack0000000000000050 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar4) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar33 >> 8 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar5) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//       uStack000000000000003c = *(uint *)(lVar18 + (ulong)uVar5 * 4 + 0x20);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar19 + 0x18) <= (uVar3 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x32) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x18);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar18 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar20 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar33 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar20 + 0x18) <= uVar5) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar21 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar3 >> 8 & 0xff;
		//       if (*(uint *)(lVar21 + 0x18) <= uVar6) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar22 + 0x18) <= (uVar29 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x33) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x18);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar23 + 0x18) <= uVar33 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar3 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar24 + 0x18) <= uVar7) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar27 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar29 >> 8 & 0xff;
		//       if (*(uint *)(lVar27 + 0x18) <= uVar8) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar31 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//       if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar31 + 0x18) <= (uStack0000000000000050 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x34) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uVar26 = *(uint *)(lVar32 + (ulong)uVar26 * 4 + 0x20) ^
		//                *(uint *)(lVar30 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar14 + (ulong)uVar2 * 4 + 0x20) ^
		//                *(uint *)(lVar15 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^ uStack000000000000004c;
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar28 + 0x18) <= uVar26 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uVar2 = *(uint *)(lVar17 + (ulong)uVar4 * 4 + 0x20) ^
		//               *(uint *)(lVar16 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^ uStack000000000000003c ^
		//               *(uint *)(lVar19 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//               *(uint *)(in_stack_00000058 + 0xe4);
		//       if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar2 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar30 + 0x18) <= uVar3) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uStack000000000000004c = *(uint *)(lVar30 + (ulong)uVar3 * 4 + 0x20);
		//       uVar3 = *(uint *)(lVar20 + (ulong)uVar5 * 4 + 0x20) ^
		//               *(uint *)(lVar18 + (ulong)(uStack0000000000000050 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar21 + (ulong)uVar6 * 4 + 0x20) ^
		//               *(uint *)(lVar22 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//               *(uint *)(in_stack_00000058 + 0xe8);
		//       if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar29 = uVar3 >> 8 & 0xff;
		//       if (*(uint *)(lVar32 + 0x18) <= uVar29) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uVar33 = *(uint *)(lVar24 + (ulong)uVar7 * 4 + 0x20) ^
		//                *(uint *)(lVar23 + (ulong)(uVar33 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar27 + (ulong)uVar8 * 4 + 0x20) ^
		//                *(uint *)(lVar31 + (ulong)(uStack0000000000000050 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xec);
		//       if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar30 + 0x18) <= (uVar33 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x35) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= uVar2 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uStack000000000000003c = *(uint *)(lVar14 + (ulong)(uVar2 >> 0x18) * 4 + 0x20);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uVar3 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar4) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar33 >> 8 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= (uVar26 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x36) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= uVar3 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar33 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar6) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar26 >> 8 & 0xff;
		//       if (*(uint *)(lVar19 + 0x18) <= uVar7) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar20 + 0x18) <= (uVar2 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x37) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar21 + 0x18) <= uVar33 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar26 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar22 + 0x18) <= uVar8) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = uVar2 >> 8 & 0xff;
		//       if (*(uint *)(lVar23 + 0x18) <= uVar9) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar24 + 0x18) <= (uVar3 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       uStack000000000000004c =
		//            uStack000000000000004c ^ *(uint *)(lVar28 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar32 + (ulong)uVar29 * 4 + 0x20) ^
		//            *(uint *)(lVar30 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xf0);
		//       uVar29 = *(uint *)(lVar15 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000003c ^
		//                *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//                *(uint *)(lVar16 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xf4);
		//       uStack0000000000000050 =
		//            *(uint *)(lVar18 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xf8);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x38) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar30 = 0x38;
		//       uVar33 = *(uint *)(lVar22 + (ulong)uVar8 * 4 + 0x20) ^
		//                *(uint *)(lVar21 + (ulong)(uVar33 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar23 + (ulong)uVar9 * 4 + 0x20) ^
		//                *(uint *)(lVar24 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xfc);
		//     }
		//   }
		//   puVar11 = PTR_DAT_0143e410;
		//   lVar32 = *(long *)PTR_DAT_0143e410;
		//   if (((*(byte *)(lVar32 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar32 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar32 = *(long *)puVar11;
		//   }
		//   lVar32 = *(long *)(*(long *)(lVar32 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar32 + 0x18) <= uStack000000000000004c >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar26 = (uint)lVar30;
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar30 = in_stack_00000058 + lVar30 * 4;
		//   puVar25 = (undefined4 *)(lVar30 + 0x20);
		//   if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(in_stack_00000008 + 0x18) == 0) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x20) =
		//        *(byte *)(lVar32 + (ulong)(uStack000000000000004c >> 0x18) + 0x20) ^
		//        (byte)((uint)*puVar25 >> 0x18);
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x21) =
		//        (byte)*(undefined2 *)(lVar30 + 0x22) ^ *(byte *)(lVar32 + (ulong)uVar2 + 0x20);
		//   lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x22) =
		//        *(byte *)(lVar30 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*puVar25 >> 8);
		//   lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= (uVar33 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 4) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x23) =
		//        (byte)*puVar25 ^ *(byte *)(lVar30 + (ulong)(uVar33 & 0xff) + 0x20);
		//   uVar2 = uVar26 | 1;
		//   lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar29 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = in_stack_00000058 + (ulong)uVar2 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x24) =
		//        *(byte *)(lVar32 + 0x23) ^ *(byte *)(lVar30 + (ulong)(uVar29 >> 0x18) + 0x20);
		//   lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x25) =
		//        (byte)*(undefined2 *)(lVar32 + 0x22) ^ *(byte *)(lVar30 + (ulong)uVar3 + 0x20);
		//   lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar33 >> 8 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x26) =
		//        *(byte *)(lVar30 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar32 + 0x20) >> 8);
		//   lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x27) =
		//        (byte)*(undefined4 *)(lVar32 + 0x20) ^
		//        *(byte *)(lVar30 + (ulong)(uStack000000000000004c & 0xff) + 0x20);
		//   uVar2 = uVar2 + 1;
		//   lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = in_stack_00000058 + (ulong)uVar2 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x28) =
		//        *(byte *)(lVar32 + 0x23) ^ *(byte *)(lVar30 + (ulong)(uStack0000000000000050 >> 0x18) + 0x20)
		//   ;
		//   lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar33 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x29) =
		//        (byte)*(undefined2 *)(lVar32 + 0x22) ^ *(byte *)(lVar30 + (ulong)uVar3 + 0x20);
		//   lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uStack000000000000004c >> 8 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xb) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2a) =
		//        *(byte *)(lVar30 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar32 + 0x20) >> 8);
		//   lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xc) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2b) =
		//        (byte)*(undefined4 *)(lVar32 + 0x20) ^ *(byte *)(lVar30 + (ulong)(uVar29 & 0xff) + 0x20);
		//   uVar26 = uVar26 | 3;
		//   lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar33 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = in_stack_00000058 + (ulong)uVar26 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xd) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2c) =
		//        *(byte *)(lVar32 + 0x23) ^ *(byte *)(lVar30 + (ulong)(uVar33 >> 0x18) + 0x20);
		//   lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar33 = uStack000000000000004c >> 0x10 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar33) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xe) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2d) =
		//        (byte)*(undefined2 *)(lVar32 + 0x22) ^ *(byte *)(lVar30 + (ulong)uVar33 + 0x20);
		//   lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar29 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar29) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xf) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2e) =
		//        *(byte *)(lVar30 + (ulong)uVar29 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar32 + 0x20) >> 8);
		//   lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uStack0000000000000050 & 0xff) < *(uint *)(lVar30 + 0x18)) {
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (0xf < *(uint *)(in_stack_00000008 + 0x18)) {
		//       *(byte *)(in_stack_00000008 + 0x2f) =
		//            (byte)*(undefined4 *)(lVar32 + 0x20) ^
		//            *(byte *)(lVar30 + (ulong)(uStack0000000000000050 & 0xff) + 0x20);
		//       return;
		//     }
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar13,0,0);
		// }
	}

	// RVA: 0x755A64
	public string GetServiceId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$GetServiceId @ 0x755A64
		// // public string GetServiceId() { }
		//
		// void FUN_00755a64(long param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  code *UNRECOVERED_JUMPTABLE)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x00755a70. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)(param_2,param_3,*(undefined8 *)(param_1 + 0x240));
		//   return;
		// }
	}

	// RVA: 0x757394
	private static string ReadServiceId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$ReadServiceId @ 0x757394
		// // private static string ReadServiceId() { }
		//
		// void thunk_FUN_0051e99c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: -1
	private static Action<T> ToOnGameThread<T>(Action<T> toConvert) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: -1
	private static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: 0x7579E0
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient$$.cctor @ 0x7579E0
		// // private static void .cctor() { }
		//
		// void FUN_007579e0(undefined8 param_1)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0,0);
		// }
	}
}
}
