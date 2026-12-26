// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4189 | Namespace: GooglePlayGames.BasicApi.SavedGame | Type: SavedGameMetadataUpdate
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.SavedGame
{
public struct SavedGameMetadataUpdate
{
	// Fields
	private readonly bool mDescriptionUpdated; // 0x0
	private readonly string mNewDescription; // 0x8
	private readonly bool mCoverImageUpdated; // 0x10
	private readonly byte[] mNewPngCoverImage; // 0x18
	private readonly Nullable<TimeSpan> mNewPlayedTime; // 0x20

	// Properties
	public bool IsDescriptionUpdated { get; }
	public string UpdatedDescription { get; }
	public bool IsCoverImageUpdated { get; }
	public byte[] UpdatedPngCoverImage { get; }
	public bool IsPlayedTimeUpdated { get; }
	public Nullable<TimeSpan> UpdatedPlayedTime { get; }

	// Methods

	// RVA: 0x4E7180
	private void .ctor(SavedGameMetadataUpdate.Builder builder) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] SavedGameMetadataUpdate$$.ctor @ 0x4E7180
		// // private void .ctor(SavedGameMetadataUpdate.Builder builder) { }
		//
		// bool FUN_004e7180(void)
		//
		// {
		//   char *pcVar1;
		//   char cVar2;
		//   byte bVar3;
		//   char cVar4;
		//   uint uVar5;
		//   uint in_w8;
		//   uint uVar6;
		//   undefined8 uVar7;
		//   ulong uVar8;
		//   ulong in_x9;
		//   long lVar9;
		//   ulong in_x10;
		//   long lVar10;
		//   int iVar11;
		//   char *pcVar12;
		//   long in_x11;
		//   char *pcVar13;
		//   char *pcVar14;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e7180:
		//   bVar3 = *unaff_x25;
		//   *(char *)(in_x11 + in_x9) = (char)in_w8;
		//   *(short *)((long)unaff_x19 + in_x10 * 4 + 0xd8) =
		//        *(short *)((long)unaff_x19 + in_x10 * 4 + 0xd8) + 1;
		//   *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0x9c8) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0x9c8) + 1;
		//   uVar6 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//   *(uint *)((long)unaff_x19 + 0xb4) = uVar6;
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
		//     uVar6 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//     do {
		//       if (uVar6 < 0x103) {
		//         FUN_004e6334();
		//         uVar6 = *(uint *)((long)unaff_x19 + 0xb4);
		//         if ((unaff_w21 == 0) && (uVar6 < 0x103)) goto LAB_004e735c;
		//         if (uVar6 == 0) {
		//           *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//           if (unaff_w21 == 4) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             uVar6 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar6 = 3;
		//             }
		//             if ((uVar6 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar6 | 2) == 2) goto LAB_004e735c;
		//             if (uVar6 != 1) goto LAB_004e73f0;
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
		//               uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)uVar7;
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 8);
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x10);
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x18);
		//                 lVar9 = unaff_x19[5];
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)uVar7;
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 8);
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x10);
		//                 lVar9 = unaff_x19[5];
		//                 lVar10 = unaff_x19[2];
		//                 uVar8 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x18);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x10);
		//                 uVar8 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)(uVar8 >> 8);
		//                 lVar9 = unaff_x19[5];
		//                 lVar10 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar9 + 1;
		//               *(char *)(lVar10 + lVar9) = (char)uVar8;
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
		//         if (2 < uVar6) goto LAB_004e7048;
		//         uVar8 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//       }
		//       else {
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//         uVar8 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//           pcVar1 = (char *)(unaff_x19[0xc] + uVar8);
		//           cVar4 = pcVar1[-1];
		//           if (((cVar4 == *pcVar1) && (cVar4 == pcVar1[1])) &&
		//              (pcVar12 = pcVar1 + 2, cVar4 == *pcVar12)) {
		//             pcVar13 = (char *)(unaff_x19[0xc] + uVar8 + 10);
		//             do {
		//               iVar11 = (int)pcVar12;
		//               if (cVar4 != pcVar13[-7]) {
		//                 iVar11 = iVar11 + 1;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar13[-6]) {
		//                 iVar11 = iVar11 + 2;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar13[-5]) {
		//                 iVar11 = iVar11 + 3;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar13[-4]) {
		//                 iVar11 = iVar11 + 4;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar13[-3]) {
		//                 iVar11 = iVar11 + 5;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar13[-2]) {
		//                 iVar11 = iVar11 + 6;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar13[-1]) {
		//                 iVar11 = iVar11 + 7;
		//                 goto LAB_004e7138;
		//               }
		//               pcVar14 = pcVar13 + 8;
		//               cVar2 = *pcVar13;
		//             } while ((pcVar13 < pcVar1 + 0x102) &&
		//                     (pcVar12 = pcVar12 + 8, pcVar13 = pcVar14, cVar4 == cVar2));
		//             iVar11 = (int)pcVar14 + -8;
		// LAB_004e7138:
		//             uVar5 = unaff_w22 - ((int)(pcVar1 + 0x102) - iVar11);
		//             if (uVar5 <= uVar6) {
		//               uVar6 = uVar5;
		//             }
		//             *(uint *)(unaff_x19 + 0x14) = uVar6;
		//             if (2 < uVar6) {
		//               in_w8 = uVar6 + 0xfd;
		//               *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) =
		//                    unaff_w24;
		//               in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0x170c);
		//               bVar3 = *(byte *)(unaff_x23 + (ulong)(in_w8 & 0xff));
		//               in_x11 = unaff_x19[0x2e0];
		//               *(uint *)((long)unaff_x19 + 0x170c) = *(uint *)((long)unaff_x19 + 0x170c) + 1;
		//               in_x10 = (ulong)bVar3 | 0x100;
		//               goto code_r0x004e7180;
		//             }
		//           }
		//         }
		//       }
		//       bVar3 = *(byte *)(unaff_x19[0xc] + uVar8);
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar6 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar6 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar6) = bVar3;
		//       *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0xd4) + 1;
		//       uVar6 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = uVar6;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// }
	}

	// RVA: 0x4E71BC
	public bool get_IsDescriptionUpdated() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] SavedGameMetadataUpdate$$get_IsDescriptionUpdated @ 0x4E71BC
		// // public bool get_IsDescriptionUpdated() { }
		//
		// bool FUN_004e71bc(void)
		//
		// {
		//   char *pcVar1;
		//   char cVar2;
		//   byte bVar3;
		//   char cVar4;
		//   uint uVar5;
		//   int in_w8;
		//   uint uVar6;
		//   undefined8 uVar7;
		//   int in_w9;
		//   ulong uVar8;
		//   long lVar9;
		//   int in_w10;
		//   long lVar10;
		//   int iVar11;
		//   int in_w11;
		//   char *pcVar12;
		//   int in_w12;
		//   char *pcVar13;
		//   char *pcVar14;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e71bc:
		//   uVar6 = in_w10 - in_w9;
		//   *(uint *)((long)unaff_x19 + 0xb4) = uVar6;
		//   *(int *)((long)unaff_x19 + 0xac) = in_w11 + in_w9;
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (in_w12 != in_w8 + -1) goto LAB_004e700c;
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
		//     uVar6 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//     do {
		//       if (uVar6 < 0x103) {
		//         FUN_004e6334();
		//         uVar6 = *(uint *)((long)unaff_x19 + 0xb4);
		//         if ((unaff_w21 == 0) && (uVar6 < 0x103)) goto LAB_004e735c;
		//         if (uVar6 == 0) {
		//           *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//           if (unaff_w21 == 4) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             uVar6 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar6 = 3;
		//             }
		//             if ((uVar6 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar6 | 2) == 2) goto LAB_004e735c;
		//             if (uVar6 != 1) goto LAB_004e73f0;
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
		//               uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)uVar7;
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 8);
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x10);
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x18);
		//                 lVar9 = unaff_x19[5];
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)uVar7;
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 8);
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x10);
		//                 lVar9 = unaff_x19[5];
		//                 lVar10 = unaff_x19[2];
		//                 uVar8 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x18);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x10);
		//                 uVar8 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)(uVar8 >> 8);
		//                 lVar9 = unaff_x19[5];
		//                 lVar10 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar9 + 1;
		//               *(char *)(lVar10 + lVar9) = (char)uVar8;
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
		//         if (2 < uVar6) goto LAB_004e7048;
		//         uVar8 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//       }
		//       else {
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//         uVar8 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//           pcVar1 = (char *)(unaff_x19[0xc] + uVar8);
		//           cVar4 = pcVar1[-1];
		//           if (((cVar4 == *pcVar1) && (cVar4 == pcVar1[1])) &&
		//              (pcVar12 = pcVar1 + 2, cVar4 == *pcVar12)) {
		//             pcVar13 = (char *)(unaff_x19[0xc] + uVar8 + 10);
		//             do {
		//               iVar11 = (int)pcVar12;
		//               if (cVar4 != pcVar13[-7]) {
		//                 iVar11 = iVar11 + 1;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar13[-6]) {
		//                 iVar11 = iVar11 + 2;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar13[-5]) {
		//                 iVar11 = iVar11 + 3;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar13[-4]) {
		//                 iVar11 = iVar11 + 4;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar13[-3]) {
		//                 iVar11 = iVar11 + 5;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar13[-2]) {
		//                 iVar11 = iVar11 + 6;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar13[-1]) {
		//                 iVar11 = iVar11 + 7;
		//                 goto LAB_004e7138;
		//               }
		//               pcVar14 = pcVar13 + 8;
		//               cVar2 = *pcVar13;
		//             } while ((pcVar13 < pcVar1 + 0x102) &&
		//                     (pcVar12 = pcVar12 + 8, pcVar13 = pcVar14, cVar4 == cVar2));
		//             iVar11 = (int)pcVar14 + -8;
		// LAB_004e7138:
		//             uVar5 = unaff_w22 - ((int)(pcVar1 + 0x102) - iVar11);
		//             if (uVar5 <= uVar6) {
		//               uVar6 = uVar5;
		//             }
		//             *(uint *)(unaff_x19 + 0x14) = uVar6;
		//             if (2 < uVar6) {
		//               *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) =
		//                    unaff_w24;
		//               uVar5 = *(uint *)((long)unaff_x19 + 0x170c);
		//               bVar3 = *(byte *)(unaff_x23 + (ulong)(uVar6 + 0xfd & 0xff));
		//               *(uint *)((long)unaff_x19 + 0x170c) = uVar5 + 1;
		//               uVar8 = (ulong)bVar3 | 0x100;
		//               bVar3 = *unaff_x25;
		//               *(char *)(unaff_x19[0x2e0] + (ulong)uVar5) = (char)(uVar6 + 0xfd);
		//               *(short *)((long)unaff_x19 + uVar8 * 4 + 0xd8) =
		//                    *(short *)((long)unaff_x19 + uVar8 * 4 + 0xd8) + 1;
		//               *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0x9c8) =
		//                    *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0x9c8) + 1;
		//               in_w8 = (int)unaff_x19[0x2e1];
		//               in_w9 = (int)unaff_x19[0x14];
		//               in_w10 = *(int *)((long)unaff_x19 + 0xb4);
		//               in_w11 = *(int *)((long)unaff_x19 + 0xac);
		//               in_w12 = *(int *)((long)unaff_x19 + 0x170c);
		//               goto code_r0x004e71bc;
		//             }
		//           }
		//         }
		//       }
		//       bVar3 = *(byte *)(unaff_x19[0xc] + uVar8);
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar6 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar6 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar6) = bVar3;
		//       *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0xd4) + 1;
		//       uVar6 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = uVar6;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// }
	}

	// RVA: 0x4E71C4
	public string get_UpdatedDescription() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] SavedGameMetadataUpdate$$get_UpdatedDescription @ 0x4E71C4
		// // public string get_UpdatedDescription() { }
		//
		// bool FUN_004e71c4(void)
		//
		// {
		//   char *pcVar1;
		//   char cVar2;
		//   byte bVar3;
		//   char cVar4;
		//   uint in_w8;
		//   uint uVar5;
		//   undefined8 uVar6;
		//   int in_w9;
		//   ulong uVar7;
		//   long lVar8;
		//   long lVar9;
		//   int iVar10;
		//   int in_w11;
		//   char *pcVar11;
		//   int in_w12;
		//   int in_w13;
		//   char *pcVar12;
		//   char *pcVar13;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e71c4:
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = in_w11 + in_w9;
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (in_w12 != in_w13) goto LAB_004e700c;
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
		//             uVar5 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar5 = 3;
		//             }
		//             if ((uVar5 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar5 | 2) == 2) goto LAB_004e735c;
		//             if (uVar5 != 1) goto LAB_004e73f0;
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
		//               uVar6 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)uVar6;
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 8);
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x10);
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x18);
		//                 lVar8 = unaff_x19[5];
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)uVar6;
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 8);
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x10);
		//                 lVar8 = unaff_x19[5];
		//                 lVar9 = unaff_x19[2];
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x18);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x10);
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)(uVar7 >> 8);
		//                 lVar8 = unaff_x19[5];
		//                 lVar9 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar8 + 1;
		//               *(char *)(lVar9 + lVar8) = (char)uVar7;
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
		//         uVar7 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//       }
		//       else {
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//         uVar7 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//           pcVar1 = (char *)(unaff_x19[0xc] + uVar7);
		//           cVar4 = pcVar1[-1];
		//           if (((cVar4 == *pcVar1) && (cVar4 == pcVar1[1])) &&
		//              (pcVar11 = pcVar1 + 2, cVar4 == *pcVar11)) {
		//             pcVar12 = (char *)(unaff_x19[0xc] + uVar7 + 10);
		//             do {
		//               iVar10 = (int)pcVar11;
		//               if (cVar4 != pcVar12[-7]) {
		//                 iVar10 = iVar10 + 1;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-6]) {
		//                 iVar10 = iVar10 + 2;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-5]) {
		//                 iVar10 = iVar10 + 3;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-4]) {
		//                 iVar10 = iVar10 + 4;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-3]) {
		//                 iVar10 = iVar10 + 5;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-2]) {
		//                 iVar10 = iVar10 + 6;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-1]) {
		//                 iVar10 = iVar10 + 7;
		//                 goto LAB_004e7138;
		//               }
		//               pcVar13 = pcVar12 + 8;
		//               cVar2 = *pcVar12;
		//             } while ((pcVar12 < pcVar1 + 0x102) &&
		//                     (pcVar11 = pcVar11 + 8, pcVar12 = pcVar13, cVar4 == cVar2));
		//             iVar10 = (int)pcVar13 + -8;
		// LAB_004e7138:
		//             uVar5 = unaff_w22 - ((int)(pcVar1 + 0x102) - iVar10);
		//             if (uVar5 <= in_w8) {
		//               in_w8 = uVar5;
		//             }
		//             *(uint *)(unaff_x19 + 0x14) = in_w8;
		//             if (2 < in_w8) {
		//               *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) =
		//                    unaff_w24;
		//               uVar5 = *(uint *)((long)unaff_x19 + 0x170c);
		//               bVar3 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//               *(uint *)((long)unaff_x19 + 0x170c) = uVar5 + 1;
		//               uVar7 = (ulong)bVar3 | 0x100;
		//               bVar3 = *unaff_x25;
		//               *(char *)(unaff_x19[0x2e0] + (ulong)uVar5) = (char)(in_w8 + 0xfd);
		//               *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) =
		//                    *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) + 1;
		//               *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0x9c8) =
		//                    *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0x9c8) + 1;
		//               in_w9 = (int)unaff_x19[0x14];
		//               in_w11 = *(int *)((long)unaff_x19 + 0xac);
		//               in_w12 = *(int *)((long)unaff_x19 + 0x170c);
		//               in_w13 = (int)unaff_x19[0x2e1] + -1;
		//               in_w8 = *(int *)((long)unaff_x19 + 0xb4) - in_w9;
		//               goto code_r0x004e71c4;
		//             }
		//           }
		//         }
		//       }
		//       bVar3 = *(byte *)(unaff_x19[0xc] + uVar7);
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar5 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar5 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar5) = bVar3;
		//       *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0xd4) + 1;
		//       in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// }
	}

	// RVA: 0x4E71CC
	public bool get_IsCoverImageUpdated() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] SavedGameMetadataUpdate$$get_IsCoverImageUpdated @ 0x4E71CC
		// // public bool get_IsCoverImageUpdated() { }
		//
		// bool FUN_004e71cc(void)
		//
		// {
		//   char *pcVar1;
		//   char cVar2;
		//   byte bVar3;
		//   char cVar4;
		//   undefined1 in_ZR;
		//   uint in_w8;
		//   uint uVar5;
		//   undefined8 uVar6;
		//   int in_w9;
		//   ulong uVar7;
		//   long lVar8;
		//   long lVar9;
		//   int iVar10;
		//   char *pcVar11;
		//   char *pcVar12;
		//   char *pcVar13;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e71cc:
		//   *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//   *(int *)((long)unaff_x19 + 0xac) = in_w9;
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (!(bool)in_ZR) goto LAB_004e700c;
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
		//             uVar5 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar5 = 3;
		//             }
		//             if ((uVar5 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar5 | 2) == 2) goto LAB_004e735c;
		//             if (uVar5 != 1) goto LAB_004e73f0;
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
		//               uVar6 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)uVar6;
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 8);
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x10);
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x18);
		//                 lVar8 = unaff_x19[5];
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)uVar6;
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 8);
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x10);
		//                 lVar8 = unaff_x19[5];
		//                 lVar9 = unaff_x19[2];
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x18);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x10);
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)(uVar7 >> 8);
		//                 lVar8 = unaff_x19[5];
		//                 lVar9 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar8 + 1;
		//               *(char *)(lVar9 + lVar8) = (char)uVar7;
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
		//         uVar7 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//       }
		//       else {
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//         uVar7 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//           pcVar1 = (char *)(unaff_x19[0xc] + uVar7);
		//           cVar4 = pcVar1[-1];
		//           if (((cVar4 == *pcVar1) && (cVar4 == pcVar1[1])) &&
		//              (pcVar11 = pcVar1 + 2, cVar4 == *pcVar11)) {
		//             pcVar12 = (char *)(unaff_x19[0xc] + uVar7 + 10);
		//             do {
		//               iVar10 = (int)pcVar11;
		//               if (cVar4 != pcVar12[-7]) {
		//                 iVar10 = iVar10 + 1;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-6]) {
		//                 iVar10 = iVar10 + 2;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-5]) {
		//                 iVar10 = iVar10 + 3;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-4]) {
		//                 iVar10 = iVar10 + 4;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-3]) {
		//                 iVar10 = iVar10 + 5;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-2]) {
		//                 iVar10 = iVar10 + 6;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-1]) {
		//                 iVar10 = iVar10 + 7;
		//                 goto LAB_004e7138;
		//               }
		//               pcVar13 = pcVar12 + 8;
		//               cVar2 = *pcVar12;
		//             } while ((pcVar12 < pcVar1 + 0x102) &&
		//                     (pcVar11 = pcVar11 + 8, pcVar12 = pcVar13, cVar4 == cVar2));
		//             iVar10 = (int)pcVar13 + -8;
		// LAB_004e7138:
		//             uVar5 = unaff_w22 - ((int)(pcVar1 + 0x102) - iVar10);
		//             if (uVar5 <= in_w8) {
		//               in_w8 = uVar5;
		//             }
		//             *(uint *)(unaff_x19 + 0x14) = in_w8;
		//             if (2 < in_w8) {
		//               *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) =
		//                    unaff_w24;
		//               uVar5 = *(uint *)((long)unaff_x19 + 0x170c);
		//               bVar3 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//               *(uint *)((long)unaff_x19 + 0x170c) = uVar5 + 1;
		//               uVar7 = (ulong)bVar3 | 0x100;
		//               bVar3 = *unaff_x25;
		//               *(char *)(unaff_x19[0x2e0] + (ulong)uVar5) = (char)(in_w8 + 0xfd);
		//               *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) =
		//                    *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) + 1;
		//               *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0x9c8) =
		//                    *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0x9c8) + 1;
		//               in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//               in_w9 = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//               in_ZR = *(int *)((long)unaff_x19 + 0x170c) == (int)unaff_x19[0x2e1] + -1;
		//               goto code_r0x004e71cc;
		//             }
		//           }
		//         }
		//       }
		//       bVar3 = *(byte *)(unaff_x19[0xc] + uVar7);
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar5 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar5 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar5) = bVar3;
		//       *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0xd4) + 1;
		//       in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// }
	}

	// RVA: 0x4E71D4
	public byte[] get_UpdatedPngCoverImage() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] SavedGameMetadataUpdate$$get_UpdatedPngCoverImage @ 0x4E71D4
		// // public byte[] get_UpdatedPngCoverImage() { }
		//
		// bool FUN_004e71d4(void)
		//
		// {
		//   char *pcVar1;
		//   char cVar2;
		//   byte bVar3;
		//   char cVar4;
		//   undefined1 in_ZR;
		//   uint in_w8;
		//   uint uVar5;
		//   undefined8 uVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   long lVar9;
		//   int iVar10;
		//   char *pcVar11;
		//   char *pcVar12;
		//   char *pcVar13;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e71d4:
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//   if (!(bool)in_ZR) goto LAB_004e700c;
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
		//             uVar5 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar5 = 3;
		//             }
		//             if ((uVar5 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar5 | 2) == 2) goto LAB_004e735c;
		//             if (uVar5 != 1) goto LAB_004e73f0;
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
		//               uVar6 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)uVar6;
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 8);
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x10);
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x18);
		//                 lVar8 = unaff_x19[5];
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)uVar6;
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 8);
		//                 uVar6 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x10);
		//                 lVar8 = unaff_x19[5];
		//                 lVar9 = unaff_x19[2];
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x18);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar6 >> 0x10);
		//                 uVar7 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar8 = unaff_x19[5];
		//                 unaff_x19[5] = lVar8 + 1;
		//                 *(char *)(unaff_x19[2] + lVar8) = (char)(uVar7 >> 8);
		//                 lVar8 = unaff_x19[5];
		//                 lVar9 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar8 + 1;
		//               *(char *)(lVar9 + lVar8) = (char)uVar7;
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
		//         uVar7 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//       }
		//       else {
		//         *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//         uVar7 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//         if (*(uint *)((long)unaff_x19 + 0xac) != 0) {
		//           pcVar1 = (char *)(unaff_x19[0xc] + uVar7);
		//           cVar4 = pcVar1[-1];
		//           if (((cVar4 == *pcVar1) && (cVar4 == pcVar1[1])) &&
		//              (pcVar11 = pcVar1 + 2, cVar4 == *pcVar11)) {
		//             pcVar12 = (char *)(unaff_x19[0xc] + uVar7 + 10);
		//             do {
		//               iVar10 = (int)pcVar11;
		//               if (cVar4 != pcVar12[-7]) {
		//                 iVar10 = iVar10 + 1;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-6]) {
		//                 iVar10 = iVar10 + 2;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-5]) {
		//                 iVar10 = iVar10 + 3;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-4]) {
		//                 iVar10 = iVar10 + 4;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-3]) {
		//                 iVar10 = iVar10 + 5;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-2]) {
		//                 iVar10 = iVar10 + 6;
		//                 goto LAB_004e7138;
		//               }
		//               if (cVar4 != pcVar12[-1]) {
		//                 iVar10 = iVar10 + 7;
		//                 goto LAB_004e7138;
		//               }
		//               pcVar13 = pcVar12 + 8;
		//               cVar2 = *pcVar12;
		//             } while ((pcVar12 < pcVar1 + 0x102) &&
		//                     (pcVar11 = pcVar11 + 8, pcVar12 = pcVar13, cVar4 == cVar2));
		//             iVar10 = (int)pcVar13 + -8;
		// LAB_004e7138:
		//             uVar5 = unaff_w22 - ((int)(pcVar1 + 0x102) - iVar10);
		//             if (uVar5 <= in_w8) {
		//               in_w8 = uVar5;
		//             }
		//             *(uint *)(unaff_x19 + 0x14) = in_w8;
		//             if (2 < in_w8) {
		//               *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) =
		//                    unaff_w24;
		//               uVar5 = *(uint *)((long)unaff_x19 + 0x170c);
		//               bVar3 = *(byte *)(unaff_x23 + (ulong)(in_w8 + 0xfd & 0xff));
		//               *(uint *)((long)unaff_x19 + 0x170c) = uVar5 + 1;
		//               uVar7 = (ulong)bVar3 | 0x100;
		//               bVar3 = *unaff_x25;
		//               *(char *)(unaff_x19[0x2e0] + (ulong)uVar5) = (char)(in_w8 + 0xfd);
		//               *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) =
		//                    *(short *)((long)unaff_x19 + uVar7 * 4 + 0xd8) + 1;
		//               *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0x9c8) =
		//                    *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0x9c8) + 1;
		//               in_w8 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//               in_ZR = *(int *)((long)unaff_x19 + 0x170c) == (int)unaff_x19[0x2e1] + -1;
		//               *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//               *(int *)((long)unaff_x19 + 0xac) =
		//                    *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//               goto code_r0x004e71d4;
		//             }
		//           }
		//         }
		//       }
		//       bVar3 = *(byte *)(unaff_x19[0xc] + uVar7);
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//       uVar5 = *(uint *)((long)unaff_x19 + 0x170c);
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar5 + 1;
		//       *(byte *)(unaff_x19[0x2e0] + (ulong)uVar5) = bVar3;
		//       *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0xd4) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0xd4) + 1;
		//       in_w8 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//       *(uint *)((long)unaff_x19 + 0xb4) = in_w8;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// }
	}

	// RVA: 0x4E71DC
	public bool get_IsPlayedTimeUpdated() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] SavedGameMetadataUpdate$$get_IsPlayedTimeUpdated @ 0x4E71DC
		// // public bool get_IsPlayedTimeUpdated() { }
		//
		// bool thunk_FUN_004e7244(void)
		//
		// {
		//   char *pcVar1;
		//   char cVar2;
		//   byte bVar3;
		//   char cVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   undefined8 uVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   long lVar10;
		//   int iVar11;
		//   char *pcVar12;
		//   char *pcVar13;
		//   char *pcVar14;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// LAB_004e725c:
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
		//     uVar6 = *(uint *)((long)unaff_x19 + 0xb4);
		//     do {
		//       while (uVar6 < 0x103) {
		//         FUN_004e6334();
		//         uVar6 = *(uint *)((long)unaff_x19 + 0xb4);
		//         if ((unaff_w21 == 0) && (uVar6 < 0x103)) goto LAB_004e735c;
		//         if (uVar6 == 0) {
		//           *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//           if (unaff_w21 == 4) {
		//             FUN_004fe984();
		//             unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//             FUN_004e761c(*unaff_x19);
		//             uVar6 = 2;
		//             if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//               uVar6 = 3;
		//             }
		//             if ((uVar6 | 1) == 3) {
		//               *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//             }
		//             if ((uVar6 | 2) == 2) goto LAB_004e735c;
		//             if (uVar6 != 1) goto LAB_004e73f0;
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
		//               uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//               if ((int)unaff_x19[6] == 2) {
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)uVar7;
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 8);
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x10);
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x18);
		//                 lVar9 = unaff_x19[5];
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)uVar7;
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 8);
		//                 uVar7 = *(undefined8 *)(unaff_x20 + 0x10);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x10);
		//                 lVar9 = unaff_x19[5];
		//                 lVar10 = unaff_x19[2];
		//                 uVar8 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//               }
		//               else {
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x18);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)((ulong)uVar7 >> 0x10);
		//                 uVar8 = *(ulong *)(unaff_x20 + 0x60);
		//                 lVar9 = unaff_x19[5];
		//                 unaff_x19[5] = lVar9 + 1;
		//                 *(char *)(unaff_x19[2] + lVar9) = (char)(uVar8 >> 8);
		//                 lVar9 = unaff_x19[5];
		//                 lVar10 = unaff_x19[2];
		//               }
		//               unaff_x19[5] = lVar9 + 1;
		//               *(char *)(lVar10 + lVar9) = (char)uVar8;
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
		//         if (2 < uVar6) goto LAB_004e7048;
		//         uVar8 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		// LAB_004e71e0:
		//         bVar3 = *(byte *)(unaff_x19[0xc] + uVar8);
		//         *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//         uVar6 = *(uint *)((long)unaff_x19 + 0x170c);
		//         *(uint *)((long)unaff_x19 + 0x170c) = uVar6 + 1;
		//         *(byte *)(unaff_x19[0x2e0] + (ulong)uVar6) = bVar3;
		//         *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0xd4) =
		//              *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0xd4) + 1;
		//         uVar6 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//         *(uint *)((long)unaff_x19 + 0xb4) = uVar6;
		//         *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
		//         if (*(int *)((long)unaff_x19 + 0x170c) == (int)unaff_x19[0x2e1] + -1) goto LAB_004e725c;
		//       }
		//       *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//       uVar8 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//       if (*(uint *)((long)unaff_x19 + 0xac) == 0) goto LAB_004e71e0;
		//       pcVar1 = (char *)(unaff_x19[0xc] + uVar8);
		//       cVar4 = pcVar1[-1];
		//       if (((cVar4 != *pcVar1) || (cVar4 != pcVar1[1])) || (pcVar12 = pcVar1 + 2, cVar4 != *pcVar12))
		//       goto LAB_004e71e0;
		//       pcVar13 = (char *)(unaff_x19[0xc] + uVar8 + 10);
		//       do {
		//         iVar11 = (int)pcVar12;
		//         if (cVar4 != pcVar13[-7]) {
		//           iVar11 = iVar11 + 1;
		//           goto LAB_004e7138;
		//         }
		//         if (cVar4 != pcVar13[-6]) {
		//           iVar11 = iVar11 + 2;
		//           goto LAB_004e7138;
		//         }
		//         if (cVar4 != pcVar13[-5]) {
		//           iVar11 = iVar11 + 3;
		//           goto LAB_004e7138;
		//         }
		//         if (cVar4 != pcVar13[-4]) {
		//           iVar11 = iVar11 + 4;
		//           goto LAB_004e7138;
		//         }
		//         if (cVar4 != pcVar13[-3]) {
		//           iVar11 = iVar11 + 5;
		//           goto LAB_004e7138;
		//         }
		//         if (cVar4 != pcVar13[-2]) {
		//           iVar11 = iVar11 + 6;
		//           goto LAB_004e7138;
		//         }
		//         if (cVar4 != pcVar13[-1]) {
		//           iVar11 = iVar11 + 7;
		//           goto LAB_004e7138;
		//         }
		//         pcVar14 = pcVar13 + 8;
		//         cVar2 = *pcVar13;
		//       } while ((pcVar13 < pcVar1 + 0x102) &&
		//               (pcVar12 = pcVar12 + 8, pcVar13 = pcVar14, cVar4 == cVar2));
		//       iVar11 = (int)pcVar14 + -8;
		// LAB_004e7138:
		//       uVar5 = unaff_w22 - ((int)(pcVar1 + 0x102) - iVar11);
		//       if (uVar5 <= uVar6) {
		//         uVar6 = uVar5;
		//       }
		//       *(uint *)(unaff_x19 + 0x14) = uVar6;
		//       if (uVar6 < 3) goto LAB_004e71e0;
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24
		//       ;
		//       uVar5 = *(uint *)((long)unaff_x19 + 0x170c);
		//       bVar3 = *(byte *)(unaff_x23 + (ulong)(uVar6 + 0xfd & 0xff));
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar5 + 1;
		//       uVar8 = (ulong)bVar3 | 0x100;
		//       bVar3 = *unaff_x25;
		//       *(char *)(unaff_x19[0x2e0] + (ulong)uVar5) = (char)(uVar6 + 0xfd);
		//       *(short *)((long)unaff_x19 + uVar8 * 4 + 0xd8) =
		//            *(short *)((long)unaff_x19 + uVar8 * 4 + 0xd8) + 1;
		//       *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0x9c8) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0x9c8) + 1;
		//       uVar6 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//       *(uint *)((long)unaff_x19 + 0xb4) = uVar6;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//       *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// }
	}

	// RVA: 0x4E71E4
	public Nullable<TimeSpan> get_UpdatedPlayedTime() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] SavedGameMetadataUpdate$$get_UpdatedPlayedTime @ 0x4E71E4
		// // public Nullable<TimeSpan> get_UpdatedPlayedTime() { }
		//
		// bool FUN_004e71e4(long param_1)
		//
		// {
		//   char *pcVar1;
		//   char cVar2;
		//   byte bVar3;
		//   char cVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   undefined8 uVar7;
		//   ulong in_x9;
		//   long lVar8;
		//   ulong uVar9;
		//   long lVar10;
		//   int iVar11;
		//   char *pcVar12;
		//   char *pcVar13;
		//   char *pcVar14;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined2 unaff_w24;
		//   byte *unaff_x25;
		//
		// code_r0x004e71e4:
		//   bVar3 = *(byte *)(param_1 + (in_x9 & 0xffffffff));
		//   *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = 0;
		//   uVar6 = *(uint *)((long)unaff_x19 + 0x170c);
		//   *(uint *)((long)unaff_x19 + 0x170c) = uVar6 + 1;
		//   *(byte *)(unaff_x19[0x2e0] + (ulong)uVar6) = bVar3;
		//   *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0xd4) =
		//        *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0xd4) + 1;
		//   uVar6 = *(int *)((long)unaff_x19 + 0xb4) - 1;
		//   *(uint *)((long)unaff_x19 + 0xb4) = uVar6;
		//   *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + 1;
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
		//     uVar6 = *(uint *)((long)unaff_x19 + 0xb4);
		// LAB_004e700c:
		//     do {
		//       if (uVar6 < 0x103) {
		//         FUN_004e6334();
		//         uVar6 = *(uint *)((long)unaff_x19 + 0xb4);
		//         if ((unaff_w21 == 0) && (uVar6 < 0x103)) goto LAB_004e735c;
		//         if (uVar6 != 0) {
		//           *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//           if (2 < uVar6) goto LAB_004e7048;
		//           in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		// LAB_004e71e0:
		//           param_1 = unaff_x19[0xc];
		//           goto code_r0x004e71e4;
		//         }
		//         *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//         if (unaff_w21 == 4) {
		//           FUN_004fe984();
		//           unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//           FUN_004e761c(*unaff_x19);
		//           uVar6 = 2;
		//           if (*(int *)(*unaff_x19 + 0x20) != 0) {
		//             uVar6 = 3;
		//           }
		//           if ((uVar6 | 1) == 3) {
		//             *(undefined4 *)(unaff_x19 + 1) = 0x29a;
		//           }
		//           if ((uVar6 | 2) == 2) goto LAB_004e735c;
		//           if (uVar6 != 1) goto LAB_004e73f0;
		//         }
		//         else if (*(int *)((long)unaff_x19 + 0x170c) != 0) {
		//           FUN_004fe984();
		//           unaff_x19[0x13] = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//           FUN_004e761c(*unaff_x19);
		//           if (*(int *)(*unaff_x19 + 0x20) == 0) goto LAB_004e735c;
		//         }
		//         if (unaff_w21 != 5) {
		//           if (unaff_w21 == 1) {
		//             FUN_004fe8bc();
		//           }
		//           else {
		//             FUN_004fe698();
		//             if (unaff_w21 == 3) {
		//               *(undefined2 *)(unaff_x19[0xf] + (ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) * 2) =
		//                    0;
		//               memset((void *)unaff_x19[0xf],0,(ulong)(*(int *)((long)unaff_x19 + 0x84) - 1) << 1);
		//               if (*(int *)((long)unaff_x19 + 0xb4) == 0) {
		//                 *(undefined4 *)((long)unaff_x19 + 0xac) = 0;
		//                 unaff_x19[0x13] = 0;
		//                 *(undefined4 *)((long)unaff_x19 + 0x172c) = 0;
		//               }
		//             }
		//           }
		//         }
		//         FUN_004e761c();
		//         if (*(int *)(unaff_x20 + 0x20) != 0) {
		// LAB_004e73f0:
		//           if (unaff_w21 != 4) {
		//             return false;
		//           }
		//           if (0 < (int)unaff_x19[6]) {
		//             uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//             if ((int)unaff_x19[6] == 2) {
		//               lVar8 = unaff_x19[5];
		//               unaff_x19[5] = lVar8 + 1;
		//               *(char *)(unaff_x19[2] + lVar8) = (char)uVar7;
		//               uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//               lVar8 = unaff_x19[5];
		//               unaff_x19[5] = lVar8 + 1;
		//               *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar7 >> 8);
		//               uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//               lVar8 = unaff_x19[5];
		//               unaff_x19[5] = lVar8 + 1;
		//               *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar7 >> 0x10);
		//               uVar7 = *(undefined8 *)(unaff_x20 + 0x60);
		//               lVar8 = unaff_x19[5];
		//               unaff_x19[5] = lVar8 + 1;
		//               *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar7 >> 0x18);
		//               lVar8 = unaff_x19[5];
		//               uVar7 = *(undefined8 *)(unaff_x20 + 0x10);
		//               unaff_x19[5] = lVar8 + 1;
		//               *(char *)(unaff_x19[2] + lVar8) = (char)uVar7;
		//               uVar7 = *(undefined8 *)(unaff_x20 + 0x10);
		//               lVar8 = unaff_x19[5];
		//               unaff_x19[5] = lVar8 + 1;
		//               *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar7 >> 8);
		//               uVar7 = *(undefined8 *)(unaff_x20 + 0x10);
		//               lVar8 = unaff_x19[5];
		//               unaff_x19[5] = lVar8 + 1;
		//               *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar7 >> 0x10);
		//               lVar8 = unaff_x19[5];
		//               lVar10 = unaff_x19[2];
		//               uVar9 = *(ulong *)(unaff_x20 + 0x10) >> 0x18;
		//             }
		//             else {
		//               lVar8 = unaff_x19[5];
		//               unaff_x19[5] = lVar8 + 1;
		//               *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar7 >> 0x18);
		//               lVar8 = unaff_x19[5];
		//               unaff_x19[5] = lVar8 + 1;
		//               *(char *)(unaff_x19[2] + lVar8) = (char)((ulong)uVar7 >> 0x10);
		//               uVar9 = *(ulong *)(unaff_x20 + 0x60);
		//               lVar8 = unaff_x19[5];
		//               unaff_x19[5] = lVar8 + 1;
		//               *(char *)(unaff_x19[2] + lVar8) = (char)(uVar9 >> 8);
		//               lVar8 = unaff_x19[5];
		//               lVar10 = unaff_x19[2];
		//             }
		//             unaff_x19[5] = lVar8 + 1;
		//             *(char *)(lVar10 + lVar8) = (char)uVar9;
		//             FUN_004e761c();
		//             if (0 < (int)unaff_x19[6]) {
		//               *(int *)(unaff_x19 + 6) = -(int)unaff_x19[6];
		//             }
		//             return unaff_x19[5] == 0;
		//           }
		//           return true;
		//         }
		//         goto LAB_004e7400;
		//       }
		//       *(undefined4 *)(unaff_x19 + 0x14) = 0;
		// LAB_004e7048:
		//       in_x9 = (ulong)*(uint *)((long)unaff_x19 + 0xac);
		//       if (*(uint *)((long)unaff_x19 + 0xac) == 0) goto LAB_004e71e0;
		//       pcVar1 = (char *)(unaff_x19[0xc] + in_x9);
		//       cVar4 = pcVar1[-1];
		//       if (((cVar4 != *pcVar1) || (cVar4 != pcVar1[1])) || (pcVar12 = pcVar1 + 2, cVar4 != *pcVar12))
		//       goto LAB_004e71e0;
		//       pcVar13 = (char *)(unaff_x19[0xc] + in_x9 + 10);
		//       do {
		//         iVar11 = (int)pcVar12;
		//         if (cVar4 != pcVar13[-7]) {
		//           iVar11 = iVar11 + 1;
		//           goto LAB_004e7138;
		//         }
		//         if (cVar4 != pcVar13[-6]) {
		//           iVar11 = iVar11 + 2;
		//           goto LAB_004e7138;
		//         }
		//         if (cVar4 != pcVar13[-5]) {
		//           iVar11 = iVar11 + 3;
		//           goto LAB_004e7138;
		//         }
		//         if (cVar4 != pcVar13[-4]) {
		//           iVar11 = iVar11 + 4;
		//           goto LAB_004e7138;
		//         }
		//         if (cVar4 != pcVar13[-3]) {
		//           iVar11 = iVar11 + 5;
		//           goto LAB_004e7138;
		//         }
		//         if (cVar4 != pcVar13[-2]) {
		//           iVar11 = iVar11 + 6;
		//           goto LAB_004e7138;
		//         }
		//         if (cVar4 != pcVar13[-1]) {
		//           iVar11 = iVar11 + 7;
		//           goto LAB_004e7138;
		//         }
		//         pcVar14 = pcVar13 + 8;
		//         cVar2 = *pcVar13;
		//       } while ((pcVar13 < pcVar1 + 0x102) &&
		//               (pcVar12 = pcVar12 + 8, pcVar13 = pcVar14, cVar4 == cVar2));
		//       iVar11 = (int)pcVar14 + -8;
		// LAB_004e7138:
		//       uVar5 = unaff_w22 - ((int)(pcVar1 + 0x102) - iVar11);
		//       if (uVar5 <= uVar6) {
		//         uVar6 = uVar5;
		//       }
		//       *(uint *)(unaff_x19 + 0x14) = uVar6;
		//       if (uVar6 < 3) goto LAB_004e71e0;
		//       *(undefined2 *)(unaff_x19[0x2e2] + (ulong)*(uint *)((long)unaff_x19 + 0x170c) * 2) = unaff_w24
		//       ;
		//       uVar5 = *(uint *)((long)unaff_x19 + 0x170c);
		//       bVar3 = *(byte *)(unaff_x23 + (ulong)(uVar6 + 0xfd & 0xff));
		//       *(uint *)((long)unaff_x19 + 0x170c) = uVar5 + 1;
		//       uVar9 = (ulong)bVar3 | 0x100;
		//       bVar3 = *unaff_x25;
		//       *(char *)(unaff_x19[0x2e0] + (ulong)uVar5) = (char)(uVar6 + 0xfd);
		//       *(short *)((long)unaff_x19 + uVar9 * 4 + 0xd8) =
		//            *(short *)((long)unaff_x19 + uVar9 * 4 + 0xd8) + 1;
		//       *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0x9c8) =
		//            *(short *)((long)unaff_x19 + (ulong)bVar3 * 4 + 0x9c8) + 1;
		//       uVar6 = *(int *)((long)unaff_x19 + 0xb4) - (int)unaff_x19[0x14];
		//       *(uint *)((long)unaff_x19 + 0xb4) = uVar6;
		//       *(int *)((long)unaff_x19 + 0xac) = *(int *)((long)unaff_x19 + 0xac) + (int)unaff_x19[0x14];
		//       *(undefined4 *)(unaff_x19 + 0x14) = 0;
		//     } while (*(int *)((long)unaff_x19 + 0x170c) != (int)unaff_x19[0x2e1] + -1);
		//   } while( true );
		// }
	}
}
}
