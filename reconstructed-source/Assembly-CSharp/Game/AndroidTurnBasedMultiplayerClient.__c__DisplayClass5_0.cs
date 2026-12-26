// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4106 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass5_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass5_0
{
	// Fields
	public Action<bool, TurnBasedMatch> callback; // 0x10

	// Methods

	// RVA: 0xA1857C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass5_0$$.ctor @ 0xA1857C
		// // public void .ctor() { }
		//
		// long FUN_00a1857c(ulong param_1)
		//
		// {
		//   int iVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   byte unaff_w19;
		//
		//   iVar1 = (int)param_1;
		//   if (iVar1 != 0) {
		//     if (iVar1 == 2) {
		//       return 0;
		//     }
		//     if (iVar1 == 0x3fa) {
		//       return 0;
		//     }
		//     FUN_00a18260(param_1,param_1 & 0xffffffff);
		//   }
		//   uVar2 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0145c8a0);
		//   uVar3 = FUN_00a1861c();
		//   lVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0145c398);
		//   FUN_00932a3c(lVar4,0);
		//   *(undefined8 *)(lVar4 + 0x18) = uVar2;
		//   *(undefined8 *)(lVar4 + 0x30) = uVar3;
		//   *(byte *)(lVar4 + 0x39) = unaff_w19 & 1;
		//   return lVar4;
		// }
	}

	// RVA: 0xA1FCD8
	internal void <CreateQuickMatch>b__0(AndroidJavaObject turnBasedMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass5_0$$<CreateQuickMatch>b__0 @ 0xA1FCD8
		// // internal void <CreateQuickMatch>b__0(AndroidJavaObject turnBasedMatch) { }
		//
		// int FUN_00a1fcd8(void)
		//
		// {
		//   char cVar1;
		//   char cVar2;
		//   int iVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   undefined1 in_w8;
		//   int iVar7;
		//   int iVar8;
		//   long unaff_x19;
		//   uint unaff_w21;
		//   long unaff_x22;
		//   long unaff_x24;
		//   int unaff_w25;
		//   long unaff_x26;
		//   int unaff_w27;
		//   undefined8 in_stack_00000018;
		//   undefined8 in_stack_00000030;
		//
		//   while( true ) {
		//     unaff_w21 = unaff_w21 + 1;
		//     *(undefined1 *)(unaff_x22 + unaff_x24) = in_w8;
		//     if (*(long *)(unaff_x26 + 0x28) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(*(long *)(unaff_x26 + 0x28) + 0x18) <= (int)unaff_w21) break;
		//     lVar6 = *(long *)(unaff_x26 + 0x28);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     unaff_x24 = (long)(int)unaff_w21;
		//     if (*(uint *)(lVar6 + 0x18) <= unaff_w21) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     in_w8 = *(undefined1 *)(lVar6 + unaff_x24 + 0x20);
		//   }
		//   while( true ) {
		//     unaff_w27 = unaff_w27 + 1;
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar3 = FUN_00bd47c8();
		//     if (iVar3 <= unaff_w27) break;
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00bd4a18();
		//     cVar2 = FUN_00a1ba98();
		//     if (cVar2 != '\x01') break;
		//     cVar2 = *(char *)(unaff_x22 + 2);
		//     if (cVar2 == '\0') {
		//       cVar2 = '\x02';
		//       *(undefined1 *)(unaff_x22 + 2) = 2;
		//     }
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00bd4a18();
		//     cVar1 = FUN_00a1bc08();
		//     *(char *)(unaff_x22 + 2) = cVar1 + cVar2;
		//   }
		//   do {
		//     if (in_stack_00000030._4_4_ == 0) {
		//       do {
		//         if (unaff_w25 + in_stack_00000018._4_4_ <= unaff_w25) {
		//           iVar3 = -1;
		//           break;
		//         }
		//         uVar5 = FUN_00a202f0();
		//         iVar3 = unaff_w25;
		//       } while ((uVar5 & 1) == 0);
		//     }
		//     else {
		//       iVar3 = FUN_00a1fadc();
		//     }
		//     if (iVar3 < 0) {
		//       return -1;
		//     }
		//     uVar5 = FUN_00a1f2e8();
		//     if ((uVar5 & 1) != 0) {
		//       return iVar3;
		//     }
		//     lVar6 = FUN_00a1be8c();
		//     if (lVar6 == 0) {
		//       iVar8 = 1;
		//       iVar7 = 1;
		//     }
		//     else {
		//       lVar6 = *(long *)(lVar6 + 0x18);
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar7 = *(int *)(lVar6 + 0x18);
		//       iVar8 = *(int *)(lVar6 + 0x18);
		//     }
		//     in_stack_00000018._4_4_ = ((unaff_w25 - iVar3) + in_stack_00000018._4_4_) - iVar8;
		//     unaff_w25 = iVar7 + iVar3;
		//     if (in_stack_00000018._4_4_ < 1) {
		//       return -1;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0xA1FD5C
	internal void <CreateQuickMatch>b__1(AndroidJavaObject e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass5_0$$<CreateQuickMatch>b__1 @ 0xA1FD5C
		// // internal void <CreateQuickMatch>b__1(AndroidJavaObject e) { }
		//
		// int thunk_FUN_00a1ff5c(void)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   int iVar4;
		//   int iVar5;
		//   int unaff_w25;
		//   int unaff_w26;
		//   undefined8 in_stack_00000030;
		//
		//   do {
		//     if (in_stack_00000030._4_4_ == 0) {
		//       do {
		//         if (unaff_w25 + unaff_w26 <= unaff_w25) {
		//           iVar1 = -1;
		//           break;
		//         }
		//         uVar2 = FUN_00a202f0();
		//         iVar1 = unaff_w25;
		//       } while ((uVar2 & 1) == 0);
		//     }
		//     else {
		//       iVar1 = FUN_00a1fadc();
		//     }
		//     if (iVar1 < 0) {
		//       return -1;
		//     }
		//     uVar2 = FUN_00a1f2e8();
		//     if ((uVar2 & 1) != 0) {
		//       return iVar1;
		//     }
		//     lVar3 = FUN_00a1be8c();
		//     if (lVar3 == 0) {
		//       iVar5 = 1;
		//       iVar4 = 1;
		//     }
		//     else {
		//       lVar3 = *(long *)(lVar3 + 0x18);
		//       if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar4 = *(int *)(lVar3 + 0x18);
		//       iVar5 = *(int *)(lVar3 + 0x18);
		//     }
		//     unaff_w26 = ((unaff_w25 - iVar1) + unaff_w26) - iVar5;
		//     unaff_w25 = iVar4 + iVar1;
		//     if (unaff_w26 < 1) {
		//       return -1;
		//     }
		//   } while( true );
		// }
	}
}
