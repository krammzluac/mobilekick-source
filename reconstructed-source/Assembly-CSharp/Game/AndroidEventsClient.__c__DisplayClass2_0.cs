// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4025 | Namespace: (global) | Type: AndroidEventsClient.<>c__DisplayClass2_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidEventsClient.<>c__DisplayClass2_0
{
	// Fields
	public Action<ResponseStatus, List<IEvent>> callback; // 0x10

	// Methods

	// RVA: 0x750330
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidEventsClient.<>c__DisplayClass2_0$$.ctor @ 0x750330
		// // public void .ctor() { }
		//
		// undefined8 FUN_00750330(long param_1)
		//
		// {
		//   long lVar1;
		//   uint in_w9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   undefined8 uVar2;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   if (((in_w9 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar1 = FUN_008f1c98();
		//   if (unaff_x20 == lVar1) {
		//     if (unaff_x19 == (long *)0x0) {
		//       lVar1 = 0;
		//     }
		//     else {
		//       uVar2 = *(undefined8 *)PTR_DAT_0144fe78;
		//       lVar1 = FUN_0052cb94();
		//       if (lVar1 == 0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x19 + 0x40),uVar2);
		//                     /* try { // try from 007508b4 to 007508b7 has its CatchHandler @ 00750c3c */
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007508b8 to 007508c3 has its CatchHandler @ 00750c38 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//     }
		//     uVar2 = FUN_00c20a2c(lVar1,0);
		//   }
		//   else {
		//     uVar2 = *(undefined8 *)PTR_DAT_01451390;
		//     if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar1 = FUN_008f1c98(uVar2,0);
		//     if (unaff_x20 == lVar1) {
		//       if (unaff_x19 == (long *)0x0) {
		//         lVar1 = 0;
		//       }
		//       else {
		//         uVar2 = *(undefined8 *)PTR_DAT_0142d4f0;
		//         lVar1 = FUN_0052cb94();
		//         if (lVar1 == 0) {
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x19 + 0x40),uVar2);
		//                     /* try { // try from 007509f0 to 007509f3 has its CatchHandler @ 00750c24 */
		//           uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007509f4 to 007509ff has its CatchHandler @ 00750c20 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//       }
		//       uVar2 = FUN_00c209cc(lVar1,0);
		//     }
		//     else {
		//       uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//       if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar1 = FUN_008f1c98(uVar2,0);
		//       if (unaff_x20 == lVar1) {
		//         if (unaff_x19 == (long *)0x0) {
		//           lVar1 = 0;
		//         }
		//         else {
		//           uVar2 = *(undefined8 *)PTR_DAT_01460ff0;
		//           lVar1 = FUN_0052cb94();
		//           if (lVar1 == 0) {
		//             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x19 + 0x40),uVar2);
		//                     /* try { // try from 00750a50 to 00750a53 has its CatchHandler @ 00750c0c */
		//             uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00750a54 to 00750a5f has its CatchHandler @ 00750c08 */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//         }
		//         uVar2 = FUN_00c2096c(lVar1,0);
		//       }
		//       else {
		//         uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//         if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar1 = FUN_008f1c98(uVar2,0);
		//         if (unaff_x20 == lVar1) {
		//           if (unaff_x19 == (long *)0x0) {
		//             lVar1 = 0;
		//           }
		//           else {
		//             uVar2 = *(undefined8 *)PTR_DAT_0142fa98;
		//             lVar1 = FUN_0052cb94();
		//             if (lVar1 == 0) {
		//               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x19 + 0x40),uVar2);
		//                     /* try { // try from 00750ab0 to 00750ab3 has its CatchHandler @ 00750bf4 */
		//               uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00750ab4 to 00750abf has its CatchHandler @ 00750bf0 */
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//           }
		//           uVar2 = FUN_00c2090c(lVar1,0);
		//         }
		//         else {
		//           uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//           if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           lVar1 = FUN_008f1c98(uVar2,0);
		//           if (unaff_x20 == lVar1) {
		//             if (unaff_x19 == (long *)0x0) {
		//               lVar1 = 0;
		//             }
		//             else {
		//               uVar2 = *(undefined8 *)PTR_DAT_0142a368;
		//               lVar1 = FUN_0052cb94();
		//               if (lVar1 == 0) {
		//                 FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x19 + 0x40),uVar2);
		//                     /* try { // try from 00750b10 to 00750b13 has its CatchHandler @ 00750bdc */
		//                 uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00750b14 to 00750b1f has its CatchHandler @ 00750bd8 */
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//             }
		//             uVar2 = FUN_00c208ac(lVar1,0);
		//           }
		//           else {
		//             uVar2 = *(undefined8 *)PTR_DAT_0143ab30;
		//             if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             lVar1 = FUN_008f1c98(uVar2,0);
		//             uVar2 = 0;
		//             if (unaff_x20 == lVar1) {
		//               if (unaff_x19 == (long *)0x0) {
		//                 lVar1 = 0;
		//               }
		//               else {
		//                 uVar2 = *(undefined8 *)PTR_DAT_0143bf90;
		//                 lVar1 = FUN_0052cb94();
		//                 if (lVar1 == 0) {
		//                   FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x19 + 0x40),uVar2);
		//                     /* try { // try from 007504a8 to 007504ab has its CatchHandler @ 00750bc4 */
		//                   uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007504ac to 007504b7 has its CatchHandler @ 00750bc0 */
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051e99c(uVar2,0,0);
		//                 }
		//               }
		//               uVar2 = FUN_00c2084c(lVar1,0);
		//             }
		//           }
		//         }
		//       }
		//     }
		//   }
		//   return uVar2;
		// }
	}

	// RVA: 0x750A4C
	internal void <FetchAllEvents>b__0(AndroidJavaObject annotatedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidEventsClient.<>c__DisplayClass2_0$$<FetchAllEvents>b__0 @ 0x750A4C
		// // internal void <FetchAllEvents>b__0(AndroidJavaObject annotatedData) { }
		//
		// void FUN_00750a4c(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 in_stack_00000008;
		//
		//                     /* try { // try from 00750a50 to 00750a53 has its CatchHandler @ 00750c0c */
		//   uVar1 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00750a54 to 00750a5f has its CatchHandler @ 00750c08 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0x750F08
	internal void <FetchAllEvents>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidEventsClient.<>c__DisplayClass2_0$$<FetchAllEvents>b__1 @ 0x750F08
		// // internal void <FetchAllEvents>b__1(AndroidJavaObject exception) { }
		//
		// long FUN_00750f08(void)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   long *plVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   undefined8 *puVar7;
		//   long unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int iVar8;
		//   undefined8 *unaff_x27;
		//   undefined8 in_stack_00000008;
		//
		//   uVar1 = thunk_FUN_00bd73c0();
		//   puVar7 = (undefined8 *)PTR_DAT_014207d8;
		//   if (((uVar1 & 1) == 0) &&
		//      (uVar1 = thunk_FUN_00bd73c0(*(undefined8 *)PTR_DAT_014405a0),
		//      puVar7 = (undefined8 *)PTR_DAT_01428d80, (uVar1 & 1) == 0)) {
		//     puVar7 = (undefined8 *)PTR_DAT_01452808;
		//   }
		//   lVar2 = FUN_005331c4(*puVar7,unaff_w21);
		//   if (0 < unaff_w21) {
		//     iVar8 = 0;
		//     do {
		//       plVar3 = (long *)FUN_005331c4(*unaff_x27,2);
		//       if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = FUN_0052cb94();
		//       if (lVar4 == 0) {
		//         uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       if ((int)plVar3[3] == 0) {
		//         uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar3[4] = unaff_x19;
		//       in_stack_00000008._4_4_ = iVar8;
		//       lVar4 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01457af8,(long)&stack0x00000008 + 4);
		//       if ((lVar4 != 0) && (lVar6 = FUN_0052cb94(lVar4,*(undefined8 *)(*plVar3 + 0x40)), lVar6 == 0))
		//       {
		//         uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       if (*(uint *)(plVar3 + 3) < 2) {
		//         uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar3[5] = lVar4;
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00ccbb84();
		//       uVar5 = FUN_0075122c();
		//       if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_009e7680(lVar2,uVar5,iVar8,0);
		//       iVar8 = iVar8 + 1;
		//     } while (unaff_w21 != iVar8);
		//   }
		//   return lVar2;
		// }
	}
}
