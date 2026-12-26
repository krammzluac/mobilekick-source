// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4181 | Namespace: GooglePlayGames.BasicApi.Video | Type: VideoCaptureState
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Video
{
public class VideoCaptureState
{
	// Fields
	private bool mIsCapturing; // 0x10
	private VideoCaptureMode mCaptureMode; // 0x14
	private VideoQualityLevel mQualityLevel; // 0x18
	private bool mIsOverlayVisible; // 0x1C
	private bool mIsPaused; // 0x1D

	// Properties
	public bool IsCapturing { get; }
	public VideoCaptureMode CaptureMode { get; }
	public VideoQualityLevel QualityLevel { get; }
	public bool IsOverlayVisible { get; }
	public bool IsPaused { get; }

	// Methods

	// RVA: 0x6DFA5C
	internal void .ctor(bool isCapturing, VideoCaptureMode captureMode, VideoQualityLevel qualityLevel, bool isOverlayVisible, bool isPaused) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCaptureState$$.ctor @ 0x6DFA5C
		// // internal void .ctor(bool isCapturing, VideoCaptureMode captureMode, VideoQualityLevel qualityLevel, bool isOverlayVisible, bool isPaused) { }
		//
		// void FUN_006dfa5c(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined1 param_4 [16],
		//                  undefined4 param_5,undefined8 param_6)
		//
		// {
		//   undefined *puVar1;
		//   float *unaff_x19;
		//   undefined4 *unaff_x20;
		//   long *unaff_x21;
		//   int iVar2;
		//   float fVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   uint uStack0000000000000018;
		//   uint uStack000000000000001c;
		//
		//   (**(code **)(param_1 + 0x3d8))(param_6,*(undefined8 *)(param_1 + 0x3e0));
		//   uStack0000000000000004 = param_3;
		//   uStack000000000000000c = param_5;
		//   uVar4 = FUN_00ba3280();
		//   (**(code **)(*unaff_x21 + 0x3d8))();
		//   uStack0000000000000004 = param_3;
		//   uStack000000000000000c = param_5;
		//   fVar3 = (float)FUN_00ba33ac();
		//   FUN_00ba323c(uVar4,fVar3 - *unaff_x19,*unaff_x20,&stack0x00000010,0);
		//   puVar1 = PTR_DAT_0145a070;
		//   if (0 < (int)unaff_x21[0x72]) {
		//     uVar5 = (ulong)uStack0000000000000010;
		//     uVar6 = (ulong)uStack0000000000000014;
		//     uVar7 = (ulong)uStack0000000000000018;
		//     uVar8 = (ulong)uStack000000000000001c;
		//     iVar2 = 0;
		//     do {
		//       if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_007126ac(uVar5,uVar6,uVar7,uVar8);
		//       uVar6 = (ulong)uStack0000000000000014;
		//       uVar7 = (ulong)uStack0000000000000018;
		//       uVar8 = (ulong)uStack000000000000001c;
		//       uVar5 = (**(code **)(*unaff_x21 + 0x508))(uStack0000000000000010);
		//       uStack0000000000000010 = (uint)uVar5;
		//       uStack0000000000000014 = (uint)uVar6;
		//       uStack0000000000000018 = (uint)uVar7;
		//       uStack000000000000001c = (uint)uVar8;
		//       iVar2 = iVar2 + 1;
		//     } while (iVar2 < (int)unaff_x21[0x72]);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DFAC0
	public bool get_IsCapturing() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCaptureState$$get_IsCapturing @ 0x6DFAC0
		// // public bool get_IsCapturing() { }
		//
		// void FUN_006dfac0(void)
		//
		// {
		//   undefined *puVar1;
		//   long *unaff_x21;
		//   int iVar2;
		//   ulong uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   undefined4 uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   uint uStack0000000000000018;
		//   uint uStack000000000000001c;
		//
		//   FUN_00ba323c();
		//   puVar1 = PTR_DAT_0145a070;
		//   if (0 < (int)unaff_x21[0x72]) {
		//     uVar3 = _uStack0000000000000010 & 0xffffffff;
		//     uVar4 = (ulong)uStack0000000000000014;
		//     uVar5 = _uStack0000000000000018 & 0xffffffff;
		//     uVar6 = (ulong)uStack000000000000001c;
		//     iVar2 = 0;
		//     do {
		//       if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_007126ac(uVar3,uVar4,uVar5,uVar6);
		//       uVar4 = (ulong)uStack0000000000000014;
		//       uVar5 = (ulong)uStack0000000000000018;
		//       uVar6 = (ulong)uStack000000000000001c;
		//       uVar3 = (**(code **)(*unaff_x21 + 0x508))(uStack0000000000000010);
		//       uStack0000000000000010 = (undefined4)uVar3;
		//       uStack0000000000000014 = (uint)uVar4;
		//       uStack0000000000000018 = (uint)uVar5;
		//       uStack000000000000001c = (uint)uVar6;
		//       iVar2 = iVar2 + 1;
		//     } while (iVar2 < (int)unaff_x21[0x72]);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DFAC8
	public VideoCaptureMode get_CaptureMode() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCaptureState$$get_CaptureMode @ 0x6DFAC8
		// // public VideoCaptureMode get_CaptureMode() { }
		//
		// void FUN_006dfac8(void)
		//
		// {
		//   undefined *puVar1;
		//   int in_w8;
		//   long *unaff_x21;
		//   int iVar2;
		//   ulong uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   undefined4 uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   uint uStack0000000000000018;
		//   uint uStack000000000000001c;
		//
		//   puVar1 = PTR_DAT_0145a070;
		//   if (0 < in_w8) {
		//     uVar3 = _uStack0000000000000010 & 0xffffffff;
		//     uVar4 = (ulong)uStack0000000000000014;
		//     uVar5 = _uStack0000000000000018 & 0xffffffff;
		//     uVar6 = (ulong)uStack000000000000001c;
		//     iVar2 = 0;
		//     do {
		//       if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_007126ac(uVar3,uVar4,uVar5,uVar6);
		//       uVar4 = (ulong)uStack0000000000000014;
		//       uVar5 = (ulong)uStack0000000000000018;
		//       uVar6 = (ulong)uStack000000000000001c;
		//       uVar3 = (**(code **)(*unaff_x21 + 0x508))(uStack0000000000000010);
		//       uStack0000000000000010 = (undefined4)uVar3;
		//       uStack0000000000000014 = (uint)uVar4;
		//       uStack0000000000000018 = (uint)uVar5;
		//       uStack000000000000001c = (uint)uVar6;
		//       iVar2 = iVar2 + 1;
		//     } while (iVar2 < (int)unaff_x21[0x72]);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DFAD0
	public VideoQualityLevel get_QualityLevel() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCaptureState$$get_QualityLevel @ 0x6DFAD0
		// // public VideoQualityLevel get_QualityLevel() { }
		//
		// void FUN_006dfad0(void)
		//
		// {
		//   undefined *puVar1;
		//   long *unaff_x21;
		//   int iVar2;
		//   ulong uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   undefined4 uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   uint uStack0000000000000018;
		//   uint uStack000000000000001c;
		//
		//   puVar1 = PTR_DAT_0145a070;
		//   uVar3 = _uStack0000000000000010 & 0xffffffff;
		//   uVar4 = (ulong)uStack0000000000000014;
		//   uVar5 = _uStack0000000000000018 & 0xffffffff;
		//   uVar6 = (ulong)uStack000000000000001c;
		//   iVar2 = 0;
		//   do {
		//     if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_007126ac(uVar3,uVar4,uVar5,uVar6);
		//     uVar4 = (ulong)uStack0000000000000014;
		//     uVar5 = (ulong)uStack0000000000000018;
		//     uVar6 = (ulong)uStack000000000000001c;
		//     uVar3 = (**(code **)(*unaff_x21 + 0x508))(uStack0000000000000010);
		//     uStack0000000000000010 = (undefined4)uVar3;
		//     uStack0000000000000014 = (uint)uVar4;
		//     uStack0000000000000018 = (uint)uVar5;
		//     uStack000000000000001c = (uint)uVar6;
		//     iVar2 = iVar2 + 1;
		//   } while (iVar2 < (int)unaff_x21[0x72]);
		//   return;
		// }
	}

	// RVA: 0x6DFAD8
	public bool get_IsOverlayVisible() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCaptureState$$get_IsOverlayVisible @ 0x6DFAD8
		// // public bool get_IsOverlayVisible() { }
		//
		// void FUN_006dfad8(void)
		//
		// {
		//   long *unaff_x21;
		//   int iVar1;
		//   long unaff_x24;
		//   long *plVar2;
		//   ulong uVar3;
		//   ulong uVar4;
		//   undefined8 unaff_d8;
		//   ulong unaff_d9;
		//   undefined4 uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   uint uStack0000000000000018;
		//   uint uStack000000000000001c;
		//
		//   uVar3 = _uStack0000000000000018 & 0xffffffff;
		//   uVar4 = (ulong)uStack000000000000001c;
		//   plVar2 = *(long **)(unaff_x24 + 0x70);
		//   iVar1 = 0;
		//   do {
		//     if (((*(byte *)(*plVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(*plVar2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_007126ac(unaff_d8,unaff_d9,uVar3,uVar4);
		//     unaff_d9 = (ulong)uStack0000000000000014;
		//     uVar3 = (ulong)uStack0000000000000018;
		//     uVar4 = (ulong)uStack000000000000001c;
		//     unaff_d8 = (**(code **)(*unaff_x21 + 0x508))(uStack0000000000000010);
		//     uStack0000000000000010 = (undefined4)unaff_d8;
		//     uStack0000000000000014 = (uint)unaff_d9;
		//     uStack0000000000000018 = (uint)uVar3;
		//     uStack000000000000001c = (uint)uVar4;
		//     iVar1 = iVar1 + 1;
		//   } while (iVar1 < (int)unaff_x21[0x72]);
		//   return;
		// }
	}

	// RVA: 0x6DFAE0
	public bool get_IsPaused() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCaptureState$$get_IsPaused @ 0x6DFAE0
		// // public bool get_IsPaused() { }
		//
		// void FUN_006dfae0(void)
		//
		// {
		//   long *unaff_x21;
		//   int iVar1;
		//   long *unaff_x24;
		//   undefined8 unaff_d8;
		//   ulong unaff_d9;
		//   ulong unaff_d10;
		//   ulong unaff_d11;
		//   undefined4 uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   uint uStack0000000000000018;
		//   uint uStack000000000000001c;
		//
		//   iVar1 = 0;
		//   do {
		//     if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_007126ac(unaff_d8,unaff_d9,unaff_d10,unaff_d11);
		//     unaff_d9 = (ulong)uStack0000000000000014;
		//     unaff_d10 = (ulong)uStack0000000000000018;
		//     unaff_d11 = (ulong)uStack000000000000001c;
		//     unaff_d8 = (**(code **)(*unaff_x21 + 0x508))(uStack0000000000000010);
		//     uStack0000000000000010 = (undefined4)unaff_d8;
		//     uStack0000000000000014 = (uint)unaff_d9;
		//     uStack0000000000000018 = (uint)unaff_d10;
		//     uStack000000000000001c = (uint)unaff_d11;
		//     iVar1 = iVar1 + 1;
		//   } while (iVar1 < (int)unaff_x21[0x72]);
		//   return;
		// }
	}

	// RVA: 0x6DFAE8
	public override string ToString() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCaptureState$$ToString @ 0x6DFAE8
		// // public override string ToString() { }
		//
		// void FUN_006dfae8(long param_1)
		//
		// {
		//   long *unaff_x21;
		//   int unaff_w23;
		//   long *unaff_x24;
		//   undefined8 unaff_d8;
		//   ulong unaff_d9;
		//   ulong unaff_d10;
		//   ulong unaff_d11;
		//   undefined4 uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   uint uStack0000000000000018;
		//   uint uStack000000000000001c;
		//
		//   while( true ) {
		//     if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_007126ac(unaff_d8,unaff_d9,unaff_d10,unaff_d11);
		//     unaff_d9 = (ulong)uStack0000000000000014;
		//     unaff_d10 = (ulong)uStack0000000000000018;
		//     unaff_d11 = (ulong)uStack000000000000001c;
		//     unaff_d8 = (**(code **)(*unaff_x21 + 0x508))(uStack0000000000000010);
		//     uStack0000000000000010 = (undefined4)unaff_d8;
		//     uStack0000000000000014 = (uint)unaff_d9;
		//     uStack0000000000000018 = (uint)unaff_d10;
		//     uStack000000000000001c = (uint)unaff_d11;
		//     unaff_w23 = unaff_w23 + 1;
		//     if ((int)unaff_x21[0x72] <= unaff_w23) break;
		//     param_1 = *unaff_x24;
		//   }
		//   return;
		// }
	}
}
}
