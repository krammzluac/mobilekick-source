// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4133 | Namespace: GooglePlayGames.Android | Type: AndroidVideoClient
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.Android
{
internal class AndroidVideoClient : IVideoClient
{
	// Fields
	private AndroidJavaObject mVideosClient; // 0x10
	private bool mIsCaptureSupported; // 0x18
	private AndroidVideoClient.OnCaptureOverlayStateListenerProxy mOnCaptureOverlayStateListenerProxy; // 0x20

	// Methods

	// RVA: 0xA2157C
	public void .ctor(bool isCaptureSupported, AndroidJavaObject account) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient$$.ctor @ 0xA2157C
		// // public void .ctor(bool isCaptureSupported, AndroidJavaObject account) { }
		//
		// undefined8 FUN_00a2157c(void)
		//
		// {
		//   uint uVar1;
		//   uint unaff_w19;
		//
		//   uVar1 = unaff_w19 >> 8 & 0xff;
		//   if (uVar1 < 0x33) {
		//     if ((unaff_w19 & 0xffff) < 0x309d) {
		//       if ((unaff_w19 & 0xffff) < 0x3099) {
		//         return 0;
		//       }
		//     }
		//     else if (uVar1 < 0x31) {
		//       if ((unaff_w19 & 0xffff) != 0x30fb) {
		//         return 0;
		//       }
		//     }
		//     else if ((unaff_w19 - 0x32d0 & 0xffff) < 0x2f) {
		//       return 0;
		//     }
		//   }
		//   return 1;
		// }
	}

	// RVA: 0xA217CC
	public void GetCaptureCapabilities(Action<ResponseStatus, VideoCapabilities> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient$$GetCaptureCapabilities @ 0xA217CC
		// // public void GetCaptureCapabilities(Action<ResponseStatus, VideoCapabilities> callback) { }
		//
		// ulong FUN_00a217cc(long param_1)
		//
		// {
		//   bool bVar1;
		//   char cVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   long lVar6;
		//   int unaff_w19;
		//   long *unaff_x20;
		//   int *unaff_x22;
		//   undefined2 unaff_w23;
		//   char unaff_w24;
		//   long unaff_x25;
		//   uint unaff_w26;
		//   char *unaff_x27;
		//   undefined8 in_stack_00000010;
		//   long in_stack_00000018;
		//   char *in_stack_00000020;
		//   ulong in_stack_00000028;
		//   long *in_stack_00000030;
		//   undefined8 in_stack_00000038;
		//
		// code_r0x00a217cc:
		//   FUN_005013d0(param_1);
		//   iVar3 = unaff_w19;
		// LAB_00a217d4:
		//   uVar4 = FUN_00a1c938(unaff_w23,unaff_w26);
		//   if ((uVar4 & 1) == 0) {
		//     if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00bd4a18();
		//     FUN_00a1c494();
		//     cVar2 = FUN_00a1ba98();
		//     if (cVar2 != '\x01') {
		//       iVar3 = FUN_00a1c704();
		//       *unaff_x27 = cVar2;
		//       cVar2 = FUN_00a1bb50();
		//       unaff_x27[1] = cVar2;
		//       if ((unaff_w26 >> 1 & 1) == 0) {
		//         cVar2 = FUN_00a1bc08();
		//         unaff_x27[2] = cVar2;
		//       }
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       cVar2 = FUN_00a19bf4(iVar3);
		//       unaff_x27[3] = cVar2;
		//       if ((in_stack_00000038._4_4_ != 3) && (unaff_w24 != '\0')) {
		//         cVar2 = unaff_w24 + '\x02';
		//         if (unaff_x27[2] != '\0') {
		//           cVar2 = unaff_w24;
		//         }
		//         unaff_x27[2] = cVar2;
		//       }
		//       *unaff_x22 = *unaff_x22 + -1;
		//       lVar5 = *in_stack_00000030;
		//       if (lVar5 == 0) {
		//         if (in_stack_00000038._4_4_ != 0) goto LAB_00a21c30;
		//         if (iVar3 < 0) {
		//           if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00bd4a18();
		//           iVar3 = FUN_00a1c494();
		//         }
		//         *unaff_x22 = *unaff_x22 + -1;
		//         cVar2 = FUN_00a1ba98();
		//         *unaff_x27 = cVar2;
		//         if (cVar2 == *in_stack_00000020) {
		//           cVar2 = FUN_00a1bb50();
		//           bVar1 = false;
		//           unaff_x27[1] = cVar2;
		//           if ((unaff_w26 >> 1 & 1) == 0) goto LAB_00a21a30;
		// LAB_00a21b14:
		//           if (bVar1 || (unaff_w26 & 2) == 0) {
		//             return 0;
		//           }
		//         }
		//         else {
		//           bVar1 = true;
		//           if ((unaff_w26 >> 1 & 1) != 0) goto LAB_00a21b14;
		// LAB_00a21a30:
		//           if (unaff_x27[1] != in_stack_00000020[1]) {
		//             return 0;
		//           }
		//           cVar2 = FUN_00a1bc08();
		//           unaff_x27[2] = cVar2;
		//           if (bVar1) {
		//             return 0;
		//           }
		//         }
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar5 = FUN_00a19bf4(iVar3);
		//         unaff_x27[3] = (char)lVar5;
		//         if (*unaff_x27 != '\x01') {
		//           *(int *)(in_stack_00000018 + 0x28) = iVar3;
		//         }
		//         goto LAB_00a21c20;
		//       }
		//       if (*(long *)(lVar5 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       *unaff_x22 = *unaff_x22 - *(int *)(*(long *)(lVar5 + 0x18) + 0x18);
		//       if ((in_stack_00000028 & 1) == 0) {
		//         return 0;
		//       }
		//       if (*in_stack_00000030 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(long *)(*in_stack_00000030 + 0x28) == 0) {
		//         if (*in_stack_00000030 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar5 = *(long *)(*in_stack_00000030 + 0x20);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00bd47c8(lVar5,0);
		//         if (*in_stack_00000030 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar5 = *(long *)(*in_stack_00000030 + 0x20);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00bd47c8(lVar5,0);
		//         uVar4 = FUN_00a20d98();
		//         return (ulong)((uint)(uVar4 >> 0x1f) & 1 ^ 1);
		//       }
		//       lVar6 = 0;
		//       do {
		//         unaff_x27[lVar6] = in_stack_00000020[lVar6];
		//         lVar6 = lVar6 + 1;
		//       } while (lVar6 != 4);
		//       *(undefined4 *)(in_stack_00000018 + 0x28) = 0xffffffff;
		//       *(char **)(in_stack_00000018 + 0x30) = unaff_x27;
		//       if (in_stack_00000038._4_4_ == 0) goto LAB_00a21c20;
		//       goto LAB_00a21c30;
		//     }
		//     unaff_w24 = FUN_00a1bc08();
		//   }
		//   unaff_w19 = iVar3 + -1;
		//   if (iVar3 < 1) {
		//     return 0;
		//   }
		//   if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   unaff_w23 = FUN_00bd4a18();
		//   param_1 = *unaff_x20;
		//   iVar3 = unaff_w19;
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) == 0) || (*(int *)(param_1 + 0xd8) != 0))
		//   goto LAB_00a217d4;
		//   goto code_r0x00a217cc;
		// LAB_00a21c20:
		//   in_stack_00000010._4_4_ = in_stack_00000010._4_4_ + 1;
		//   if (in_stack_00000028._4_4_ <= in_stack_00000010._4_4_) {
		// LAB_00a21c30:
		//     uVar4 = FUN_00a21498(lVar5,unaff_w26);
		//     return uVar4;
		//   }
		//   if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00bd4a18();
		//   lVar5 = FUN_00a1ba98();
		//   if (((uint)lVar5 & 0xff) != 1) goto LAB_00a21c30;
		//   if ((unaff_w26 >> 1 & 1) == 0) {
		//     cVar2 = unaff_x27[2];
		//     if (cVar2 == '\0') {
		//       cVar2 = '\x02';
		//       unaff_x27[2] = '\x02';
		//     }
		//     if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00bd4a18();
		//     lVar5 = FUN_00a1bc08();
		//     unaff_x27[2] = (char)lVar5 + cVar2;
		//   }
		//   goto LAB_00a21c20;
		// }
	}

	// RVA: 0xA21A40
	public void ShowCaptureOverlay() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient$$ShowCaptureOverlay @ 0xA21A40
		// // public void ShowCaptureOverlay() { }
		//
		// undefined8 FUN_00a21a40(void)
		//
		// {
		//   char cVar1;
		//   undefined8 uVar2;
		//   undefined4 unaff_w19;
		//   ulong unaff_x20;
		//   long unaff_x25;
		//   uint unaff_w26;
		//   char *unaff_x27;
		//   undefined8 in_stack_00000010;
		//   long in_stack_00000018;
		//   undefined8 in_stack_00000028;
		//
		//   cVar1 = FUN_00a1bc08();
		//   unaff_x27[2] = cVar1;
		//   if ((unaff_x20 & 1) != 0) {
		//     return 0;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_00a19bf4(unaff_w19);
		//   unaff_x27[3] = (char)uVar2;
		//   if (*unaff_x27 != '\x01') {
		//     *(undefined4 *)(in_stack_00000018 + 0x28) = unaff_w19;
		//   }
		//   while (in_stack_00000010._4_4_ = in_stack_00000010._4_4_ + 1,
		//         in_stack_00000010._4_4_ < in_stack_00000028._4_4_) {
		//     if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00bd4a18();
		//     uVar2 = FUN_00a1ba98();
		//     if (((uint)uVar2 & 0xff) != 1) break;
		//     if ((unaff_w26 >> 1 & 1) == 0) {
		//       cVar1 = unaff_x27[2];
		//       if (cVar1 == '\0') {
		//         cVar1 = '\x02';
		//         unaff_x27[2] = '\x02';
		//       }
		//       if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00bd4a18();
		//       uVar2 = FUN_00a1bc08();
		//       unaff_x27[2] = (char)uVar2 + cVar1;
		//     }
		//   }
		//   uVar2 = FUN_00a21498(uVar2,unaff_w26);
		//   return uVar2;
		// }
	}

	// RVA: 0xA21A48
	public void GetCaptureState(Action<ResponseStatus, VideoCaptureState> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient$$GetCaptureState @ 0xA21A48
		// // public void GetCaptureState(Action<ResponseStatus, VideoCaptureState> callback) { }
		//
		// undefined8 FUN_00a21a48(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   char cVar1;
		//   undefined8 uVar2;
		//   undefined4 unaff_w19;
		//   ulong unaff_x20;
		//   long unaff_x25;
		//   uint unaff_w26;
		//   char *unaff_x27;
		//   undefined8 in_stack_00000010;
		//   long in_stack_00000018;
		//   undefined8 in_stack_00000028;
		//
		//   cVar1 = FUN_00a1bc08(param_1,param_2,0);
		//   unaff_x27[2] = cVar1;
		//   if ((unaff_x20 & 1) != 0) {
		//     return 0;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_00a19bf4(unaff_w19);
		//   unaff_x27[3] = (char)uVar2;
		//   if (*unaff_x27 != '\x01') {
		//     *(undefined4 *)(in_stack_00000018 + 0x28) = unaff_w19;
		//   }
		//   while (in_stack_00000010._4_4_ = in_stack_00000010._4_4_ + 1,
		//         in_stack_00000010._4_4_ < in_stack_00000028._4_4_) {
		//     if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00bd4a18();
		//     uVar2 = FUN_00a1ba98();
		//     if (((uint)uVar2 & 0xff) != 1) break;
		//     if ((unaff_w26 >> 1 & 1) == 0) {
		//       cVar1 = unaff_x27[2];
		//       if (cVar1 == '\0') {
		//         cVar1 = '\x02';
		//         unaff_x27[2] = '\x02';
		//       }
		//       if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00bd4a18();
		//       uVar2 = FUN_00a1bc08();
		//       unaff_x27[2] = (char)uVar2 + cVar1;
		//     }
		//   }
		//   uVar2 = FUN_00a21498(uVar2,unaff_w26);
		//   return uVar2;
		// }
	}

	// RVA: 0xA21CBC
	public void IsCaptureAvailable(VideoCaptureMode captureMode, Action<ResponseStatus, bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient$$IsCaptureAvailable @ 0xA21CBC
		// // public void IsCaptureAvailable(VideoCaptureMode captureMode, Action<ResponseStatus, bool> callback) { }
		//
		// void FUN_00a21cbc(undefined8 param_1)
		//
		// {
		//   undefined *puVar1;
		//   byte bVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//
		//   bVar2 = thunk_FUN_00bd73c0(param_1,*(undefined8 *)PTR_DAT_01439cd0,0);
		//   puVar1 = PTR_DAT_01433cb0;
		//   **(byte **)(*(long *)PTR_DAT_01433cb0 + 0xb8) = bVar2 & 1;
		//   if (((*(byte *)(*(long *)PTR_DAT_01450130 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01450130 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = FUN_00b62104(0);
		//   uVar4 = thunk_FUN_0052cc84(*(undefined8 *)puVar1);
		//   FUN_00a1b4f0(uVar4,uVar3);
		//   *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 8) = uVar4;
		//   return;
		// }
	}

	// RVA: 0xA21FCC
	public bool IsCaptureSupported() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient$$IsCaptureSupported @ 0xA21FCC
		// // public bool IsCaptureSupported() { }
		//
		// undefined8 FUN_00a21fcc(void)
		//
		// {
		//   uint uVar1;
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   undefined4 uVar5;
		//   undefined *puVar6;
		//   int iVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   int iVar10;
		//   long unaff_x19;
		//   uint unaff_w20;
		//   long unaff_x21;
		//   undefined8 uVar11;
		//   uint uVar12;
		//   undefined4 uStack0000000000000034;
		//   undefined4 uStack000000000000003c;
		//
		//   while( true ) {
		//     unaff_w20 = unaff_w20 + 1;
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(unaff_x21 + 0x18) <= (int)unaff_w20) break;
		//     lVar9 = *(long *)(unaff_x19 + 0x18);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar9 + 0x18) <= unaff_w20) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if (*(char *)(lVar9 + (int)unaff_w20 + 0x20) == '\0') break;
		//     unaff_x21 = *(long *)(unaff_x19 + 0x18);
		//   }
		//   uVar8 = FUN_00991cc0(*(undefined8 *)(unaff_x19 + 0x18),0,unaff_w20,*(undefined8 *)PTR_DAT_01439c10
		//                       );
		//   *(undefined1 *)(unaff_x19 + 0x82) = 1;
		//   uVar8 = FUN_00a224e0(uVar8,*(undefined8 *)(unaff_x19 + 0x18),*(undefined4 *)(unaff_x19 + 0x5c),2);
		//   *(int *)(unaff_x19 + 0x5c) = (int)uVar8;
		//   uVar8 = FUN_00a224e0(uVar8,*(undefined8 *)(unaff_x19 + 0x20),*(undefined4 *)(unaff_x19 + 0x60),2);
		//   iVar4 = *(int *)(unaff_x19 + 100);
		//   *(int *)(unaff_x19 + 0x60) = (int)uVar8;
		//   uVar8 = FUN_00a224e0(uVar8,*(undefined8 *)(unaff_x19 + 0x28),iVar4,0xe4);
		//   *(int *)(unaff_x19 + 100) = (int)uVar8;
		//   uVar8 = FUN_00a224e0(uVar8,*(undefined8 *)(unaff_x19 + 0x30),*(undefined4 *)(unaff_x19 + 0x68),3);
		//   *(int *)(unaff_x19 + 0x68) = (int)uVar8;
		//   uVar8 = FUN_00a224e0(uVar8,*(undefined8 *)(unaff_x19 + 0x38),*(undefined4 *)(unaff_x19 + 0x6c),
		//                        0xe4);
		//   *(int *)(unaff_x19 + 0x6c) = (int)uVar8;
		//   uVar8 = FUN_00a224e0(uVar8,*(undefined8 *)(unaff_x19 + 0x40),*(undefined4 *)(unaff_x19 + 0x70),
		//                        0xe4);
		//   *(int *)(unaff_x19 + 0x70) = (int)uVar8;
		//   iVar7 = FUN_00a224e0(uVar8,*(undefined8 *)(unaff_x19 + 0x48),*(undefined4 *)(unaff_x19 + 0x74),2);
		//   *(int *)(unaff_x19 + 0x74) = iVar7;
		//   iVar10 = *(int *)(unaff_x19 + 100) + *(int *)(unaff_x19 + 0x68) + *(int *)(unaff_x19 + 0x6c) +
		//            *(int *)(unaff_x19 + 0x70) + 4;
		//   if (iVar4 < 1) {
		//     iVar10 = 0;
		//   }
		//   lVar9 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,
		//                        iVar7 + *(int *)(unaff_x19 + 0x58) + *(int *)(unaff_x19 + 0x5c) +
		//                        *(int *)(unaff_x19 + 0x60) + iVar10 + 5);
		//   FUN_009e0ec8(*(undefined8 *)(unaff_x19 + 0x10),lVar9,*(undefined4 *)(unaff_x19 + 0x58),0);
		//   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar9 + 0x18) <= *(uint *)(unaff_x19 + 0x58)) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   *(undefined1 *)(lVar9 + (int)*(uint *)(unaff_x19 + 0x58) + 0x20) = 1;
		//   iVar7 = *(int *)(unaff_x19 + 0x5c);
		//   iVar10 = *(int *)(unaff_x19 + 0x58) + 1;
		//   if (0 < iVar7) {
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x18),0,lVar9,iVar10,iVar7,0);
		//     iVar7 = *(int *)(unaff_x19 + 0x5c);
		//   }
		//   uVar12 = iVar7 + iVar10;
		//   if (*(uint *)(lVar9 + 0x18) <= uVar12) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   *(undefined1 *)(lVar9 + (int)uVar12 + 0x20) = 1;
		//   iVar10 = *(int *)(unaff_x19 + 0x60);
		//   if (0 < iVar10) {
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x20),0,lVar9,uVar12 + 1,iVar10,0);
		//     iVar10 = *(int *)(unaff_x19 + 0x60);
		//   }
		//   uVar1 = iVar10 + uVar12 + 1;
		//   uVar12 = uVar1 + 1;
		//   if (*(uint *)(lVar9 + 0x18) <= uVar1) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   *(undefined1 *)(lVar9 + (int)uVar1 + 0x20) = 1;
		//   if (0 < iVar4) {
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x28),0,lVar9,uVar12,*(undefined4 *)(unaff_x19 + 100),0
		//                 );
		//     uVar12 = *(int *)(unaff_x19 + 100) + uVar12;
		//     if (*(uint *)(lVar9 + 0x18) <= uVar12) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     *(undefined1 *)(lVar9 + (int)uVar12 + 0x20) = 0xff;
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x30),0,lVar9,uVar12 + 1,
		//                  *(undefined4 *)(unaff_x19 + 0x68),0);
		//     uVar12 = *(int *)(unaff_x19 + 0x68) + uVar12 + 1;
		//     if (*(uint *)(lVar9 + 0x18) <= uVar12) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     *(undefined1 *)(lVar9 + (int)uVar12 + 0x20) = 2;
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x38),0,lVar9,uVar12 + 1,
		//                  *(undefined4 *)(unaff_x19 + 0x6c),0);
		//     uVar12 = *(int *)(unaff_x19 + 0x6c) + uVar12 + 1;
		//     if (*(uint *)(lVar9 + 0x18) <= uVar12) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     *(undefined1 *)(lVar9 + (int)uVar12 + 0x20) = 0xff;
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x40),0,lVar9,uVar12 + 1,
		//                  *(undefined4 *)(unaff_x19 + 0x70),0);
		//     uVar1 = *(int *)(unaff_x19 + 0x70) + uVar12 + 1;
		//     uVar12 = uVar1 + 1;
		//     if (*(uint *)(lVar9 + 0x18) <= uVar1) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     *(undefined1 *)(lVar9 + (int)uVar1 + 0x20) = 0xff;
		//   }
		//   if (*(uint *)(lVar9 + 0x18) <= uVar12) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   *(undefined1 *)(lVar9 + (int)uVar12 + 0x20) = 1;
		//   iVar10 = *(int *)(unaff_x19 + 0x74);
		//   if (0 < iVar10) {
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x48),0,lVar9,uVar12 + 1,iVar10,0);
		//     iVar10 = *(int *)(unaff_x19 + 0x74);
		//   }
		//   puVar6 = PTR_DAT_01421bc0;
		//   uVar12 = iVar10 + uVar12 + 1;
		//   if (*(uint *)(lVar9 + 0x18) <= uVar12) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   *(undefined1 *)(lVar9 + (int)uVar12 + 0x20) = 0;
		//   uStack0000000000000034 = *(undefined4 *)(unaff_x19 + 0x58);
		//   uVar11 = *(undefined8 *)(unaff_x19 + 0x50);
		//   uVar2 = *(undefined4 *)(unaff_x19 + 0x78);
		//   uVar3 = *(undefined4 *)(unaff_x19 + 0x7c);
		//   uVar5 = *(undefined4 *)(unaff_x19 + 0x5c);
		//   uStack000000000000003c = *(undefined4 *)(unaff_x19 + 0x60);
		//   uVar8 = thunk_FUN_0052cc84(*(undefined8 *)puVar6);
		//   FUN_009a1fd0(uVar8,uVar2,uVar11,lVar9,uVar3,uStack0000000000000034,uVar5,uStack000000000000003c);
		//   return uVar8;
		// }
	}

	// RVA: 0xA21FD4
	public void RegisterCaptureOverlayStateChangedListener(CaptureOverlayStateListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient$$RegisterCaptureOverlayStateChangedListener @ 0xA21FD4
		// // public void RegisterCaptureOverlayStateChangedListener(CaptureOverlayStateListener listener) { }
		//
		// void FUN_00a21fd4(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA22174
	public void UnregisterCaptureOverlayStateChangedListener() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient$$UnregisterCaptureOverlayStateChangedListener @ 0xA22174
		// // public void UnregisterCaptureOverlayStateChangedListener() { }
		//
		// undefined8 FUN_00a22174(void)
		//
		// {
		//   uint uVar1;
		//   undefined4 uVar2;
		//   undefined *puVar3;
		//   undefined8 uVar4;
		//   int iVar5;
		//   uint in_w8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   undefined8 uVar6;
		//   uint unaff_w22;
		//   uint uVar7;
		//   undefined4 uStack0000000000000034;
		//   undefined4 uStack000000000000003c;
		//
		//   if (in_w8 <= unaff_w22) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(undefined1 *)(unaff_x20 + (int)unaff_w22 + 0x20) = 1;
		//   iVar5 = *(int *)(unaff_x19 + 0x60);
		//   if (0 < iVar5) {
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x20),0);
		//     iVar5 = *(int *)(unaff_x19 + 0x60);
		//   }
		//   uVar1 = iVar5 + unaff_w22 + 1;
		//   uVar7 = uVar1 + 1;
		//   if (*(uint *)(unaff_x20 + 0x18) <= uVar1) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(undefined1 *)(unaff_x20 + (int)uVar1 + 0x20) = 1;
		//   if (0 < unaff_w21) {
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x28),0);
		//     uVar7 = *(int *)(unaff_x19 + 100) + uVar7;
		//     if (*(uint *)(unaff_x20 + 0x18) <= uVar7) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(undefined1 *)(unaff_x20 + (int)uVar7 + 0x20) = 0xff;
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x30),0);
		//     uVar7 = *(int *)(unaff_x19 + 0x68) + uVar7 + 1;
		//     if (*(uint *)(unaff_x20 + 0x18) <= uVar7) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(undefined1 *)(unaff_x20 + (int)uVar7 + 0x20) = 2;
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x38),0);
		//     uVar7 = *(int *)(unaff_x19 + 0x6c) + uVar7 + 1;
		//     if (*(uint *)(unaff_x20 + 0x18) <= uVar7) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(undefined1 *)(unaff_x20 + (int)uVar7 + 0x20) = 0xff;
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x40),0);
		//     uVar1 = *(int *)(unaff_x19 + 0x70) + uVar7 + 1;
		//     uVar7 = uVar1 + 1;
		//     if (*(uint *)(unaff_x20 + 0x18) <= uVar1) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(undefined1 *)(unaff_x20 + (int)uVar1 + 0x20) = 0xff;
		//   }
		//   if (*(uint *)(unaff_x20 + 0x18) <= uVar7) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(undefined1 *)(unaff_x20 + (int)uVar7 + 0x20) = 1;
		//   iVar5 = *(int *)(unaff_x19 + 0x74);
		//   if (0 < iVar5) {
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x48),0);
		//     iVar5 = *(int *)(unaff_x19 + 0x74);
		//   }
		//   puVar3 = PTR_DAT_01421bc0;
		//   uVar7 = iVar5 + uVar7 + 1;
		//   if (*(uint *)(unaff_x20 + 0x18) <= uVar7) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(undefined1 *)(unaff_x20 + (int)uVar7 + 0x20) = 0;
		//   uStack0000000000000034 = *(undefined4 *)(unaff_x19 + 0x58);
		//   uVar6 = *(undefined8 *)(unaff_x19 + 0x50);
		//   uVar2 = *(undefined4 *)(unaff_x19 + 0x78);
		//   uStack000000000000003c = *(undefined4 *)(unaff_x19 + 0x60);
		//   uVar4 = thunk_FUN_0052cc84(*(undefined8 *)puVar3);
		//   FUN_009a1fd0(uVar4,uVar2,uVar6);
		//   return uVar4;
		// }
	}

	// RVA: -1
	private static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: 0xA22360
	private static VideoQualityLevel FromVideoQualityLevel(int captureQualityJava) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient$$FromVideoQualityLevel @ 0xA22360
		// // private static VideoQualityLevel FromVideoQualityLevel(int captureQualityJava) { }
		//
		// void FUN_00a22360(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA2236C
	private static VideoCaptureMode FromVideoCaptureMode(int captureMode) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient$$FromVideoCaptureMode @ 0xA2236C
		// // private static VideoCaptureMode FromVideoCaptureMode(int captureMode) { }
		//
		// void thunk_FUN_0051e99c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0xA21FB8
	private static int ToVideoCaptureMode(VideoCaptureMode captureMode) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient$$ToVideoCaptureMode @ 0xA21FB8
		// // private static int ToVideoCaptureMode(VideoCaptureMode captureMode) { }
		//
		// void thunk_FUN_0051e99c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0xA22380
	private static VideoCaptureState CreateVideoCaptureState(AndroidJavaObject videoCaptureState) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient$$CreateVideoCaptureState @ 0xA22380
		// // private static VideoCaptureState CreateVideoCaptureState(AndroidJavaObject videoCaptureState) { }
		//
		// undefined8 FUN_00a22380(void)
		//
		// {
		//   uint uVar1;
		//   undefined4 uVar2;
		//   undefined *puVar3;
		//   undefined8 uVar4;
		//   int in_w4;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 uVar5;
		//   int unaff_w22;
		//   undefined4 uStack0000000000000034;
		//   undefined4 uStack000000000000003c;
		//
		//   if (0 < in_w4) {
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x48),0);
		//     in_w4 = *(int *)(unaff_x19 + 0x74);
		//   }
		//   puVar3 = PTR_DAT_01421bc0;
		//   uVar1 = in_w4 + unaff_w22 + 1;
		//   if (*(uint *)(unaff_x20 + 0x18) <= uVar1) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(undefined1 *)(unaff_x20 + (int)uVar1 + 0x20) = 0;
		//   uStack0000000000000034 = *(undefined4 *)(unaff_x19 + 0x58);
		//   uVar5 = *(undefined8 *)(unaff_x19 + 0x50);
		//   uVar2 = *(undefined4 *)(unaff_x19 + 0x78);
		//   uStack000000000000003c = *(undefined4 *)(unaff_x19 + 0x60);
		//   uVar4 = thunk_FUN_0052cc84(*(undefined8 *)puVar3);
		//   FUN_009a1fd0(uVar4,uVar2,uVar5);
		//   return uVar4;
		// }
	}

	// RVA: 0xA22564
	private static VideoCapabilities CreateVideoCapabilities(AndroidJavaObject videoCapabilities) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient$$CreateVideoCapabilities @ 0xA22564
		// // private static VideoCapabilities CreateVideoCapabilities(AndroidJavaObject videoCapabilities) { }
		//
		// void FUN_00a22564(void)
		//
		// {
		//   return;
		// }
	}
}
}
