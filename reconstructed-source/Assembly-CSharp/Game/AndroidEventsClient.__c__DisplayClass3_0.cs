// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4026 | Namespace: (global) | Type: AndroidEventsClient.<>c__DisplayClass3_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidEventsClient.<>c__DisplayClass3_0
{
	// Fields
	public Action<ResponseStatus, IEvent> callback; // 0x10

	// Methods

	// RVA: 0x7506CC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidEventsClient.<>c__DisplayClass3_0$$.ctor @ 0x7506CC
		// // public void .ctor() { }
		//
		// undefined8 FUN_007506cc(uint param_1)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   long unaff_x20;
		//   undefined8 uVar6;
		//   long lVar7;
		//   ulong uVar8;
		//
		//   lVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0145eff0,(ulong)param_1);
		//   uVar3 = FUN_00c1eca4(*(undefined8 *)PTR_DAT_0144c2e0,0);
		//   if ((int)param_1 < 1) {
		//     uVar6 = 0;
		//   }
		//   else {
		//     uVar8 = 0;
		//     uVar6 = 0;
		//     lVar1 = unaff_x20 + 0x20;
		//     do {
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(unaff_x20 + 0x18) <= uVar8) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(long *)(lVar1 + uVar8 * 8) == 0) {
		//         if (*(uint *)(lVar2 + 0x18) <= uVar8) {
		//           uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         *(undefined8 *)(lVar2 + 0x20 + uVar8 * 8) = 0;
		//       }
		//       else {
		//         if (*(uint *)(unaff_x20 + 0x18) <= uVar8) {
		//           uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar7 = *(long *)(lVar1 + uVar8 * 8);
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = FUN_00c211ac(lVar7,0);
		//         if (*(uint *)(lVar2 + 0x18) <= uVar8) {
		//           uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         *(undefined8 *)(lVar2 + 0x20 + uVar8 * 8) = uVar4;
		//         if (*(uint *)(unaff_x20 + 0x18) <= uVar8) {
		//           uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar7 = *(long *)(lVar1 + uVar8 * 8);
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = FUN_00c2196c(lVar7,0);
		//         uVar5 = FUN_0093f26c(uVar6,uVar4,0);
		//         if (((uVar5 & 1) != 0) && (uVar5 = FUN_0093f260(uVar6,0,0), uVar6 = uVar4, (uVar5 & 1) == 0)
		//            ) {
		//           uVar6 = uVar3;
		//         }
		//       }
		//       uVar8 = uVar8 + 1;
		//     } while (param_1 != uVar8);
		//   }
		//   uVar6 = FUN_00c207ec(lVar2,uVar6,0);
		//   FUN_00c1e87c(uVar3,0);
		//   return uVar6;
		// }
	}

	// RVA: 0x750FA4
	internal void <FetchEvent>b__0(AndroidJavaObject annotatedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidEventsClient.<>c__DisplayClass3_0$$<FetchEvent>b__0 @ 0x750FA4
		// // internal void <FetchEvent>b__0(AndroidJavaObject annotatedData) { }
		//
		// void FUN_00750fa4(undefined8 param_1)
		//
		// {
		//   long *plVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   long unaff_x22;
		//   int unaff_w23;
		//   undefined8 *unaff_x27;
		//   undefined8 in_stack_00000008;
		//
		//   while( true ) {
		//     plVar1 = (long *)FUN_005331c4(param_1,2);
		//     if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar2 = FUN_0052cb94();
		//     if (lVar2 == 0) {
		//       uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if ((int)plVar1[3] == 0) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     plVar1[4] = unaff_x19;
		//     in_stack_00000008._4_4_ = unaff_w23;
		//     lVar2 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01457af8,(long)&stack0x00000008 + 4);
		//     if ((lVar2 != 0) && (lVar4 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar1 + 0x40)), lVar4 == 0)) {
		//       uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*(uint *)(plVar1 + 3) < 2) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     plVar1[5] = lVar2;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00ccbb84();
		//     FUN_0075122c();
		//     if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_009e7680();
		//     unaff_w23 = unaff_w23 + 1;
		//     if (unaff_w21 == unaff_w23) break;
		//     param_1 = *unaff_x27;
		//   }
		//   return;
		// }
	}

	// RVA: 0x75144C
	internal void <FetchEvent>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidEventsClient.<>c__DisplayClass3_0$$<FetchEvent>b__1 @ 0x75144C
		// // internal void <FetchEvent>b__1(AndroidJavaObject exception) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x007517d0) */
		//
		// undefined8 FUN_0075144c(undefined8 *param_1)
		//
		// {
		//   undefined2 uVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//   long lVar5;
		//   uint *puVar6;
		//   long *unaff_x19;
		//   undefined8 unaff_x20;
		//   undefined8 *unaff_x22;
		//   undefined4 uVar7;
		//   undefined8 in_stack_00000008;
		//
		//                     /* try { // try from 00751450 to 0075145b has its CatchHandler @ 00751870 */
		//   uVar2 = thunk_FUN_00bd73c0(*param_1);
		//   if ((uVar2 & 1) == 0) {
		//                     /* try { // try from 007514c0 to 007514cb has its CatchHandler @ 0075185c */
		//     uVar2 = thunk_FUN_00bd73c0(*(undefined8 *)PTR_DAT_01433d20);
		//     if ((uVar2 & 1) == 0) {
		//                     /* try { // try from 00751530 to 0075153b has its CatchHandler @ 0075184c */
		//       uVar2 = thunk_FUN_00bd73c0(*(undefined8 *)PTR_DAT_0142b858);
		//       if ((uVar2 & 1) == 0) {
		//                     /* try { // try from 0075159c to 007515a7 has its CatchHandler @ 0075183c */
		//         uVar2 = thunk_FUN_00bd73c0(*(undefined8 *)PTR_DAT_0142fbb0);
		//         if ((uVar2 & 1) == 0) {
		//                     /* try { // try from 00751608 to 00751613 has its CatchHandler @ 0075182c */
		//           uVar2 = thunk_FUN_00bd73c0(*(undefined8 *)PTR_DAT_0145fbe0);
		//           if ((uVar2 & 1) == 0) {
		//                     /* try { // try from 00751678 to 00751683 has its CatchHandler @ 0075181c */
		//             uVar2 = thunk_FUN_00bd73c0(*(undefined8 *)PTR_DAT_0142bcf8);
		//             if ((uVar2 & 1) == 0) {
		//                     /* try { // try from 007516c4 to 007516cf has its CatchHandler @ 00751810 */
		//               uVar2 = thunk_FUN_00bd73c0(*(undefined8 *)PTR_DAT_014405a0);
		//               if ((uVar2 & 1) == 0) {
		//                     /* try { // try from 00751710 to 0075171b has its CatchHandler @ 007517fc */
		//                 FUN_005331c4(*unaff_x22,0);
		//                 if (unaff_x19 == (long *)0x0) {
		//                     /* try { // try from 00751720 to 0075174b has its CatchHandler @ 0075180c */
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051ea2c(0);
		//                 }
		//                 uVar2 = FUN_00ccb7c4();
		//                 if ((uVar2 & 1) != 0) {
		//                     /* try { // try from 00751750 to 0075175b has its CatchHandler @ 007517f8 */
		//                   unaff_x20 = FUN_00750cb4();
		//                 }
		//               }
		//               else {
		//                     /* try { // try from 007516d4 to 007516e3 has its CatchHandler @ 00751808 */
		//                 uVar3 = FUN_00c211ac();
		//                     /* try { // try from 007516f0 to 007516f7 has its CatchHandler @ 00751804 */
		//                 unaff_x20 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01451ab0);
		//                     /* try { // try from 007516f8 to 00751707 has its CatchHandler @ 00751800 */
		//                 FUN_00c20e4c(unaff_x20,uVar3,0);
		//               }
		//             }
		//             else {
		//                     /* try { // try from 0075168c to 00751697 has its CatchHandler @ 00751818 */
		//               FUN_005331c4(*unaff_x22,0);
		//                     /* try { // try from 007516a8 to 007516b3 has its CatchHandler @ 00751814 */
		//               unaff_x20 = FUN_00ccb9f4();
		//             }
		//           }
		//           else {
		//                     /* try { // try from 0075161c to 00751627 has its CatchHandler @ 00751828 */
		//             FUN_005331c4(*unaff_x22,0);
		//                     /* try { // try from 00751640 to 00751647 has its CatchHandler @ 00751824 */
		//             uVar1 = FUN_00ccb864();
		//             in_stack_00000008 = CONCAT62(in_stack_00000008._2_6_,uVar1);
		//                     /* try { // try from 00751658 to 00751667 has its CatchHandler @ 00751820 */
		//             unaff_x20 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0143e2b8,&stack0x00000008);
		//           }
		//         }
		//         else {
		//                     /* try { // try from 007515b0 to 007515bb has its CatchHandler @ 00751838 */
		//           FUN_005331c4(*unaff_x22,0);
		//                     /* try { // try from 007515d4 to 007515db has its CatchHandler @ 00751834 */
		//           in_stack_00000008 = FUN_00ccb8b4();
		//                     /* try { // try from 007515ec to 007515f7 has its CatchHandler @ 00751830 */
		//           unaff_x20 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01460400,&stack0x00000008);
		//         }
		//       }
		//       else {
		//                     /* try { // try from 00751544 to 0075154f has its CatchHandler @ 00751848 */
		//         FUN_005331c4(*unaff_x22,0);
		//                     /* try { // try from 00751568 to 0075156f has its CatchHandler @ 00751844 */
		//         uVar7 = FUN_00ccba44();
		//         in_stack_00000008 = CONCAT44(in_stack_00000008._4_4_,uVar7);
		//                     /* try { // try from 00751580 to 0075158b has its CatchHandler @ 00751840 */
		//         unaff_x20 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0142edc8,&stack0x00000008);
		//       }
		//     }
		//     else {
		//                     /* try { // try from 007514d4 to 007514df has its CatchHandler @ 00751858 */
		//       FUN_005331c4(*unaff_x22,0);
		//                     /* try { // try from 007514f8 to 007514ff has its CatchHandler @ 00751854 */
		//       in_stack_00000008 = FUN_00ccb9a4();
		//                     /* try { // try from 00751510 to 0075151f has its CatchHandler @ 00751850 */
		//       unaff_x20 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0145da50,&stack0x00000008);
		//     }
		//   }
		//   else {
		//                     /* try { // try from 00751464 to 0075146f has its CatchHandler @ 00751868 */
		//     FUN_005331c4(*unaff_x22,0);
		//                     /* try { // try from 00751488 to 0075148f has its CatchHandler @ 00751864 */
		//     uVar1 = FUN_00ccb904();
		//     in_stack_00000008 = CONCAT62(in_stack_00000008._2_6_,uVar1);
		//                     /* try { // try from 007514a0 to 007514af has its CatchHandler @ 00751860 */
		//     unaff_x20 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0145a428,&stack0x00000008);
		//   }
		//   if (unaff_x19 != (long *)0x0) {
		//     lVar5 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//       uVar2 = 0;
		//       puVar6 = (uint *)(*(long *)(lVar5 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar6 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//           puVar4 = (undefined8 *)(lVar5 + (ulong)*puVar6 * 0x10 + 0x128);
		//           goto LAB_007517c0;
		//         }
		//         uVar2 = uVar2 + 1;
		//         puVar6 = puVar6 + 4;
		//       } while (uVar2 < *(ushort *)(lVar5 + 0x11e));
		//     }
		//     puVar4 = (undefined8 *)FUN_004ebb78();
		// LAB_007517c0:
		//     (*(code *)*puVar4)();
		//   }
		//   return unaff_x20;
		// }
	}
}
