// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4179 | Namespace: GooglePlayGames.BasicApi.Video | Type: VideoCapabilities
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Video
{
public class VideoCapabilities
{
	// Fields
	private bool mIsCameraSupported; // 0x10
	private bool mIsMicSupported; // 0x11
	private bool mIsWriteStorageSupported; // 0x12
	private bool[] mCaptureModesSupported; // 0x18
	private bool[] mQualityLevelsSupported; // 0x20

	// Properties
	public bool IsCameraSupported { get; }
	public bool IsMicSupported { get; }
	public bool IsWriteStorageSupported { get; }

	// Methods

	// RVA: 0x6DF298
	internal void .ctor(bool isCameraSupported, bool isMicSupported, bool isWriteStorageSupported, bool[] captureModesSupported, bool[] qualityLevelsSupported) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCapabilities$$.ctor @ 0x6DF298
		// // internal void .ctor(bool isCameraSupported, bool isMicSupported, bool isWriteStorageSupported, bool[] captureModesSupported, bool[] qualityLevelsSupported) { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6DF2FC
	public bool get_IsCameraSupported() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCapabilities$$get_IsCameraSupported @ 0x6DF2FC
		// // public bool get_IsCameraSupported() { }
		//
		// undefined8 FUN_006df2fc(void)
		//
		// {
		//   undefined4 uVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long *plVar3;
		//   long lVar4;
		//   long *unaff_x21;
		//   float fVar5;
		//   float fVar6;
		//   float fVar7;
		//   undefined4 uVar8;
		//
		//   fVar5 = *(float *)(unaff_x19 + 0x28);
		//   if (0.0 <= fVar5) {
		//     uVar8 = *(undefined4 *)(unaff_x19 + 0x20);
		//   }
		//   else {
		//     uVar1 = *(undefined4 *)(unaff_x19 + 0x20);
		//     uVar8 = *(undefined4 *)(unaff_x19 + 0x24);
		//     *(float *)(unaff_x19 + 0x28) = -fVar5;
		//     *(undefined4 *)(unaff_x19 + 0x48) = uVar1;
		//     *(undefined4 *)(unaff_x19 + 0x20) = uVar8;
		//     *(undefined4 *)(unaff_x19 + 0x24) = uVar1;
		//   }
		//   plVar3 = (long *)*unaff_x21;
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar3 + 0x4e8))(uVar8,plVar3,*(undefined8 *)(*plVar3 + 0x4f0));
		//   fVar6 = *(float *)(unaff_x19 + 0x20);
		//   fVar5 = *(float *)(unaff_x19 + 0x24);
		//   *(undefined4 *)(unaff_x19 + 0x44) = 0;
		//   fVar7 = fVar6;
		//   if (fVar5 <= fVar6) {
		//     fVar7 = fVar5;
		//     fVar5 = fVar6;
		//   }
		//   *(float *)(unaff_x19 + 0x38) = fVar5;
		//   *(float *)(unaff_x19 + 0x3c) = fVar7;
		//   *(float *)(unaff_x19 + 0x40) = fVar5 - fVar7;
		//   lVar4 = *unaff_x21;
		//   if (lVar4 != 0) {
		//     if (0.0 < *(float *)(unaff_x19 + 0x28)) {
		//       if (*(char *)(lVar4 + 0x38e) == '\0') {
		//         fVar5 = (*(float *)(unaff_x19 + 0x40) * *(float *)(unaff_x19 + 0x44)) /
		//                 *(float *)(unaff_x19 + 0x28);
		//         *(float *)(unaff_x19 + 0x4c) = fVar5;
		//         plVar3 = (long *)*unaff_x21;
		//         if (*(float *)(unaff_x19 + 0x24) <= *(float *)(unaff_x19 + 0x20)) {
		//           fVar5 = *(float *)(unaff_x19 + 0x38) - fVar5;
		//         }
		//         else {
		//           fVar5 = fVar5 + *(float *)(unaff_x19 + 0x3c);
		//         }
		//         if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         (**(code **)(*plVar3 + 0x4e8))(fVar5,plVar3,*(undefined8 *)(*plVar3 + 0x4f0));
		//         uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448ee8);
		//         FUN_0074f328(uVar2,0);
		//         *(undefined8 *)(unaff_x19 + 0x18) = uVar2;
		//         *(undefined4 *)(unaff_x19 + 0x10) = 2;
		//         uVar2 = 1;
		//       }
		//       else {
		//         if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         *(undefined1 *)(*unaff_x21 + 0x38e) = 0;
		//         if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = 0;
		//         *(undefined1 *)(*unaff_x21 + 0x38d) = 0;
		//       }
		//     }
		//     else {
		//       uVar2 = 0;
		//       *(undefined1 *)(lVar4 + 0x38d) = 0;
		//     }
		//     return uVar2;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6DF304
	public bool get_IsMicSupported() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCapabilities$$get_IsMicSupported @ 0x6DF304
		// // public bool get_IsMicSupported() { }
		//
		// undefined8 FUN_006df304(float param_1)
		//
		// {
		//   undefined4 uVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long *plVar3;
		//   long lVar4;
		//   long *unaff_x21;
		//   float *unaff_x22;
		//   float fVar5;
		//   float fVar6;
		//   float fVar7;
		//   undefined4 uVar8;
		//
		//   if (0.0 <= param_1) {
		//     uVar8 = *(undefined4 *)(unaff_x19 + 0x20);
		//   }
		//   else {
		//     uVar1 = *(undefined4 *)(unaff_x19 + 0x20);
		//     uVar8 = *(undefined4 *)(unaff_x19 + 0x24);
		//     *(float *)(unaff_x19 + 0x28) = -param_1;
		//     *(undefined4 *)(unaff_x19 + 0x48) = uVar1;
		//     *(undefined4 *)(unaff_x19 + 0x20) = uVar8;
		//     *(undefined4 *)(unaff_x19 + 0x24) = uVar1;
		//   }
		//   plVar3 = (long *)*unaff_x21;
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar3 + 0x4e8))(uVar8,plVar3,*(undefined8 *)(*plVar3 + 0x4f0));
		//   fVar5 = *(float *)(unaff_x19 + 0x20);
		//   fVar7 = *(float *)(unaff_x19 + 0x24);
		//   *(undefined4 *)(unaff_x19 + 0x44) = 0;
		//   fVar6 = fVar5;
		//   if (fVar7 <= fVar5) {
		//     fVar6 = fVar7;
		//     fVar7 = fVar5;
		//   }
		//   *(float *)(unaff_x19 + 0x38) = fVar7;
		//   *(float *)(unaff_x19 + 0x3c) = fVar6;
		//   *(float *)(unaff_x19 + 0x40) = fVar7 - fVar6;
		//   lVar4 = *unaff_x21;
		//   if (lVar4 != 0) {
		//     if (0.0 < *unaff_x22) {
		//       if (*(char *)(lVar4 + 0x38e) == '\0') {
		//         fVar7 = (*(float *)(unaff_x19 + 0x40) * *(float *)(unaff_x19 + 0x44)) /
		//                 *(float *)(unaff_x19 + 0x28);
		//         *(float *)(unaff_x19 + 0x4c) = fVar7;
		//         plVar3 = (long *)*unaff_x21;
		//         if (*(float *)(unaff_x19 + 0x24) <= *(float *)(unaff_x19 + 0x20)) {
		//           fVar7 = *(float *)(unaff_x19 + 0x38) - fVar7;
		//         }
		//         else {
		//           fVar7 = fVar7 + *(float *)(unaff_x19 + 0x3c);
		//         }
		//         if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         (**(code **)(*plVar3 + 0x4e8))(fVar7,plVar3,*(undefined8 *)(*plVar3 + 0x4f0));
		//         uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448ee8);
		//         FUN_0074f328(uVar2,0);
		//         *(undefined8 *)(unaff_x19 + 0x18) = uVar2;
		//         *(undefined4 *)(unaff_x19 + 0x10) = 2;
		//         uVar2 = 1;
		//       }
		//       else {
		//         if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         *(undefined1 *)(*unaff_x21 + 0x38e) = 0;
		//         if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = 0;
		//         *(undefined1 *)(*unaff_x21 + 0x38d) = 0;
		//       }
		//     }
		//     else {
		//       uVar2 = 0;
		//       *(undefined1 *)(lVar4 + 0x38d) = 0;
		//     }
		//     return uVar2;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6DF30C
	public bool get_IsWriteStorageSupported() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCapabilities$$get_IsWriteStorageSupported @ 0x6DF30C
		// // public bool get_IsWriteStorageSupported() { }
		//
		// undefined8 FUN_006df30c(float param_1)
		//
		// {
		//   undefined4 uVar1;
		//   undefined4 uVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   long *plVar4;
		//   long lVar5;
		//   long *unaff_x21;
		//   float *unaff_x22;
		//   float fVar6;
		//   float fVar7;
		//   float fVar8;
		//
		//   uVar1 = *(undefined4 *)(unaff_x19 + 0x20);
		//   uVar2 = *(undefined4 *)(unaff_x19 + 0x24);
		//   *(float *)(unaff_x19 + 0x28) = -param_1;
		//   *(undefined4 *)(unaff_x19 + 0x48) = uVar1;
		//   *(undefined4 *)(unaff_x19 + 0x20) = uVar2;
		//   *(undefined4 *)(unaff_x19 + 0x24) = uVar1;
		//   plVar4 = (long *)*unaff_x21;
		//   if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar4 + 0x4e8))(uVar2,plVar4,*(undefined8 *)(*plVar4 + 0x4f0));
		//   fVar6 = *(float *)(unaff_x19 + 0x20);
		//   fVar8 = *(float *)(unaff_x19 + 0x24);
		//   *(undefined4 *)(unaff_x19 + 0x44) = 0;
		//   fVar7 = fVar6;
		//   if (fVar8 <= fVar6) {
		//     fVar7 = fVar8;
		//     fVar8 = fVar6;
		//   }
		//   *(float *)(unaff_x19 + 0x38) = fVar8;
		//   *(float *)(unaff_x19 + 0x3c) = fVar7;
		//   *(float *)(unaff_x19 + 0x40) = fVar8 - fVar7;
		//   lVar5 = *unaff_x21;
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (0.0 < *unaff_x22) {
		//     if (*(char *)(lVar5 + 0x38e) == '\0') {
		//       fVar8 = (*(float *)(unaff_x19 + 0x40) * *(float *)(unaff_x19 + 0x44)) /
		//               *(float *)(unaff_x19 + 0x28);
		//       *(float *)(unaff_x19 + 0x4c) = fVar8;
		//       plVar4 = (long *)*unaff_x21;
		//       if (*(float *)(unaff_x19 + 0x24) <= *(float *)(unaff_x19 + 0x20)) {
		//         fVar8 = *(float *)(unaff_x19 + 0x38) - fVar8;
		//       }
		//       else {
		//         fVar8 = fVar8 + *(float *)(unaff_x19 + 0x3c);
		//       }
		//       if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*plVar4 + 0x4e8))(fVar8,plVar4,*(undefined8 *)(*plVar4 + 0x4f0));
		//       uVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448ee8);
		//       FUN_0074f328(uVar3,0);
		//       *(undefined8 *)(unaff_x19 + 0x18) = uVar3;
		//       *(undefined4 *)(unaff_x19 + 0x10) = 2;
		//       uVar3 = 1;
		//     }
		//     else {
		//       if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined1 *)(*unaff_x21 + 0x38e) = 0;
		//       if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = 0;
		//       *(undefined1 *)(*unaff_x21 + 0x38d) = 0;
		//     }
		//   }
		//   else {
		//     uVar3 = 0;
		//     *(undefined1 *)(lVar5 + 0x38d) = 0;
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0x6DF314
	public bool SupportsCaptureMode(VideoCaptureMode captureMode) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCapabilities$$SupportsCaptureMode @ 0x6DF314
		// // public bool SupportsCaptureMode(VideoCaptureMode captureMode) { }
		//
		// undefined8 FUN_006df314(undefined4 param_1)
		//
		// {
		//   undefined8 uVar1;
		//   undefined4 in_w8;
		//   undefined4 in_w9;
		//   long unaff_x19;
		//   long *plVar2;
		//   long lVar3;
		//   long *unaff_x21;
		//   float *unaff_x22;
		//   float fVar4;
		//   float fVar5;
		//   float fVar6;
		//
		//   *(undefined4 *)(unaff_x19 + 0x28) = param_1;
		//   *(undefined4 *)(unaff_x19 + 0x48) = in_w8;
		//   *(undefined4 *)(unaff_x19 + 0x20) = in_w9;
		//   *(undefined4 *)(unaff_x19 + 0x24) = in_w8;
		//   plVar2 = (long *)*unaff_x21;
		//   if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar2 + 0x4e8))(plVar2,*(undefined8 *)(*plVar2 + 0x4f0));
		//   fVar4 = *(float *)(unaff_x19 + 0x20);
		//   fVar6 = *(float *)(unaff_x19 + 0x24);
		//   *(undefined4 *)(unaff_x19 + 0x44) = 0;
		//   fVar5 = fVar4;
		//   if (fVar6 <= fVar4) {
		//     fVar5 = fVar6;
		//     fVar6 = fVar4;
		//   }
		//   *(float *)(unaff_x19 + 0x38) = fVar6;
		//   *(float *)(unaff_x19 + 0x3c) = fVar5;
		//   *(float *)(unaff_x19 + 0x40) = fVar6 - fVar5;
		//   lVar3 = *unaff_x21;
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (0.0 < *unaff_x22) {
		//     if (*(char *)(lVar3 + 0x38e) == '\0') {
		//       fVar6 = (*(float *)(unaff_x19 + 0x40) * *(float *)(unaff_x19 + 0x44)) /
		//               *(float *)(unaff_x19 + 0x28);
		//       *(float *)(unaff_x19 + 0x4c) = fVar6;
		//       plVar2 = (long *)*unaff_x21;
		//       if (*(float *)(unaff_x19 + 0x24) <= *(float *)(unaff_x19 + 0x20)) {
		//         fVar6 = *(float *)(unaff_x19 + 0x38) - fVar6;
		//       }
		//       else {
		//         fVar6 = fVar6 + *(float *)(unaff_x19 + 0x3c);
		//       }
		//       if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*plVar2 + 0x4e8))(fVar6,plVar2,*(undefined8 *)(*plVar2 + 0x4f0));
		//       uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448ee8);
		//       FUN_0074f328(uVar1,0);
		//       *(undefined8 *)(unaff_x19 + 0x18) = uVar1;
		//       *(undefined4 *)(unaff_x19 + 0x10) = 2;
		//       uVar1 = 1;
		//     }
		//     else {
		//       if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined1 *)(*unaff_x21 + 0x38e) = 0;
		//       if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar1 = 0;
		//       *(undefined1 *)(*unaff_x21 + 0x38d) = 0;
		//     }
		//   }
		//   else {
		//     uVar1 = 0;
		//     *(undefined1 *)(lVar3 + 0x38d) = 0;
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0x6DF4D8
	public bool SupportsQualityLevel(VideoQualityLevel qualityLevel) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCapabilities$$SupportsQualityLevel @ 0x6DF4D8
		// // public bool SupportsQualityLevel(VideoQualityLevel qualityLevel) { }
		//
		// void FUN_006df4d8(undefined8 *param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_2,0,*param_1);
		// }
	}

	// RVA: 0x6DF5A4
	public override string ToString() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCapabilities$$ToString @ 0x6DF5A4
		// // public override string ToString() { }
		//
		// undefined8 FUN_006df5a4(long param_1)
		//
		// {
		//   return *(undefined8 *)(param_1 + 0x3a0);
		// }
	}
}
}
