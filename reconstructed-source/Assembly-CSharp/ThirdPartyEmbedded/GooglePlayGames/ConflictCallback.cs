// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4185 | Namespace: GooglePlayGames.BasicApi.SavedGame | Type: ConflictCallback
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.SavedGame
{
public sealed class ConflictCallback : MulticastDelegate
{
	// Methods

	// RVA: 0x6DE268
	public void .ctor(object object, IntPtr method) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConflictCallback$$.ctor @ 0x6DE268
		// // public void .ctor(object object, IntPtr method) { }
		//
		// void FUN_006de268(undefined1 param_1 [16],undefined4 param_2,undefined1 param_3 [16],
		//                  undefined4 param_4)
		//
		// {
		//   ulong uVar1;
		//   long *unaff_x19;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_0074cc70(&stack0x00000018,0);
		//   (**(code **)(*unaff_x19 + 0x3f8))();
		//   uStack0000000000000004 = param_2;
		//   uStack000000000000000c = param_4;
		//   uVar1 = FUN_00ba3464(uStack0000000000000018,uStack000000000000001c);
		//   if ((uVar1 & 1) == 0) {
		//     (**(code **)(*unaff_x19 + 0x1c8))();
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DE278
	public virtual void Invoke(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConflictCallback$$Invoke @ 0x6DE278
		// // public virtual void Invoke(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData) { }
		//
		// void FUN_006de278(undefined1 param_1 [16],undefined4 param_2,undefined1 param_3 [16],
		//                  undefined4 param_4)
		//
		// {
		//   ulong uVar1;
		//   long *unaff_x19;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uStack0000000000000004 = param_2;
		//   (**(code **)(*unaff_x19 + 0x3f8))();
		//   uStack000000000000000c = param_4;
		//   uVar1 = FUN_00ba3464(uStack0000000000000018,uStack000000000000001c);
		//   if ((uVar1 & 1) == 0) {
		//     (**(code **)(*unaff_x19 + 0x1c8))();
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DEAB4
	public virtual IAsyncResult BeginInvoke(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData, AsyncCallback callback, object object) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConflictCallback$$BeginInvoke @ 0x6DEAB4
		// // public virtual IAsyncResult BeginInvoke(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData, AsyncCallback callback, object object) { }
		//
		// void FUN_006deab4(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   float fVar4;
		//   undefined8 uVar5;
		//   undefined8 unaff_d9;
		//   undefined8 unaff_d10;
		//   undefined8 unaff_d11;
		//
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00719230();
		//   fVar4 = *(float *)((long)unaff_x19 + 0x37c);
		//   if (fVar4 != 0.0 && fVar4 < 0.0 == NAN(fVar4)) {
		//     lVar1 = FUN_006de5d4();
		//     if (lVar1 == 0) {
		//       (**(code **)(*unaff_x19 + 0x4b8))();
		//     }
		//     (**(code **)(*unaff_x19 + 0x4f8))(*(undefined4 *)((long)unaff_x19 + 0x37c));
		//   }
		//   if (*(char *)((long)unaff_x19 + 0x38c) != '\0') {
		//     if (unaff_x19[0x3b] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = FUN_007139d4(unaff_x19[0x3b],0);
		//     uVar3 = FUN_00bd798c(uVar2,0);
		//     if ((uVar3 & 1) == 0) {
		//       if (unaff_x19[0x3b] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = FUN_007139d4(unaff_x19[0x3b],0);
		//     }
		//     else {
		//       uVar2 = FUN_00bd5bc0(unaff_x19 + 0x70,0);
		//     }
		//     uVar5 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     lVar1 = FUN_006de6d8();
		//     if (lVar1 == 0) {
		//       lVar1 = (**(code **)(*unaff_x19 + 0x4c8))();
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_007121fc(uVar5,unaff_d9,unaff_d10,unaff_d11,uVar2,lVar1,0);
		//     return;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DEAE8
	public virtual void EndInvoke(IAsyncResult result) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConflictCallback$$EndInvoke @ 0x6DEAE8
		// // public virtual void EndInvoke(IAsyncResult result) { }
		//
		// void FUN_006deae8(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *unaff_x19;
		//   float fVar4;
		//   undefined8 uVar5;
		//   undefined8 unaff_d9;
		//   undefined8 unaff_d10;
		//   undefined8 unaff_d11;
		//
		//   FUN_00719230();
		//   fVar4 = *(float *)((long)unaff_x19 + 0x37c);
		//   if (fVar4 != 0.0 && fVar4 < 0.0 == NAN(fVar4)) {
		//     lVar1 = FUN_006de5d4();
		//     if (lVar1 == 0) {
		//       (**(code **)(*unaff_x19 + 0x4b8))();
		//     }
		//     (**(code **)(*unaff_x19 + 0x4f8))(*(undefined4 *)((long)unaff_x19 + 0x37c));
		//   }
		//   if (*(char *)((long)unaff_x19 + 0x38c) != '\0') {
		//     if (unaff_x19[0x3b] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = FUN_007139d4(unaff_x19[0x3b],0);
		//     uVar3 = FUN_00bd798c(uVar2,0);
		//     if ((uVar3 & 1) == 0) {
		//       if (unaff_x19[0x3b] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = FUN_007139d4(unaff_x19[0x3b],0);
		//     }
		//     else {
		//       uVar2 = FUN_00bd5bc0(unaff_x19 + 0x70,0);
		//     }
		//     uVar5 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     lVar1 = FUN_006de6d8();
		//     if (lVar1 == 0) {
		//       lVar1 = (**(code **)(*unaff_x19 + 0x4c8))();
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_007121fc(uVar5,unaff_d9,unaff_d10,unaff_d11,uVar2,lVar1,0);
		//     return;
		//   }
		//   return;
		// }
	}
}
}
