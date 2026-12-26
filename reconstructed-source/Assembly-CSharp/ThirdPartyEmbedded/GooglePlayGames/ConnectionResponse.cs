// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4193 | Namespace: GooglePlayGames.BasicApi.Nearby | Type: ConnectionResponse
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Nearby
{
public struct ConnectionResponse
{
	// Fields
	private static readonly byte[] EmptyPayload; // 0x0
	private readonly long mLocalClientId; // 0x0
	private readonly string mRemoteEndpointId; // 0x8
	private readonly ConnectionResponse.Status mResponseStatus; // 0x10
	private readonly byte[] mPayload; // 0x18

	// Properties
	public long LocalClientId { get; }
	public string RemoteEndpointId { get; }
	public ConnectionResponse.Status ResponseStatus { get; }
	public byte[] Payload { get; }

	// Methods

	// RVA: 0x4EE5C8
	private void .ctor(long localClientId, string remoteEndpointId, ConnectionResponse.Status code, byte[] payload) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionResponse$$.ctor @ 0x4EE5C8
		// // private void .ctor(long localClientId, string remoteEndpointId, ConnectionResponse.Status code, byte[] payload) { }
		//
		// undefined8 FUN_004ee5c8(void)
		//
		// {
		//   int *piVar1;
		//   int *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   ssize_t unaff_x22;
		//   iovec *in_stack_00000018;
		//
		//   while( true ) {
		//     if ((int)unaff_x22 != -1) {
		//       free(in_stack_00000018);
		//       *unaff_x19 = (int)unaff_x22;
		//       return 0;
		//     }
		//     piVar1 = (int *)__errno();
		//     if (*piVar1 != 4) break;
		//     unaff_x22 = sendmsg(*(int *)(unaff_x20 + 4),(msghdr *)&stack0x00000008,unaff_w21);
		//   }
		//   free(in_stack_00000018);
		//   *unaff_x19 = 0;
		//   FUN_004edab0();
		//   return 0xfffffffd;
		// }
	}

	// RVA: 0x4EE5D0
	public long get_LocalClientId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionResponse$$get_LocalClientId @ 0x4EE5D0
		// // public long get_LocalClientId() { }
		//
		// undefined8 FUN_004ee5d0(void)
		//
		// {
		//   ssize_t sVar1;
		//   int *piVar2;
		//   int *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   iovec *in_stack_00000018;
		//
		//   do {
		//     piVar2 = (int *)__errno();
		//     if (*piVar2 != 4) {
		//       free(in_stack_00000018);
		//       *unaff_x19 = 0;
		//       FUN_004edab0();
		//       return 0xfffffffd;
		//     }
		//     sVar1 = sendmsg(*(int *)(unaff_x20 + 4),(msghdr *)&stack0x00000008,unaff_w21);
		//   } while ((int)sVar1 == -1);
		//   free(in_stack_00000018);
		//   *unaff_x19 = (int)sVar1;
		//   return 0;
		// }
	}

	// RVA: 0x4EE5D8
	public string get_RemoteEndpointId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionResponse$$get_RemoteEndpointId @ 0x4EE5D8
		// // public string get_RemoteEndpointId() { }
		//
		// undefined8 FUN_004ee5d8(void)
		//
		// {
		//   ssize_t sVar1;
		//   int *piVar2;
		//   int in_w8;
		//   int *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   iovec *in_stack_00000018;
		//
		//   while( true ) {
		//     if (in_w8 != 4) {
		//       free(in_stack_00000018);
		//       *unaff_x19 = 0;
		//       FUN_004edab0();
		//       return 0xfffffffd;
		//     }
		//     sVar1 = sendmsg(*(int *)(unaff_x20 + 4),(msghdr *)&stack0x00000008,unaff_w21);
		//     if ((int)sVar1 != -1) break;
		//     piVar2 = (int *)__errno();
		//     in_w8 = *piVar2;
		//   }
		//   free(in_stack_00000018);
		//   *unaff_x19 = (int)sVar1;
		//   return 0;
		// }
	}

	// RVA: 0x4EE5E0
	public ConnectionResponse.Status get_ResponseStatus() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionResponse$$get_ResponseStatus @ 0x4EE5E0
		// // public ConnectionResponse.Status get_ResponseStatus() { }
		//
		// undefined8 FUN_004ee5e0(void)
		//
		// {
		//   undefined4 *unaff_x19;
		//   void *in_stack_00000018;
		//
		//   free(in_stack_00000018);
		//   *unaff_x19 = 0;
		//   FUN_004edab0();
		//   return 0xfffffffd;
		// }
	}

	// RVA: 0x4EE5E8
	public byte[] get_Payload() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionResponse$$get_Payload @ 0x4EE5E8
		// // public byte[] get_Payload() { }
		//
		// undefined8 FUN_004ee5e8(void)
		//
		// {
		//   undefined4 *unaff_x19;
		//
		//   *unaff_x19 = 0;
		//   FUN_004edab0();
		//   return 0xfffffffd;
		// }
	}

	// RVA: 0xA26090
	public static ConnectionResponse Rejected(long localClientId, string remoteEndpointId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionResponse$$Rejected @ 0xA26090
		// // public static ConnectionResponse Rejected(long localClientId, string remoteEndpointId) { }
		//
		// ulong FUN_00a26090(ulong param_1,undefined8 param_2)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   int *piVar3;
		//   undefined4 *puVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long *unaff_x20;
		//   long unaff_x21;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01444048);
		//     *(undefined1 *)(unaff_x21 + 0xff8) = 1;
		//   }
		//   if (unaff_x20 != (long *)0x0) {
		//     lVar6 = *unaff_x20;
		//     if (lVar6 == *(long *)PTR_DAT_01457af8) {
		//       piVar3 = (int *)FUN_004e1608();
		//       if (-1 < *piVar3) {
		//         if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         puVar4 = (undefined4 *)FUN_004e1608();
		//         uVar5 = FUN_00a22ffc(param_2,*puVar4);
		//         return uVar5;
		//       }
		//     }
		//     else {
		//       lVar2 = *(long *)PTR_DAT_0143a580;
		//       if (*(byte *)(lVar6 + 0x120) < *(byte *)(lVar2 + 0x120)) {
		//         unaff_x20 = (long *)0x0;
		//       }
		//       else if (*(long *)(*(long *)(lVar6 + 200) + (ulong)*(byte *)(lVar2 + 0x120) * 8 + -8) != lVar2
		//               ) {
		//         unaff_x20 = (long *)0x0;
		//       }
		//       if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar5 = FUN_00a259e8(unaff_x20,0);
		//       if ((uVar5 & 1) == 0) {
		//         iVar1 = FUN_00a234dc(param_2,unaff_x20);
		//         return (ulong)(iVar1 == 0);
		//       }
		//     }
		//   }
		//   return 0;
		// }
	}

	// RVA: 0xA26124
	public static ConnectionResponse NetworkNotConnected(long localClientId, string remoteEndpointId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionResponse$$NetworkNotConnected @ 0xA26124
		// // public static ConnectionResponse NetworkNotConnected(long localClientId, string remoteEndpointId) { }
		//
		// void FUN_00a26124(void)
		//
		// {
		//   FUN_004e1608();
		//   FUN_00a22ffc();
		//   return;
		// }
	}

	// RVA: 0xA261B8
	public static ConnectionResponse InternalError(long localClientId, string remoteEndpointId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionResponse$$InternalError @ 0xA261B8
		// // public static ConnectionResponse InternalError(long localClientId, string remoteEndpointId) { }
		//
		// void FUN_00a261b8(long param_1,long param_2)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined4 uVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long lVar6;
		//   long *plVar7;
		//   long *plVar8;
		//   ulong uVar9;
		//   long lVar10;
		//   long lVar11;
		//   long lVar12;
		//   int iVar13;
		//
		//   if ((DAT_014f1005 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145ac88);
		//     DAT_014f1005 = 1;
		//   }
		//   puVar1 = PTR_DAT_01431290;
		//   if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(param_2 + 0x10) == 1) {
		//     lVar10 = *(long *)(param_2 + 0x18);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar10 + 0x18) == 0) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     uVar3 = FUN_00a27940(param_1,*(undefined4 *)(lVar10 + 0x20));
		//     lVar10 = *(long *)PTR_DAT_0143a580;
		//     if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar10);
		//     }
		//     FUN_00a22e08(uVar3);
		//     return;
		//   }
		//   plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//   puVar2 = PTR_DAT_0143a580;
		//   lVar10 = *(long *)PTR_DAT_0143a580;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar10);
		//   }
		//   lVar10 = FUN_00a22e68(0);
		//   if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar10 != 0) && (lVar6 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if ((int)plVar5[3] == 0) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   plVar5[4] = lVar10;
		//   lVar10 = FUN_00a22e68(1);
		//   if ((lVar10 != 0) && (lVar6 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(uint *)(plVar5 + 3) < 2) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   plVar5[5] = lVar10;
		//   plVar7 = (long *)FUN_005331c4(*(undefined8 *)puVar1,2);
		//   plVar8 = (long *)FUN_005331c4(*(undefined8 *)puVar1,2);
		//   lVar10 = FUN_00a22e68(0);
		//   if (plVar8 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar10 != 0) && (lVar6 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar8 + 0x40)), lVar6 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if ((int)plVar8[3] == 0) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   plVar8[4] = lVar10;
		//   lVar10 = FUN_00a22e68(0);
		//   if ((lVar10 != 0) && (lVar6 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar8 + 0x40)), lVar6 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(uint *)(plVar8 + 3) < 2) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   plVar8[5] = lVar10;
		//   lVar10 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144c480);
		//   FUN_00a269e4(lVar10,param_2);
		//   iVar13 = 0;
		//   while( true ) {
		//     if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar9 = FUN_00a25964(param_1,0);
		//     if ((uVar9 & 1) == 0) {
		//       if ((int)plVar8[3] == 0) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar6 = plVar8[4];
		//       if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar9 = FUN_00a25964(lVar6,1);
		//       if ((uVar9 & 1) != 0) {
		//         uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01421870);
		//         FUN_009e6fa8(uVar4,*(undefined8 *)PTR_DAT_014380b8,0);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_01442750);
		//       }
		//       if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)plVar5[3] == 0) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar6 = plVar5[4];
		//       if ((uint)plVar5[3] < 2) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar11 = plVar5[5];
		//       if (plVar7 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)plVar7[3] == 0) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar12 = plVar7[4];
		//       if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = FUN_00a2445c(lVar11,lVar12);
		//       if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00a27a08(lVar10,lVar6,uVar4);
		//       return;
		//     }
		//     if (1 < iVar13) {
		//       if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)plVar5[3] == 0) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar6 = plVar5[4];
		//       if ((uint)plVar5[3] < 2) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar11 = plVar5[5];
		//       if (plVar7 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)plVar7[3] == 0) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar12 = plVar7[4];
		//       if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = FUN_00a2445c(lVar11,lVar12);
		//       if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = FUN_00a27a08(lVar10,lVar6,uVar4);
		//       if (*(uint *)(plVar5 + 3) < 2) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar11 = plVar5[5];
		//       if ((lVar11 != 0) &&
		//          (lVar12 = FUN_0052cb94(lVar11,*(undefined8 *)(*plVar5 + 0x40)), lVar12 == 0)) {
		//         uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if ((int)plVar5[3] == 0) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       plVar5[4] = lVar11;
		//       if ((lVar6 != 0) &&
		//          (lVar11 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar5 + 0x40)), lVar11 == 0)) {
		//         uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if (*(uint *)(plVar5 + 3) < 2) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       plVar5[5] = lVar6;
		//     }
		//     lVar6 = FUN_00a23b50(param_2,param_1);
		//     if (plVar7 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(plVar7 + 3) < 2) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     lVar11 = plVar7[5];
		//     if ((lVar11 != 0) &&
		//        (lVar12 = FUN_0052cb94(lVar11,*(undefined8 *)(*plVar7 + 0x40)), lVar12 == 0)) {
		//       uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     if ((int)plVar7[3] == 0) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     plVar7[4] = lVar11;
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar6 + 0x18) == 0) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     lVar11 = *(long *)(lVar6 + 0x20);
		//     if ((lVar11 != 0) &&
		//        (lVar12 = FUN_0052cb94(lVar11,*(undefined8 *)(*plVar7 + 0x40)), lVar12 == 0)) {
		//       uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     if (*(uint *)(plVar7 + 3) < 2) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     plVar7[5] = lVar11;
		//     if (*(uint *)(plVar8 + 3) < 2) break;
		//     lVar11 = plVar8[5];
		//     if ((lVar11 != 0) &&
		//        (lVar12 = FUN_0052cb94(lVar11,*(undefined8 *)(*plVar8 + 0x40)), lVar12 == 0)) {
		//       uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     if ((int)plVar8[3] == 0) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     plVar8[4] = lVar11;
		//     if (*(uint *)(lVar6 + 0x18) < 2) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     lVar11 = *(long *)(lVar6 + 0x28);
		//     if ((lVar11 != 0) &&
		//        (lVar12 = FUN_0052cb94(lVar11,*(undefined8 *)(*plVar8 + 0x40)), lVar12 == 0)) {
		//       uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     if (*(uint *)(plVar8 + 3) < 2) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     plVar8[5] = lVar11;
		//     if (*(uint *)(lVar6 + 0x18) < 2) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     iVar13 = iVar13 + 1;
		//     param_2 = param_1;
		//     param_1 = *(long *)(lVar6 + 0x28);
		//   }
		//   uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar4,0,0);
		// }
	}

	// RVA: 0xA2624C
	public static ConnectionResponse EndpointNotConnected(long localClientId, string remoteEndpointId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionResponse$$EndpointNotConnected @ 0xA2624C
		// // public static ConnectionResponse EndpointNotConnected(long localClientId, string remoteEndpointId) { }
		//
		// void FUN_00a2624c(undefined4 param_1)
		//
		// {
		//   long lVar1;
		//
		//   lVar1 = *(long *)PTR_DAT_0143a580;
		//   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar1);
		//   }
		//   FUN_00a22e08(param_1);
		//   return;
		// }
	}

	// RVA: 0xA262E0
	public static ConnectionResponse Accepted(long localClientId, string remoteEndpointId, byte[] payload) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionResponse$$Accepted @ 0xA262E0
		// // public static ConnectionResponse Accepted(long localClientId, string remoteEndpointId, byte[] payload) { }
		//
		// void FUN_00a262e0(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   ulong uVar6;
		//   long *unaff_x19;
		//   long lVar7;
		//   long unaff_x20;
		//   long lVar8;
		//   undefined8 *unaff_x21;
		//   undefined8 unaff_x23;
		//   undefined8 unaff_x25;
		//   long *unaff_x27;
		//   int iVar9;
		//
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if ((int)unaff_x19[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x19[4] = unaff_x20;
		//   lVar1 = FUN_00a22e68(1);
		//   if ((lVar1 != 0) && (lVar3 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x19 + 0x40)), lVar3 == 0))
		//   {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(unaff_x19 + 3) < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x19[5] = lVar1;
		//   plVar4 = (long *)FUN_005331c4(*unaff_x21,2);
		//   plVar5 = (long *)FUN_005331c4(*unaff_x21,2);
		//   lVar1 = FUN_00a22e68(0);
		//   if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar1 != 0) && (lVar3 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar3 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if ((int)plVar5[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar5[4] = lVar1;
		//   lVar1 = FUN_00a22e68(0);
		//   if ((lVar1 != 0) && (lVar3 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar3 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(plVar5 + 3) < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar5[5] = lVar1;
		//   lVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144c480);
		//   FUN_00a269e4();
		//   iVar9 = 0;
		//   while( true ) {
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar6 = FUN_00a25964(unaff_x25,0);
		//     if ((uVar6 & 1) == 0) {
		//       if ((int)plVar5[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar3 = plVar5[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar6 = FUN_00a25964(lVar3,1);
		//       if ((uVar6 & 1) != 0) {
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
		//       lVar3 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar7 = unaff_x19[5];
		//       if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar8 = plVar4[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_00a2445c(lVar7,lVar8);
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00a27a08(lVar1,lVar3,uVar2);
		//       return;
		//     }
		//     if (1 < iVar9) {
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar3 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar7 = unaff_x19[5];
		//       if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar8 = plVar4[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_00a2445c(lVar7,lVar8);
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_00a27a08(lVar1,lVar3,uVar2);
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar7 = unaff_x19[5];
		//       if ((lVar7 != 0) &&
		//          (lVar8 = FUN_0052cb94(lVar7,*(undefined8 *)(*unaff_x19 + 0x40)), lVar8 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)unaff_x19[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       unaff_x19[4] = lVar7;
		//       if ((lVar3 != 0) &&
		//          (lVar7 = FUN_0052cb94(lVar3,*(undefined8 *)(*unaff_x19 + 0x40)), lVar7 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       unaff_x19[5] = lVar3;
		//     }
		//     lVar3 = FUN_00a23b50(unaff_x23,unaff_x25);
		//     if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(plVar4 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar7 = plVar4[5];
		//     if ((lVar7 != 0) && (lVar8 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar8 == 0)) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)plVar4[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     plVar4[4] = lVar7;
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar3 + 0x18) == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar7 = *(long *)(lVar3 + 0x20);
		//     if ((lVar7 != 0) && (lVar8 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar8 == 0)) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(plVar4 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     plVar4[5] = lVar7;
		//     if (*(uint *)(plVar5 + 3) < 2) break;
		//     lVar7 = plVar5[5];
		//     if ((lVar7 != 0) && (lVar8 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar5 + 0x40)), lVar8 == 0)) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)plVar5[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     plVar5[4] = lVar7;
		//     if (*(uint *)(lVar3 + 0x18) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar7 = *(long *)(lVar3 + 0x28);
		//     if ((lVar7 != 0) && (lVar8 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar5 + 0x40)), lVar8 == 0)) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(plVar5 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     plVar5[5] = lVar7;
		//     if (*(uint *)(lVar3 + 0x18) < 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     iVar9 = iVar9 + 1;
		//     unaff_x23 = unaff_x25;
		//     unaff_x25 = *(undefined8 *)(lVar3 + 0x28);
		//   }
		//   uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,0);
		// }
	}

	// RVA: 0xA2630C
	public static ConnectionResponse AlreadyConnected(long localClientId, string remoteEndpointId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionResponse$$AlreadyConnected @ 0xA2630C
		// // public static ConnectionResponse AlreadyConnected(long localClientId, string remoteEndpointId) { }
		//
		// void FUN_00a2630c(undefined8 param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,param_2,0);
		// }
	}

	// RVA: 0xA263A0
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionResponse$$.cctor @ 0xA263A0
		// // private static void .cctor() { }
		//
		// void FUN_00a263a0(void)
		//
		// {
		//   long *plVar1;
		//   long lVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   long *unaff_x19;
		//   long lVar6;
		//   long *unaff_x20;
		//   long lVar7;
		//   undefined8 unaff_x23;
		//   undefined8 unaff_x25;
		//   long *unaff_x27;
		//   int iVar8;
		//
		//   plVar1 = (long *)FUN_005331c4();
		//   lVar2 = FUN_00a22e68(0);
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
		//   lVar2 = FUN_00a22e68(0);
		//   if ((lVar2 != 0) && (lVar3 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar1 + 0x40)), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(uint *)(plVar1 + 3) < 2) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   plVar1[5] = lVar2;
		//   lVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144c480);
		//   FUN_00a269e4();
		//   iVar8 = 0;
		//   while( true ) {
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar5 = FUN_00a25964(unaff_x25,0);
		//     if ((uVar5 & 1) == 0) {
		//       if ((int)plVar1[3] == 0) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar3 = plVar1[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar5 = FUN_00a25964(lVar3,1);
		//       if ((uVar5 & 1) != 0) {
		//         uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01421870);
		//         FUN_009e6fa8(uVar4,*(undefined8 *)PTR_DAT_014380b8,0);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_01442750);
		//       }
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar3 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar6 = unaff_x19[5];
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_x20[3] == 0) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar7 = unaff_x20[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = FUN_00a2445c(lVar6,lVar7);
		//       if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00a27a08(lVar2,lVar3,uVar4);
		//       return;
		//     }
		//     if (1 < iVar8) {
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((uint)unaff_x19[3] == 0) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar3 = unaff_x19[4];
		//       if ((uint)unaff_x19[3] < 2) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar6 = unaff_x19[5];
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_x20[3] == 0) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar7 = unaff_x20[4];
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = FUN_00a2445c(lVar6,lVar7);
		//       if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_00a27a08(lVar2,lVar3,uVar4);
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       lVar6 = unaff_x19[5];
		//       if ((lVar6 != 0) &&
		//          (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x19 + 0x40)), lVar7 == 0)) {
		//         uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if ((int)unaff_x19[3] == 0) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       unaff_x19[4] = lVar6;
		//       if ((lVar3 != 0) &&
		//          (lVar6 = FUN_0052cb94(lVar3,*(undefined8 *)(*unaff_x19 + 0x40)), lVar6 == 0)) {
		//         uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if (*(uint *)(unaff_x19 + 3) < 2) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       unaff_x19[5] = lVar3;
		//     }
		//     lVar3 = FUN_00a23b50(unaff_x23,unaff_x25);
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     lVar6 = unaff_x20[5];
		//     if ((lVar6 != 0) && (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x20 + 0x40)), lVar7 == 0)
		//        ) {
		//       uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     if ((int)unaff_x20[3] == 0) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     unaff_x20[4] = lVar6;
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar3 + 0x18) == 0) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     lVar6 = *(long *)(lVar3 + 0x20);
		//     if ((lVar6 != 0) && (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*unaff_x20 + 0x40)), lVar7 == 0)
		//        ) {
		//       uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     if (*(uint *)(unaff_x20 + 3) < 2) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     unaff_x20[5] = lVar6;
		//     if (*(uint *)(plVar1 + 3) < 2) break;
		//     lVar6 = plVar1[5];
		//     if ((lVar6 != 0) && (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar1 + 0x40)), lVar7 == 0)) {
		//       uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     if ((int)plVar1[3] == 0) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     plVar1[4] = lVar6;
		//     if (*(uint *)(lVar3 + 0x18) < 2) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     lVar6 = *(long *)(lVar3 + 0x28);
		//     if ((lVar6 != 0) && (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar1 + 0x40)), lVar7 == 0)) {
		//       uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     if (*(uint *)(plVar1 + 3) < 2) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     plVar1[5] = lVar6;
		//     if (*(uint *)(lVar3 + 0x18) < 2) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     iVar8 = iVar8 + 1;
		//     unaff_x23 = unaff_x25;
		//     unaff_x25 = *(undefined8 *)(lVar3 + 0x28);
		//   }
		//   uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar4,0,0);
		// }
	}
}
}
