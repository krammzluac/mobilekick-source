// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4024 | Namespace: GooglePlayGames.Android | Type: AndroidEventsClient
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.Android
{
internal class AndroidEventsClient : IEventsClient
{
	// Fields
	private AndroidJavaObject mEventsClient; // 0x10

	// Methods

	// RVA: 0x74A214
	public void .ctor(AndroidJavaObject account) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidEventsClient$$.ctor @ 0x74A214
		// // public void .ctor(AndroidJavaObject account) { }
		//
		// void FUN_0074a214(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01456220);
		//   FUN_009dcac8(uVar1,*(undefined8 *)PTR_DAT_014457a0,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_01425018);
		// }
	}

	// RVA: 0x750050
	public void FetchAllEvents(DataSource source, Action<ResponseStatus, List<IEvent>> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidEventsClient$$FetchAllEvents @ 0x750050
		// // public void FetchAllEvents(DataSource source, Action<ResponseStatus, List<IEvent>> callback) { }
		//
		// void FUN_00750050(void)
		//
		// {
		//   FUN_00750054();
		//   return;
		// }
	}

	// RVA: 0x750338
	public void FetchEvent(DataSource source, string eventId, Action<ResponseStatus, IEvent> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidEventsClient$$FetchEvent @ 0x750338
		// // public void FetchEvent(DataSource source, string eventId, Action<ResponseStatus, IEvent> callback) { }
		//
		// undefined8 FUN_00750338(void)
		//
		// {
		//   long lVar1;
		//   int in_w8;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   undefined8 uVar2;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   if (in_w8 == 0) {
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

	// RVA: 0x7506D4
	public void IncrementEvent(string eventId, uint stepsToIncrement) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidEventsClient$$IncrementEvent @ 0x7506D4
		// // public void IncrementEvent(string eventId, uint stepsToIncrement) { }
		//
		// undefined8 FUN_007506d4(undefined8 *param_1,uint param_2)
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
		//   lVar2 = FUN_005331c4(*param_1,(ulong)param_2);
		//   uVar3 = FUN_00c1eca4(*(undefined8 *)PTR_DAT_0144c2e0,0);
		//   if ((int)param_2 < 1) {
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
		//     } while (param_2 != uVar8);
		//   }
		//   uVar6 = FUN_00c207ec(lVar2,uVar6,0);
		//   FUN_00c1e87c(uVar3,0);
		//   return uVar6;
		// }
	}

	// RVA: -1
	private static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: 0x75082C
	private static Event CreateEvent(AndroidJavaObject eventJava) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidEventsClient$$CreateEvent @ 0x75082C
		// // private static Event CreateEvent(AndroidJavaObject eventJava) { }
		//
		// undefined8 FUN_0075082c(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   ulong unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   undefined8 unaff_x22;
		//   undefined8 unaff_x23;
		//   long lVar3;
		//   ulong unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//
		//   do {
		//     if (*(uint *)(unaff_x21 + 0x18) <= unaff_x25) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     *(undefined8 *)(unaff_x27 + unaff_x25 * 8) = 0;
		//     while( true ) {
		//       unaff_x25 = unaff_x25 + 1;
		//       if (unaff_x19 == unaff_x25) {
		//         uVar2 = FUN_00c207ec();
		//         FUN_00c1e87c();
		//         return uVar2;
		//       }
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(unaff_x20 + 0x18) <= unaff_x25) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(long *)(unaff_x26 + unaff_x25 * 8) == 0) break;
		//       if (*(uint *)(unaff_x20 + 0x18) <= unaff_x25) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar3 = *(long *)(unaff_x26 + unaff_x25 * 8);
		//       if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = FUN_00c211ac(lVar3,0);
		//       if (*(uint *)(unaff_x21 + 0x18) <= unaff_x25) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       *(undefined8 *)(unaff_x27 + unaff_x25 * 8) = uVar2;
		//       if (*(uint *)(unaff_x20 + 0x18) <= unaff_x25) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar3 = *(long *)(unaff_x26 + unaff_x25 * 8);
		//       if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = FUN_00c2196c(lVar3,0);
		//       uVar1 = FUN_0093f26c(unaff_x23,uVar2,0);
		//       if (((uVar1 & 1) != 0) &&
		//          (uVar1 = FUN_0093f260(unaff_x23,0,0), unaff_x23 = uVar2, (uVar1 & 1) == 0)) {
		//         unaff_x23 = unaff_x22;
		//       }
		//     }
		//   } while( true );
		// }
	}
}
}
