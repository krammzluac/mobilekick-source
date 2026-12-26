// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4201 | Namespace: GooglePlayGames.BasicApi.Nearby | Type: NearbyConnectionConfiguration
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Nearby
{
public struct NearbyConnectionConfiguration
{
	// Fields
	public const int MaxUnreliableMessagePayloadLength = 1168;
	public const int MaxReliableMessagePayloadLength = 4096;
	private readonly Action<InitializationStatus> mInitializationCallback; // 0x0
	private readonly long mLocalClientId; // 0x8

	// Properties
	public long LocalClientId { get; }
	public Action<InitializationStatus> InitializationCallback { get; }

	// Methods

	// RVA: 0x4E7068
	public void .ctor(Action<InitializationStatus> callback, long localClientId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] NearbyConnectionConfiguration$$.ctor @ 0x4E7068
		// // public void .ctor(Action<InitializationStatus> callback, long localClientId) { }
		//
		// bool FUN_004e7068(void)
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
		//   int iVar7;
		//   byte *pbVar8;
		//   uint in_w12;
		//   long in_x13;
		//   byte *pbVar9;
		//   byte *pbVar10;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e7068:
		//   if (in_w12 != in_x10[1]) goto LAB_004e71e0;
		//   pbVar8 = in_x10 + 2;
		//   if (in_w12 != *pbVar8) goto LAB_004e71e0;
		//   pbVar9 = (byte *)(in_x13 + in_x9 + 10);
		//   do {
		//     iVar7 = (int)pbVar8;
		//     if (in_w12 != pbVar9[-7]) {
		//       iVar7 = iVar7 + 1;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-6]) {
		//       iVar7 = iVar7 + 2;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-5]) {
		//       iVar7 = iVar7 + 3;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-4]) {
		//       iVar7 = iVar7 + 4;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-3]) {
		//       iVar7 = iVar7 + 5;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-2]) {
		//       iVar7 = iVar7 + 6;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-1]) {
		//       iVar7 = iVar7 + 7;
		//       goto LAB_004e7138;
		//     }
		//     pbVar10 = pbVar9 + 8;
		//     bVar1 = *pbVar9;
		//   } while ((pbVar9 < in_x10 + 0x102) && (pbVar8 = pbVar8 + 8, pbVar9 = pbVar10, in_w12 == bVar1));
		//   iVar7 = (int)pbVar10 + -8;
		// LAB_004e7138:
		//   uVar2 = unaff_w22 - ((int)(in_x10 + 0x102) - iVar7);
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
		//             uVar2 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar2 = 3;
		//             }
		//             if ((uVar2 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar2 | 2) == 2) goto LAB_004e735c;
		//             if (uVar2 != 1) goto LAB_004e73f0;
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
		//               uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//                 lVar4 = unaff_x19[5];
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//                 lVar4 = unaff_x19[5];
		//                 lVar6 = unaff_x19[2];
		//                 uVar5 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//                 uVar5 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)(uVar5 >> 8);
		//                 lVar4 = unaff_x19[5];
		//                 lVar6 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar4 + 1;
		//               *(char *)(lVar6 + lVar4) = (char)uVar5;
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
		//           in_x13 = unaff_x19[0xc];
		//           in_x10 = (byte *)(in_x13 + in_x9);
		//           in_w12 = (uint)in_x10[-1];
		//           if (in_x10[-1] == *in_x10) goto code_r0x004e7068;
		//         }
		//       }
		// LAB_004e71e0:
		//       bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar2) = bVar1;
		//       *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//       in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// }
	}

	// RVA: 0x4E7070
	public long get_LocalClientId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] NearbyConnectionConfiguration$$get_LocalClientId @ 0x4E7070
		// // public long get_LocalClientId() { }
		//
		// bool FUN_004e7070(void)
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
		//   int iVar7;
		//   byte *in_x11;
		//   byte *pbVar8;
		//   uint in_w12;
		//   long in_x13;
		//   byte *pbVar9;
		//   byte *pbVar10;
		//   uint in_w14;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e7070:
		//   if (in_w12 != in_w14) goto LAB_004e71e0;
		//   pbVar8 = in_x11 + 1;
		//   if (in_w12 != *pbVar8) goto LAB_004e71e0;
		//   pbVar9 = (byte *)(in_x13 + in_x9 + 10);
		//   do {
		//     iVar7 = (int)pbVar8;
		//     if (in_w12 != pbVar9[-7]) {
		//       iVar7 = iVar7 + 1;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-6]) {
		//       iVar7 = iVar7 + 2;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-5]) {
		//       iVar7 = iVar7 + 3;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-4]) {
		//       iVar7 = iVar7 + 4;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-3]) {
		//       iVar7 = iVar7 + 5;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-2]) {
		//       iVar7 = iVar7 + 6;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-1]) {
		//       iVar7 = iVar7 + 7;
		//       goto LAB_004e7138;
		//     }
		//     pbVar10 = pbVar9 + 8;
		//     bVar1 = *pbVar9;
		//   } while ((pbVar9 < in_x10 + 0x102) && (pbVar8 = pbVar8 + 8, pbVar9 = pbVar10, in_w12 == bVar1));
		//   iVar7 = (int)pbVar10 + -8;
		// LAB_004e7138:
		//   uVar2 = unaff_w22 - ((int)(in_x10 + 0x102) - iVar7);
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
		//             uVar2 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar2 = 3;
		//             }
		//             if ((uVar2 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar2 | 2) == 2) goto LAB_004e735c;
		//             if (uVar2 != 1) goto LAB_004e73f0;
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
		//               uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//                 lVar4 = unaff_x19[5];
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//                 lVar4 = unaff_x19[5];
		//                 lVar6 = unaff_x19[2];
		//                 uVar5 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//                 uVar5 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)(uVar5 >> 8);
		//                 lVar4 = unaff_x19[5];
		//                 lVar6 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar4 + 1;
		//               *(char *)(lVar6 + lVar4) = (char)uVar5;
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
		//           in_x13 = unaff_x19[0xc];
		//           in_x10 = (byte *)(in_x13 + in_x9);
		//           in_w12 = (uint)in_x10[-1];
		//           if (in_x10[-1] == *in_x10) {
		//             in_x11 = in_x10 + 1;
		//             in_w14 = (uint)*in_x11;
		//             goto code_r0x004e7070;
		//           }
		//         }
		//       }
		// LAB_004e71e0:
		//       bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar2) = bVar1;
		//       *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//       in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// }
	}

	// RVA: 0x4E7078
	public Action<InitializationStatus> get_InitializationCallback() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] NearbyConnectionConfiguration$$get_InitializationCallback @ 0x4E7078
		// // public Action<InitializationStatus> get_InitializationCallback() { }
		//
		// bool FUN_004e7078(void)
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
		//   int iVar7;
		//   byte *in_x11;
		//   byte *pbVar8;
		//   uint in_w12;
		//   long in_x13;
		//   byte *pbVar9;
		//   byte *pbVar10;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e7078:
		//   pbVar8 = in_x11 + 1;
		//   if (in_w12 != *pbVar8) goto LAB_004e71e0;
		//   pbVar9 = (byte *)(in_x13 + in_x9 + 10);
		//   do {
		//     iVar7 = (int)pbVar8;
		//     if (in_w12 != pbVar9[-7]) {
		//       iVar7 = iVar7 + 1;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-6]) {
		//       iVar7 = iVar7 + 2;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-5]) {
		//       iVar7 = iVar7 + 3;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-4]) {
		//       iVar7 = iVar7 + 4;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-3]) {
		//       iVar7 = iVar7 + 5;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-2]) {
		//       iVar7 = iVar7 + 6;
		//       goto LAB_004e7138;
		//     }
		//     if (in_w12 != pbVar9[-1]) {
		//       iVar7 = iVar7 + 7;
		//       goto LAB_004e7138;
		//     }
		//     pbVar10 = pbVar9 + 8;
		//     bVar1 = *pbVar9;
		//   } while ((pbVar9 < in_x10 + 0x102) && (pbVar8 = pbVar8 + 8, pbVar9 = pbVar10, in_w12 == bVar1));
		//   iVar7 = (int)pbVar10 + -8;
		// LAB_004e7138:
		//   uVar2 = unaff_w22 - ((int)(in_x10 + 0x102) - iVar7);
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
		//             uVar2 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar2 = 3;
		//             }
		//             if ((uVar2 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar2 | 2) == 2) goto LAB_004e735c;
		//             if (uVar2 != 1) goto LAB_004e73f0;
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
		//               uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//                 lVar4 = unaff_x19[5];
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)uVar3;
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 8);
		//                 uVar3 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//                 lVar4 = unaff_x19[5];
		//                 lVar6 = unaff_x19[2];
		//                 uVar5 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x18);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)((ulong)uVar3 >> 0x10);
		//                 uVar5 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar4 = unaff_x19[5];
		//                 unaff_x19[5] = lVar4 + 1;
		//                 *(char *)(unaff_x19[2] + lVar4) = (char)(uVar5 >> 8);
		//                 lVar4 = unaff_x19[5];
		//                 lVar6 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar4 + 1;
		//               *(char *)(lVar6 + lVar4) = (char)uVar5;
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
		//           in_x13 = unaff_x19[0xc];
		//           in_x10 = (byte *)(in_x13 + in_x9);
		//           bVar1 = in_x10[-1];
		//           in_w12 = (uint)bVar1;
		//           if ((bVar1 == *in_x10) && (in_x11 = in_x10 + 1, bVar1 == *in_x11)) goto code_r0x004e7078;
		//         }
		//       }
		// LAB_004e71e0:
		//       bVar1 = *(byte *)(unaff_x19[0xc] + (in_x9 & 0xffffffff));
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar2 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar2 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar2) = bVar1;
		//       *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar1 * 4 + 0xd4) + 1;
		//       in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// }
	}
}
}
