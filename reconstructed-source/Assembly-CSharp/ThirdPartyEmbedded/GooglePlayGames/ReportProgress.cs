// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3970 | Namespace: GooglePlayGames | Type: ReportProgress
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames
{
internal sealed class ReportProgress : MulticastDelegate
{
	// Methods

	// RVA: 0x6E2CD0
	public void .ctor(object object, IntPtr method) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ReportProgress$$.ctor @ 0x6E2CD0
		// // public void .ctor(object object, IntPtr method) { }
		//
		// void FUN_006e2cd0(void)
		//
		// {
		//   FUN_00baf96c();
		//   return;
		// }
	}

	// RVA: 0x6E30F4
	public virtual void Invoke(string id, double progress, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ReportProgress$$Invoke @ 0x6E30F4
		// // public virtual void Invoke(string id, double progress, Action<bool> callback) { }
		//
		// void FUN_006e30f4(long param_1)
		//
		// {
		//   uint uVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   float extraout_var;
		//   float extraout_w1;
		//   long *unaff_x19;
		//   long lVar5;
		//   long *unaff_x22;
		//   long unaff_x29;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined4 uVar10;
		//   undefined8 uVar11;
		//   undefined4 uVar12;
		//   undefined8 uVar13;
		//   undefined8 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//   undefined8 in_stack_00000050;
		//   undefined8 in_stack_00000058;
		//   undefined8 in_stack_00000060;
		//   undefined8 in_stack_00000068;
		//   undefined8 in_stack_00000070;
		//   undefined8 in_stack_00000078;
		//   undefined8 in_stack_00000080;
		//   undefined8 in_stack_00000088;
		//   undefined8 in_stack_00000090;
		//   undefined8 in_stack_00000098;
		//   undefined8 in_stack_000000a0;
		//   undefined8 in_stack_000000a8;
		//   undefined8 in_stack_000000b0;
		//   undefined8 in_stack_000000b8;
		//   undefined4 uStack00000000000000c0;
		//   float fStack00000000000000c4;
		//   undefined4 uStack00000000000000c8;
		//   undefined4 uStack00000000000000cc;
		//
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00712110(&stack0x00000080,0);
		//   *(undefined8 *)(unaff_x29 + -0x88) = in_stack_000000a8;
		//   *(undefined8 *)(unaff_x29 + -0x90) = in_stack_000000a0;
		//   *(undefined8 *)(unaff_x29 + -0x78) = in_stack_000000b8;
		//   *(undefined8 *)(unaff_x29 + -0x80) = in_stack_000000b0;
		//   *(undefined8 *)(unaff_x29 + -0xa8) = in_stack_00000088;
		//   *(undefined8 *)(unaff_x29 + -0xb0) = in_stack_00000080;
		//   *(undefined8 *)(unaff_x29 + -0x98) = in_stack_00000098;
		//   *(undefined8 *)(unaff_x29 + -0xa0) = in_stack_00000090;
		//   uVar9 = in_stack_000000a0;
		//   uVar11 = in_stack_00000090;
		//   uVar13 = in_stack_00000080;
		//   uVar8 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   uVar2 = (**(code **)(*unaff_x19 + 0x1b8))();
		//   if ((uVar2 & 1) == 0) {
		//     lVar5 = unaff_x19[0x6a];
		//     if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_00b9efa4(lVar5,0,0);
		//     if ((uVar2 & 1) == 0) {
		// LAB_006e3464:
		//       if (*(char *)((long)unaff_x19 + 0x182) == '\0') {
		//         return;
		//       }
		//       *(undefined1 *)((long)unaff_x19 + 0x182) = 0;
		//       if (unaff_x19[0x53] == 0) {
		//         return;
		//       }
		//       FUN_00a8b6d8();
		//       return;
		//     }
		//     if (unaff_x19[0x6a] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = FUN_00765978(unaff_x19[0x6a],0);
		//     if ((uVar2 & 1) == 0) goto LAB_006e3464;
		//   }
		//   uVar2 = (**(code **)(*unaff_x19 + 0x1b8))();
		//   if (((uVar2 & 1) != 0) && (*(char *)((long)unaff_x19 + 0x182) == '\0')) {
		//     lVar5 = unaff_x19[0x6a];
		//     if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_00b9efa4(lVar5,0,0);
		//     if ((uVar2 & 1) != 0) {
		//       if (unaff_x19[0x6a] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = FUN_00765978(unaff_x19[0x6a],0);
		//       if ((uVar2 & 1) != 0) goto LAB_006e323c;
		//     }
		//     (**(code **)(*unaff_x19 + 0x318))();
		//   }
		// LAB_006e323c:
		//   fVar6 = (float)FUN_00ba33bc((long)unaff_x19 + 0x2f4,0);
		//   if ((fVar6 <= 0.0) || (fVar6 = (float)FUN_00ba33cc((long)unaff_x19 + 0x2f4,0), fVar6 <= 0.0)) {
		//     (**(code **)(*unaff_x19 + 0x438))();
		//     FUN_006e97fc();
		//     return;
		//   }
		//   if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = FUN_00711f98(0);
		//   uVar4 = FUN_006dc15c();
		//   FUN_00711df0(uVar4,0);
		//   fVar6 = *(float *)(unaff_x19 + 0x24);
		//   uVar10 = *(undefined4 *)((long)unaff_x19 + 0x124);
		//   uVar12 = (undefined4)unaff_x19[0x25];
		//   FUN_00711570(*(undefined4 *)((long)unaff_x19 + 0x11c),0);
		//   FUN_00711a68(unaff_x19[0x11],0);
		//   uVar1 = FUN_006e7aa8();
		//   FUN_0071176c(uVar1 & 1,0);
		//   FUN_006e9860();
		//   FUN_006e92b8();
		//   if (((*(float *)((long)unaff_x19 + 0x314) != 0.0) &&
		//       (fVar6 = *(float *)(unaff_x19 + 99), fVar6 != 0.0)) &&
		//      ((uVar10 = 0x3f800000, *(float *)((long)unaff_x19 + 0x314) != 1.0 || (fVar6 != 1.0)))) {
		//     uVar10 = *(undefined4 *)((long)unaff_x19 + 0x31c);
		//     uVar12 = (undefined4)unaff_x19[100];
		//     FUN_00726ad4(0);
		//   }
		//   if (*(float *)(unaff_x19 + 0x61) != 0.0) {
		//     uStack00000000000000c0 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack00000000000000c4 = fVar6;
		//     uStack00000000000000c8 = uVar10;
		//     uStack00000000000000cc = uVar12;
		//     fVar7 = (float)FUN_00ba32a0(&stack0x000000c0,0);
		//     FUN_006e9968();
		//     FUN_006e9968();
		//     lVar5 = unaff_x19[0x61];
		//     uVar2 = (ulong)(uint)(fVar6 + extraout_w1 * 0.5);
		//     uVar4 = FUN_00726784(fVar7 + extraout_var * 0.5,uVar2,0);
		//     FUN_007267cc((int)lVar5,uVar4,uVar2,0);
		//   }
		//   (**(code **)(*unaff_x19 + 0x448))();
		//   lVar5 = unaff_x19[0x6a];
		//   if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_00b9c4f4(lVar5,0,0);
		//   if ((uVar2 & 1) == 0) {
		//     if (unaff_x19[0x6a] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = FUN_00765978(unaff_x19[0x6a],0);
		//     if ((uVar2 & 1) != 0) goto LAB_006e342c;
		//   }
		//   FUN_006e97fc();
		// LAB_006e342c:
		//   FUN_006e99d4();
		//   if (*(char *)((long)unaff_x19 + 0x181) == '\0') {
		//     FUN_006e80ec();
		//     FUN_006e9cd4();
		//     (**(code **)(*unaff_x19 + 600))();
		//     lVar5 = FUN_006e5658();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if (*(char *)(lVar5 + 0x379) != '\0') {
		//       (**(code **)(*unaff_x19 + 1000))(uVar8,uVar9,uVar11,uVar13);
		//     }
		//     FUN_006ea3dc();
		//   }
		//   else {
		//     *(undefined1 *)((long)unaff_x19 + 0x181) = 0;
		//   }
		//   FUN_006eb02c();
		//   lVar5 = unaff_x19[0xb];
		//   if (lVar5 != 0) {
		//     if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00712110(&stack0x00000080,0);
		//     in_stack_00000068 = in_stack_000000a8;
		//     in_stack_00000060 = in_stack_000000a0;
		//     in_stack_00000078 = in_stack_000000b8;
		//     in_stack_00000070 = in_stack_000000b0;
		//     in_stack_00000048 = in_stack_00000088;
		//     in_stack_00000040 = in_stack_00000080;
		//     in_stack_00000058 = in_stack_00000098;
		//     in_stack_00000050 = in_stack_00000090;
		//     FUN_00a99edc(lVar5,&stack0x00000040,0);
		//   }
		//   in_stack_000000a8 = *(undefined8 *)(unaff_x29 + -0x88);
		//   in_stack_000000a0 = *(undefined8 *)(unaff_x29 + -0x90);
		//   in_stack_000000b8 = *(undefined8 *)(unaff_x29 + -0x78);
		//   in_stack_000000b0 = *(undefined8 *)(unaff_x29 + -0x80);
		//   in_stack_00000088 = *(undefined8 *)(unaff_x29 + -0xa8);
		//   in_stack_00000080 = *(undefined8 *)(unaff_x29 + -0xb0);
		//   in_stack_00000098 = *(undefined8 *)(unaff_x29 + -0x98);
		//   in_stack_00000090 = *(undefined8 *)(unaff_x29 + -0xa0);
		//   if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_007121b8();
		//   FUN_00711df0(uVar3,0);
		//   *(undefined1 *)(unaff_x19 + 0x32) = 0;
		//   return;
		// }
	}

	// RVA: 0x6EC0A4
	public virtual IAsyncResult BeginInvoke(string id, double progress, Action<bool> callback, AsyncCallback __callback, object object) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ReportProgress$$BeginInvoke @ 0x6EC0A4
		// // public virtual IAsyncResult BeginInvoke(string id, double progress, Action<bool> callback, AsyncCallback __callback, object object) { }
		//
		// void FUN_006ec0a4(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6EC144
	public virtual void EndInvoke(IAsyncResult result) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ReportProgress$$EndInvoke @ 0x6EC144
		// // public virtual void EndInvoke(IAsyncResult result) { }
		//
		// void FUN_006ec144(long param_1,undefined8 param_2)
		//
		// {
		//   undefined *puVar1;
		//   bool bVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//
		//   if ((DAT_014c8b1c & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01446778);
		//     DAT_014c8b1c = 1;
		//   }
		//   puVar1 = PTR_DAT_014393f8;
		//   lVar6 = *(long *)(param_1 + 0x238);
		//   do {
		//     plVar3 = (long *)FUN_00783a9c(lVar6,param_2,0);
		//     if (plVar3 != (long *)0x0) {
		//       if (*plVar3 != *(long *)puVar1) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40));
		//                     /* try { // try from 006ec1c8 to 006ec1cb has its CatchHandler @ 006ec218 */
		//         uVar4 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 006ec1cc to 006ec1d7 has its CatchHandler @ 006ec214 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//     }
		//     lVar5 = FUN_0053dd1c(param_1 + 0x238,plVar3,lVar6);
		//     bVar2 = lVar6 != lVar5;
		//     lVar6 = lVar5;
		//   } while (bVar2);
		//   return;
		// }
	}
}
}
