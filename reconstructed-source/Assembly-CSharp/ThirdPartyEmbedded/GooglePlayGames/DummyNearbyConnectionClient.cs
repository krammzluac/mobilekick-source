// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4195 | Namespace: GooglePlayGames.BasicApi.Nearby | Type: DummyNearbyConnectionClient
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Nearby
{
public class DummyNearbyConnectionClient : INearbyConnectionClient
{
	// Methods

	// RVA: 0xA26404
	public int MaxUnreliableMessagePayloadLength() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$MaxUnreliableMessagePayloadLength @ 0xA26404
		// // public int MaxUnreliableMessagePayloadLength() { }
		//
		// void FUN_00a26404(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long *unaff_x19;
		//   long lVar5;
		//   long *unaff_x20;
		//   long lVar6;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   undefined8 unaff_x23;
		//   undefined8 unaff_x25;
		//   long *unaff_x27;
		//   int iVar7;
		//
		//   unaff_x22[4] = unaff_x21;
		//   lVar1 = FUN_00a22e68();
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x22 + 0x40)), lVar2 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(unaff_x22 + 3) < 2) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x22[5] = lVar1;
		//   lVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144c480);
		//   FUN_00a269e4();
		//   iVar7 = 0;
		//   while( true ) {
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar4 = FUN_00a25964(unaff_x25,0);
		//     if ((uVar4 & 1) == 0) {
		//       if ((int)unaff_x22[3] == 0) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       lVar2 = unaff_x22[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = FUN_00a25964(lVar2,1);
		//       if ((uVar4 & 1) != 0) {
		//         uVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01421870);
		//         FUN_009e6fa8(uVar3,*(undefined8 *)PTR_DAT_014380b8,0);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,*(undefined8 *)PTR_DAT_01442750);
		//       }
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       lVar2 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       lVar5 = unaff_x19[5];
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_x20[3] == 0) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       lVar6 = unaff_x20[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_00a2445c(lVar5,lVar6);
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00a27a08(lVar1,lVar2,uVar3);
		//       return;
		//     }
		//     if (1 < iVar7) {
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       lVar2 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       lVar5 = unaff_x19[5];
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_x20[3] == 0) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       lVar6 = unaff_x20[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_00a2445c(lVar5,lVar6);
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar2 = FUN_00a27a08(lVar1,lVar2,uVar3);
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       lVar5 = unaff_x19[5];
		//       if ((lVar5 != 0) &&
		//          (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x19 + 0x40)), lVar6 == 0)) {
		//         uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       if ((int)unaff_x19[3] == 0) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       unaff_x19[4] = lVar5;
		//       if ((lVar2 != 0) &&
		//          (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*unaff_x19 + 0x40)), lVar5 == 0)) {
		//         uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       unaff_x19[5] = lVar2;
		//     }
		//     lVar2 = FUN_00a23b50(unaff_x23,unaff_x25);
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     lVar5 = unaff_x20[5];
		//     if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0)
		//        ) {
		//       uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if ((int)unaff_x20[3] == 0) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     unaff_x20[4] = lVar5;
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar2 + 0x18) == 0) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     lVar5 = *(long *)(lVar2 + 0x20);
		//     if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0)
		//        ) {
		//       uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     unaff_x20[5] = lVar5;
		//     if (*(uint *)(unaff_x22 + 3) < 2) break;
		//     lVar5 = unaff_x22[5];
		//     if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x22 + 0x40)), lVar6 == 0)
		//        ) {
		//       uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if ((int)unaff_x22[3] == 0) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     unaff_x22[4] = lVar5;
		//     if (*(uint *)(lVar2 + 0x18) < 2) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     lVar5 = *(long *)(lVar2 + 0x28);
		//     if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x22 + 0x40)), lVar6 == 0)
		//        ) {
		//       uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*(uint *)(unaff_x22 + 3) < 2) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     unaff_x22[5] = lVar5;
		//     if (*(uint *)(lVar2 + 0x18) < 2) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     iVar7 = iVar7 + 1;
		//     unaff_x23 = unaff_x25;
		//     unaff_x25 = *(undefined8 *)(lVar2 + 0x28);
		//   }
		//   uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar3,0,0);
		// }
	}

	// RVA: 0xA2640C
	public int MaxReliableMessagePayloadLength() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$MaxReliableMessagePayloadLength @ 0xA2640C
		// // public int MaxReliableMessagePayloadLength() { }
		//
		// void FUN_00a2640c(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *unaff_x19;
		//   long lVar4;
		//   long *unaff_x20;
		//   long lVar5;
		//   long *unaff_x22;
		//   long lVar6;
		//   undefined8 unaff_x23;
		//   undefined8 unaff_x25;
		//   long *unaff_x27;
		//   int iVar7;
		//
		//   if ((param_1 != 0) &&
		//      (lVar1 = FUN_0052cb94(param_1,*(undefined8 *)(*unaff_x22 + 0x40)), lVar1 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(unaff_x22 + 3) < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x22[5] = param_1;
		//   lVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144c480);
		//   FUN_00a269e4();
		//   iVar7 = 0;
		//   while( true ) {
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar3 = FUN_00a25964(unaff_x25,0);
		//     if ((uVar3 & 1) == 0) {
		//       if ((int)unaff_x22[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar6 = unaff_x22[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_00a25964(lVar6,1);
		//       if ((uVar3 & 1) != 0) {
		//         uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01421870);
		//         FUN_009e6fa8(uVar2,*(undefined8 *)PTR_DAT_014380b8,0);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_01442750);
		//       }
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar6 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar4 = unaff_x19[5];
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_x20[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar5 = unaff_x20[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_00a2445c(lVar4,lVar5);
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00a27a08(lVar1,lVar6,uVar2);
		//       return;
		//     }
		//     if (1 < iVar7) {
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar6 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar4 = unaff_x19[5];
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_x20[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar5 = unaff_x20[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_00a2445c(lVar4,lVar5);
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = FUN_00a27a08(lVar1,lVar6,uVar2);
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar4 = unaff_x19[5];
		//       if ((lVar4 != 0) &&
		//          (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x19 + 0x40)), lVar5 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       unaff_x19[4] = lVar4;
		//       if ((lVar6 != 0) &&
		//          (lVar4 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x19 + 0x40)), lVar4 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       unaff_x19[5] = lVar6;
		//     }
		//     lVar6 = FUN_00a23b50(unaff_x23,unaff_x25);
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar4 = unaff_x20[5];
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)unaff_x20[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x20[4] = lVar4;
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar6 + 0x18) == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar4 = *(long *)(lVar6 + 0x20);
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x20[5] = lVar4;
		//     if (*(uint *)(unaff_x22 + 3) < 2) break;
		//     lVar4 = unaff_x22[5];
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x22 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)unaff_x22[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x22[4] = lVar4;
		//     if (*(uint *)(lVar6 + 0x18) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar4 = *(long *)(lVar6 + 0x28);
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x22 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x22 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x22[5] = lVar4;
		//     if (*(uint *)(lVar6 + 0x18) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     iVar7 = iVar7 + 1;
		//     unaff_x23 = unaff_x25;
		//     unaff_x25 = *(undefined8 *)(lVar6 + 0x28);
		//   }
		//   uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,0);
		// }
	}

	// RVA: 0xA26414
	public void SendReliable(List<string> recipientEndpointIds, byte[] payload) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$SendReliable @ 0xA26414
		// // public void SendReliable(List<string> recipientEndpointIds, byte[] payload) { }
		//
		// void FUN_00a26414(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *unaff_x19;
		//   long lVar4;
		//   long *unaff_x20;
		//   long lVar5;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   long lVar6;
		//   undefined8 unaff_x23;
		//   undefined8 unaff_x25;
		//   long *unaff_x27;
		//   int iVar7;
		//
		//   lVar1 = FUN_0052cb94();
		//   if (lVar1 == 0) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(unaff_x22 + 3) < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x22[5] = unaff_x21;
		//   lVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144c480);
		//   FUN_00a269e4();
		//   iVar7 = 0;
		//   while( true ) {
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar3 = FUN_00a25964(unaff_x25,0);
		//     if ((uVar3 & 1) == 0) {
		//       if ((int)unaff_x22[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar6 = unaff_x22[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_00a25964(lVar6,1);
		//       if ((uVar3 & 1) != 0) {
		//         uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01421870);
		//         FUN_009e6fa8(uVar2,*(undefined8 *)PTR_DAT_014380b8,0);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_01442750);
		//       }
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar6 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar4 = unaff_x19[5];
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_x20[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar5 = unaff_x20[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_00a2445c(lVar4,lVar5);
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00a27a08(lVar1,lVar6,uVar2);
		//       return;
		//     }
		//     if (1 < iVar7) {
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar6 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar4 = unaff_x19[5];
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_x20[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar5 = unaff_x20[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_00a2445c(lVar4,lVar5);
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = FUN_00a27a08(lVar1,lVar6,uVar2);
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar4 = unaff_x19[5];
		//       if ((lVar4 != 0) &&
		//          (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x19 + 0x40)), lVar5 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       unaff_x19[4] = lVar4;
		//       if ((lVar6 != 0) &&
		//          (lVar4 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x19 + 0x40)), lVar4 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       unaff_x19[5] = lVar6;
		//     }
		//     lVar6 = FUN_00a23b50(unaff_x23,unaff_x25);
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar4 = unaff_x20[5];
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)unaff_x20[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x20[4] = lVar4;
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar6 + 0x18) == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar4 = *(long *)(lVar6 + 0x20);
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x20[5] = lVar4;
		//     if (*(uint *)(unaff_x22 + 3) < 2) break;
		//     lVar4 = unaff_x22[5];
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x22 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)unaff_x22[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x22[4] = lVar4;
		//     if (*(uint *)(lVar6 + 0x18) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar4 = *(long *)(lVar6 + 0x28);
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x22 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x22 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x22[5] = lVar4;
		//     if (*(uint *)(lVar6 + 0x18) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     iVar7 = iVar7 + 1;
		//     unaff_x23 = unaff_x25;
		//     unaff_x25 = *(undefined8 *)(lVar6 + 0x28);
		//   }
		//   uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,0);
		// }
	}

	// RVA: 0xA26480
	public void SendUnreliable(List<string> recipientEndpointIds, byte[] payload) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$SendUnreliable @ 0xA26480
		// // public void SendUnreliable(List<string> recipientEndpointIds, byte[] payload) { }
		//
		// void FUN_00a26480(void)
		//
		// {
		//   char in_NG;
		//   char in_OV;
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x22;
		//   undefined8 unaff_x23;
		//   undefined8 unaff_x24;
		//   long lVar3;
		//   long lVar4;
		//   long *unaff_x27;
		//   long lVar5;
		//   int unaff_w28;
		//   long in_stack_00000008;
		//
		//   while( true ) {
		//     if (in_NG == in_OV) {
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar1,0,0);
		//       }
		//       lVar3 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar1,0,0);
		//       }
		//       lVar4 = unaff_x19[5];
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_x20[3] == 0) {
		//         uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar1,0,0);
		//       }
		//       lVar5 = unaff_x20[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar1 = FUN_00a2445c(lVar4,lVar5);
		//       if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_00a27a08(in_stack_00000008,lVar3,uVar1);
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar1,0,0);
		//       }
		//       lVar4 = unaff_x19[5];
		//       if ((lVar4 != 0) &&
		//          (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x19 + 0x40)), lVar5 == 0)) {
		//         uVar1 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar1,0,0);
		//       }
		//       if ((int)unaff_x19[3] == 0) {
		//         uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar1,0,0);
		//       }
		//       unaff_x19[4] = lVar4;
		//       if ((lVar3 != 0) &&
		//          (lVar4 = FUN_0052cb94(lVar3,*(undefined8 *)(*unaff_x19 + 0x40)), lVar4 == 0)) {
		//         uVar1 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar1,0,0);
		//       }
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar1,0,0);
		//       }
		//       unaff_x19[5] = lVar3;
		//     }
		//     lVar3 = FUN_00a23b50(unaff_x23,unaff_x24);
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     lVar4 = unaff_x20[5];
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar1 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     if ((int)unaff_x20[3] == 0) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     unaff_x20[4] = lVar4;
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar3 + 0x18) == 0) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     lVar4 = *(long *)(lVar3 + 0x20);
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar1 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     unaff_x20[5] = lVar4;
		//     if (*(uint *)(unaff_x22 + 3) < 2) break;
		//     lVar4 = unaff_x22[5];
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x22 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar1 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     if ((int)unaff_x22[3] == 0) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     unaff_x22[4] = lVar4;
		//     if (*(uint *)(lVar3 + 0x18) < 2) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     lVar4 = *(long *)(lVar3 + 0x28);
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x22 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar1 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     if (*(uint *)(unaff_x22 + 3) < 2) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     unaff_x22[5] = lVar4;
		//     if (*(uint *)(lVar3 + 0x18) < 2) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     uVar1 = *(undefined8 *)(lVar3 + 0x28);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_00a25964(uVar1,0);
		//     if ((uVar2 & 1) == 0) {
		//       if ((int)unaff_x22[3] == 0) {
		//         uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar1,0,0);
		//       }
		//       lVar3 = unaff_x22[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_00a25964(lVar3,1);
		//       if ((uVar2 & 1) != 0) {
		//         uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01421870);
		//         FUN_009e6fa8(uVar1,*(undefined8 *)PTR_DAT_014380b8,0);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_01442750);
		//       }
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar1,0,0);
		//       }
		//       lVar3 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar1,0,0);
		//       }
		//       lVar4 = unaff_x19[5];
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_x20[3] == 0) {
		//         uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar1,0,0);
		//       }
		//       lVar5 = unaff_x20[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar1 = FUN_00a2445c(lVar4,lVar5);
		//       if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00a27a08(in_stack_00000008,lVar3,uVar1);
		//       return;
		//     }
		//     in_OV = SBORROW4(unaff_w28 + 1,2);
		//     in_NG = unaff_w28 + -1 < 0;
		//     unaff_x23 = unaff_x24;
		//     unaff_x24 = uVar1;
		//     unaff_w28 = unaff_w28 + 1;
		//   }
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA264EC
	public void StartAdvertising(string name, List<string> appIdentifiers, Nullable<TimeSpan> advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$StartAdvertising @ 0xA264EC
		// // public void StartAdvertising(string name, List<string> appIdentifiers, Nullable<TimeSpan> advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback) { }
		//
		// void thunk_FUN_0051e99c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0xA2658C
	public void StopAdvertising() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$StopAdvertising @ 0xA2658C
		// // public void StopAdvertising() { }
		//
		// void thunk_FUN_0051e99c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0xA265F8
	public void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$SendConnectionRequest @ 0xA265F8
		// // public void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener) { }
		//
		// void FUN_00a265f8(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x22;
		//   undefined8 unaff_x24;
		//   long lVar5;
		//   long *unaff_x27;
		//   int unaff_w28;
		//   long in_stack_00000008;
		//
		//   while( true ) {
		//     uVar2 = unaff_x24;
		//     lVar1 = FUN_00a23b50(param_1,uVar2);
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar5 = unaff_x20[5];
		//     if ((lVar5 != 0) && (lVar3 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)unaff_x20[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x20[4] = lVar5;
		//     if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar1 + 0x18) == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar5 = *(long *)(lVar1 + 0x20);
		//     if ((lVar5 != 0) && (lVar3 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x20[5] = lVar5;
		//     if (*(uint *)(unaff_x22 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar5 = unaff_x22[5];
		//     if ((lVar5 != 0) && (lVar3 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x22 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)unaff_x22[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x22[4] = lVar5;
		//     if (*(uint *)(lVar1 + 0x18) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar5 = *(long *)(lVar1 + 0x28);
		//     if ((lVar5 != 0) && (lVar3 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x22 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x22 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x22[5] = lVar5;
		//     if (*(uint *)(lVar1 + 0x18) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x24 = *(undefined8 *)(lVar1 + 0x28);
		//     unaff_w28 = unaff_w28 + 1;
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar4 = FUN_00a25964(unaff_x24,0);
		//     if ((uVar4 & 1) == 0) break;
		//     param_1 = uVar2;
		//     if (1 < unaff_w28) {
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar1 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar5 = unaff_x19[5];
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_x20[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar3 = unaff_x20[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_00a2445c(lVar5,lVar3);
		//       if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar1 = FUN_00a27a08(in_stack_00000008,lVar1,uVar2);
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar5 = unaff_x19[5];
		//       if ((lVar5 != 0) &&
		//          (lVar3 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x19 + 0x40)), lVar3 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       unaff_x19[4] = lVar5;
		//       if ((lVar1 != 0) &&
		//          (lVar5 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x19 + 0x40)), lVar5 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       unaff_x19[5] = lVar1;
		//     }
		//   }
		//   if ((int)unaff_x22[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar1 = unaff_x22[4];
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = FUN_00a25964(lVar1,1);
		//   if ((uVar4 & 1) != 0) {
		//     uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01421870);
		//     FUN_009e6fa8(uVar2,*(undefined8 *)PTR_DAT_014380b8,0);
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_01442750);
		//   }
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uint)unaff_x19[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar1 = unaff_x19[4];
		//   if ((uint)unaff_x19[3] < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar5 = unaff_x19[5];
		//   if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((int)unaff_x20[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar3 = unaff_x20[4];
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_00a2445c(lVar5,lVar3);
		//   if (in_stack_00000008 != 0) {
		//     FUN_00a27a08(in_stack_00000008,lVar1,uVar2);
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA266E4
	public void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$AcceptConnectionRequest @ 0xA266E4
		// // public void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener) { }
		//
		// void FUN_00a266e4(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long lVar5;
		//   long *unaff_x22;
		//   long unaff_x23;
		//   undefined8 unaff_x24;
		//   long lVar6;
		//   long *unaff_x27;
		//   int unaff_w28;
		//   long in_stack_00000008;
		//
		//   while( true ) {
		//     if (*(uint *)(unaff_x22 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar6 = unaff_x22[5];
		//     if ((lVar6 != 0) && (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x22 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)unaff_x22[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x22[4] = lVar6;
		//     if (*(uint *)(unaff_x23 + 0x18) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar6 = *(long *)(unaff_x23 + 0x28);
		//     if ((lVar6 != 0) && (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x22 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x22 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x22[5] = lVar6;
		//     if (*(uint *)(unaff_x23 + 0x18) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     uVar2 = *(undefined8 *)(unaff_x23 + 0x28);
		//     unaff_w28 = unaff_w28 + 1;
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar4 = FUN_00a25964(uVar2,0);
		//     if ((uVar4 & 1) == 0) break;
		//     if (1 < unaff_w28) {
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar6 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar3 = unaff_x19[5];
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_x20[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar5 = unaff_x20[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar1 = FUN_00a2445c(lVar3,lVar5);
		//       if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = FUN_00a27a08(in_stack_00000008,lVar6,uVar1);
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar3 = unaff_x19[5];
		//       if ((lVar3 != 0) &&
		//          (lVar5 = FUN_0052cb94(lVar3,*(undefined8 *)(*unaff_x19 + 0x40)), lVar5 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       unaff_x19[4] = lVar3;
		//       if ((lVar6 != 0) &&
		//          (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x19 + 0x40)), lVar3 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       unaff_x19[5] = lVar6;
		//     }
		//     unaff_x23 = FUN_00a23b50(unaff_x24,uVar2);
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar6 = unaff_x20[5];
		//     if ((lVar6 != 0) && (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x20 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)unaff_x20[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x20[4] = lVar6;
		//     if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(unaff_x23 + 0x18) == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar6 = *(long *)(unaff_x23 + 0x20);
		//     if ((lVar6 != 0) && (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x20 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x20[5] = lVar6;
		//     unaff_x24 = uVar2;
		//   }
		//   if ((int)unaff_x22[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar6 = unaff_x22[4];
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = FUN_00a25964(lVar6,1);
		//   if ((uVar4 & 1) != 0) {
		//     uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01421870);
		//     FUN_009e6fa8(uVar2,*(undefined8 *)PTR_DAT_014380b8,0);
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_01442750);
		//   }
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uint)unaff_x19[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar6 = unaff_x19[4];
		//   if ((uint)unaff_x19[3] < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar3 = unaff_x19[5];
		//   if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((int)unaff_x20[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar5 = unaff_x20[4];
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_00a2445c(lVar3,lVar5);
		//   if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a27a08(in_stack_00000008,lVar6,uVar2);
		//   return;
		// }
	}

	// RVA: 0xA26750
	public void StartDiscovery(string serviceId, Nullable<TimeSpan> advertisingTimeout, IDiscoveryListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$StartDiscovery @ 0xA26750
		// // public void StartDiscovery(string serviceId, Nullable<TimeSpan> advertisingTimeout, IDiscoveryListener listener) { }
		//
		// void FUN_00a26750(void)
		//
		// {
		//   undefined1 in_ZR;
		//   undefined1 in_CY;
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long lVar5;
		//   long *unaff_x22;
		//   long unaff_x23;
		//   undefined8 unaff_x24;
		//   long lVar6;
		//   long *unaff_x27;
		//   int unaff_w28;
		//   long in_stack_00000008;
		//
		//   while( true ) {
		//     if (!(bool)in_CY || (bool)in_ZR) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar6 = *(long *)(unaff_x23 + 0x28);
		//     if ((lVar6 != 0) && (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x22 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x22 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x22[5] = lVar6;
		//     if (*(uint *)(unaff_x23 + 0x18) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     uVar2 = *(undefined8 *)(unaff_x23 + 0x28);
		//     unaff_w28 = unaff_w28 + 1;
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar4 = FUN_00a25964(uVar2,0);
		//     if ((uVar4 & 1) == 0) {
		//       if ((int)unaff_x22[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar6 = unaff_x22[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = FUN_00a25964(lVar6,1);
		//       if ((uVar4 & 1) != 0) {
		//         uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01421870);
		//         FUN_009e6fa8(uVar2,*(undefined8 *)PTR_DAT_014380b8,0);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_01442750);
		//       }
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar6 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar3 = unaff_x19[5];
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_x20[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar5 = unaff_x20[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_00a2445c(lVar3,lVar5);
		//       if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00a27a08(in_stack_00000008,lVar6,uVar2);
		//       return;
		//     }
		//     if (1 < unaff_w28) {
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar6 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar3 = unaff_x19[5];
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_x20[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar5 = unaff_x20[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar1 = FUN_00a2445c(lVar3,lVar5);
		//       if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = FUN_00a27a08(in_stack_00000008,lVar6,uVar1);
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar3 = unaff_x19[5];
		//       if ((lVar3 != 0) &&
		//          (lVar5 = FUN_0052cb94(lVar3,*(undefined8 *)(*unaff_x19 + 0x40)), lVar5 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       unaff_x19[4] = lVar3;
		//       if ((lVar6 != 0) &&
		//          (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x19 + 0x40)), lVar3 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       unaff_x19[5] = lVar6;
		//     }
		//     unaff_x23 = FUN_00a23b50(unaff_x24,uVar2);
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar6 = unaff_x20[5];
		//     if ((lVar6 != 0) && (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x20 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)unaff_x20[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x20[4] = lVar6;
		//     if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(unaff_x23 + 0x18) == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar6 = *(long *)(unaff_x23 + 0x20);
		//     if ((lVar6 != 0) && (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x20 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x20[5] = lVar6;
		//     if (*(uint *)(unaff_x22 + 3) < 2) break;
		//     lVar6 = unaff_x22[5];
		//     if ((lVar6 != 0) && (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x22 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)unaff_x22[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x22[4] = lVar6;
		//     in_CY = *(int *)(unaff_x23 + 0x18) != 0;
		//     in_ZR = *(int *)(unaff_x23 + 0x18) == 1;
		//     unaff_x24 = uVar2;
		//   }
		//   uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,0);
		// }
	}

	// RVA: 0xA267BC
	public void StopDiscovery(string serviceId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$StopDiscovery @ 0xA267BC
		// // public void StopDiscovery(string serviceId) { }
		//
		// void FUN_00a267bc(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA26828
	public void RejectConnectionRequest(string requestingEndpointId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$RejectConnectionRequest @ 0xA26828
		// // public void RejectConnectionRequest(string requestingEndpointId) { }
		//
		// void FUN_00a26828(long param_1)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   uint in_w8;
		//   uint uVar3;
		//   long unaff_x19;
		//   undefined8 uVar4;
		//   long unaff_x20;
		//   undefined8 uVar5;
		//   long *unaff_x27;
		//   long in_stack_00000008;
		//
		//   if (((in_w8 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00a25964();
		//   if ((uVar1 & 1) != 0) {
		//     uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01421870);
		//     FUN_009e6fa8(uVar2,*(undefined8 *)PTR_DAT_014380b8,0);
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_01442750);
		//   }
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = (uint)*(undefined8 *)(unaff_x19 + 0x18);
		//   if (uVar3 == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   uVar2 = *(undefined8 *)(unaff_x19 + 0x20);
		//   if (uVar3 < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x28);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(unaff_x20 + 0x18) == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   uVar5 = *(undefined8 *)(unaff_x20 + 0x20);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = FUN_00a2445c(uVar4,uVar5);
		//   if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a27a08(in_stack_00000008,uVar2,uVar4);
		//   return;
		// }
	}

	// RVA: 0xA26894
	public void DisconnectFromEndpoint(string remoteEndpointId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$DisconnectFromEndpoint @ 0xA26894
		// // public void DisconnectFromEndpoint(string remoteEndpointId) { }
		//
		// void FUN_00a26894(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA26900
	public void StopAllConnections() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$StopAllConnections @ 0xA26900
		// // public void StopAllConnections() { }
		//
		// void FUN_00a26900(void)
		//
		// {
		//   FUN_00a27a08();
		//   return;
		// }
	}

	// RVA: 0xA2696C
	public string LocalEndpointId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$LocalEndpointId @ 0xA2696C
		// // public string LocalEndpointId() { }
		//
		// void FUN_00a2696c(undefined8 param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   long lVar1;
		//
		//   if ((DAT_014f0ff9 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01423ff0);
		//     DAT_014f0ff9 = 1;
		//   }
		//   lVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144c480);
		//   FUN_00a269e4(lVar1,param_3);
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a26aec(lVar1,param_1,param_2);
		//   return;
		// }
	}

	// RVA: 0xA269BC
	public string LocalDeviceId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$LocalDeviceId @ 0xA269BC
		// // public string LocalDeviceId() { }
		//
		// void FUN_00a269bc(void)
		//
		// {
		//   long unaff_x22;
		//
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a26aec();
		//   return;
		// }
	}

	// RVA: 0xA26A04
	public string GetAppBundleId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$GetAppBundleId @ 0xA26A04
		// // public string GetAppBundleId() { }
		//
		// void FUN_00a26a04(ulong param_1)
		//
		// {
		//   undefined8 uVar1;
		//   int iVar2;
		//   uint uVar3;
		//   undefined *puVar4;
		//   undefined8 uVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar6;
		//   long unaff_x21;
		//   undefined1 auVar7 [16];
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014531a0);
		//     *(undefined1 *)(unaff_x21 + 6) = 1;
		//   }
		//   FUN_006f7784();
		//   *(long *)(unaff_x19 + 0x10) = unaff_x20;
		//   puVar4 = PTR_DAT_0143a580;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar2 = *(int *)(unaff_x20 + 0x10);
		//   auVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar6 = auVar7._0_8_;
		//   FUN_00a22574(lVar6,auVar7._8_8_,iVar2 << 1 | 1);
		//   *(long *)(unaff_x19 + 0x18) = lVar6;
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar6 = *(long *)(lVar6 + 0x18);
		//   uVar3 = iVar2 << 1;
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar6 + 0x18) <= uVar3) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   *(undefined4 *)(lVar6 + (ulong)uVar3 * 4 + 0x20) = 1;
		//   uVar5 = *(undefined8 *)(unaff_x19 + 0x10);
		//   uVar1 = *(undefined8 *)(unaff_x19 + 0x18);
		//   if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar5 = FUN_00a24418(uVar1,uVar5);
		//   *(undefined8 *)(unaff_x19 + 0x18) = uVar5;
		//   return;
		// }
	}

	// RVA: 0xA26A4C
	public string GetServiceId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$GetServiceId @ 0xA26A4C
		// // public string GetServiceId() { }
		//
		// void FUN_00a26a4c(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long lVar3;
		//   long *unaff_x21;
		//   int unaff_w22;
		//   undefined1 auVar4 [16];
		//
		//   auVar4 = thunk_FUN_0052cc84();
		//   lVar3 = auVar4._0_8_;
		//   FUN_00a22574(lVar3,auVar4._8_8_,unaff_w22 << 1 | 1);
		//   *(long *)(unaff_x19 + 0x18) = lVar3;
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x18);
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar3 + 0x18) <= (uint)(unaff_w22 << 1)) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   *(undefined4 *)(lVar3 + (ulong)(uint)(unaff_w22 << 1) * 4 + 0x20) = 1;
		//   uVar2 = *(undefined8 *)(unaff_x19 + 0x10);
		//   uVar1 = *(undefined8 *)(unaff_x19 + 0x18);
		//   if (((*(byte *)(*unaff_x21 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x21 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_00a24418(uVar1,uVar2);
		//   *(undefined8 *)(unaff_x19 + 0x18) = uVar2;
		//   return;
		// }
	}

	// RVA: 0xA26A94
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyNearbyConnectionClient$$.ctor @ 0xA26A94
		// // public void .ctor() { }
		//
		// void FUN_00a26a94(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}
}
}
