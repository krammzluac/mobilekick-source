// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3893 | Namespace: (global) | Type: Dialog
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Dialog : BaseGUIMenu
{
	// Fields
	private static Dialog _current; // 0x0
	private BitControl _panel; // 0x50
	private NotifyEvent _callBack; // 0x58

	// Methods

	// RVA: 0x728B40
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Dialog$$OnAwake @ 0x728B40
		// // void Dialog__OnAwake (Dialog_o* __this, const MethodInfo* method);
		//
		// void FUN_00728b40(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long unaff_x19;
		//   long lVar3;
		//   float *pfVar4;
		//   float fVar5;
		//   float fVar6;
		//   float fVar7;
		//   float fVar8;
		//   undefined8 in_stack_00000030;
		//
		//   fVar5 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//   if (in_stack_00000030._4_4_ < fVar5) {
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//     fVar5 = 0.0;
		//     goto code_r0x00728e34;
		//   }
		//   if (*(char *)(unaff_x19 + 0x58) == '\0') {
		// code_r0x00728cfc:
		//     fVar5 = *(float *)(unaff_x19 + 0x30);
		//   }
		//   else {
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar5 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar6 = (float)FUN_00724e5c(lVar3);
		//     pfVar4 = (float *)(unaff_x19 + 0x30);
		//     fVar8 = *pfVar4;
		//     fVar7 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     fVar5 = fVar5 + fVar6;
		//     fVar6 = fVar8 + fVar7 + (float)iVar1;
		//     if (fVar5 == fVar6 || fVar5 < fVar6 != (NAN(fVar5) || NAN(fVar6))) {
		//       fVar5 = *pfVar4;
		//     }
		//     else {
		//       fVar7 = *(float *)(unaff_x19 + 0x60);
		//       fVar6 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3c54(lVar3,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       fVar5 = (float)FUN_00724e5c(lVar3);
		//       fVar5 = ((fVar7 - fVar6) - (float)iVar1) + fVar5;
		//       *pfVar4 = fVar5;
		//     }
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar6 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     if (fVar5 + (float)iVar1 <= fVar6) goto code_r0x00728cfc;
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar5 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     fVar5 = fVar5 - (float)iVar1;
		//     *pfVar4 = fVar5;
		//   }
		//   if (fVar5 != 0.0 && fVar5 < 0.0 == NAN(fVar5)) {
		//     fVar6 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar2 = func_0x00ba3cc0(lVar3,0);
		//     if (fVar6 + (float)iVar1 + (float)iVar2 <= in_stack_00000030._4_4_ - fVar5) {
		//       fVar5 = *(float *)(unaff_x19 + 0x30);
		//     }
		//     else {
		//       fVar5 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3c54(lVar3,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar2 = func_0x00ba3cc0(lVar3,0);
		//       fVar5 = ((in_stack_00000030._4_4_ - fVar5) - (float)iVar1) - (float)iVar2;
		//       *(float *)(unaff_x19 + 0x30) = fVar5;
		//     }
		//   }
		// code_r0x00728e34:
		//   *(float *)(unaff_x19 + 0x30) = fVar5;
		//   *(undefined1 *)(unaff_x19 + 0x58) = 0;
		//   return;
		// }
	}

	// RVA: 0x728B98
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Dialog$$OnStart @ 0x728B98
		// // void Dialog__OnStart (Dialog_o* __this, const MethodInfo* method);
		//
		// void FUN_00728b98(float param_1,undefined8 param_2)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long unaff_x19;
		//   long lVar3;
		//   float *unaff_x22;
		//   float fVar4;
		//   float fVar5;
		//   float fVar6;
		//   float unaff_s10;
		//   float unaff_s11;
		//   undefined8 in_stack_00000030;
		//
		//   fVar4 = (float)func_0x00ba33cc(param_2,0);
		//   lVar3 = *(long *)(unaff_x22 + -4);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = FUN_0071e644(lVar3);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar1 = func_0x00ba3c54(lVar3,0);
		//   param_1 = unaff_s10 + param_1;
		//   fVar4 = unaff_s11 + fVar4 + (float)iVar1;
		//   if (param_1 == fVar4 || param_1 < fVar4 != (NAN(param_1) || NAN(fVar4))) {
		//     fVar4 = *unaff_x22;
		//   }
		//   else {
		//     fVar6 = *(float *)(unaff_x19 + 0x60);
		//     fVar5 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar4 = (float)FUN_00724e5c(lVar3);
		//     fVar4 = ((fVar6 - fVar5) - (float)iVar1) + fVar4;
		//     *unaff_x22 = fVar4;
		//   }
		//   lVar3 = *(long *)(unaff_x19 + 0x20);
		//   fVar5 = *(float *)(unaff_x19 + 0x60);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = FUN_0071e644(lVar3);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar1 = func_0x00ba3c54(lVar3,0);
		//   if (fVar4 + (float)iVar1 <= fVar5) {
		//     fVar4 = *unaff_x22;
		//   }
		//   else {
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar4 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     fVar4 = fVar4 - (float)iVar1;
		//     *unaff_x22 = fVar4;
		//   }
		//   if (fVar4 != 0.0 && fVar4 < 0.0 == NAN(fVar4)) {
		//     fVar5 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar2 = func_0x00ba3cc0(lVar3,0);
		//     if (fVar5 + (float)iVar1 + (float)iVar2 <= in_stack_00000030._4_4_ - fVar4) {
		//       fVar4 = *unaff_x22;
		//     }
		//     else {
		//       fVar4 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3c54(lVar3,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar2 = func_0x00ba3cc0(lVar3,0);
		//       fVar4 = ((in_stack_00000030._4_4_ - fVar4) - (float)iVar1) - (float)iVar2;
		//       *unaff_x22 = fVar4;
		//     }
		//   }
		//   *unaff_x22 = fVar4;
		//   *(undefined1 *)(unaff_x19 + 0x58) = 0;
		//   return;
		// }
	}

	// RVA: 0x728D5C
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Dialog$$OnShow @ 0x728D5C
		// // void Dialog__OnShow (Dialog_o* __this, const MethodInfo* method);
		//
		// void FUN_00728d5c(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   int unaff_w20;
		//   float *unaff_x22;
		//   float fVar4;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   undefined8 in_stack_00000030;
		//
		//   FUN_0051ea2c();
		//   lVar3 = FUN_0071e644();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar1 = func_0x00ba3cc0(lVar3,0);
		//   if (unaff_s8 + (float)unaff_w20 + (float)iVar1 <= unaff_s10 - unaff_s9) {
		//     fVar4 = *unaff_x22;
		//   }
		//   else {
		//     fVar4 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar2 = func_0x00ba3cc0(lVar3,0);
		//     fVar4 = ((in_stack_00000030._4_4_ - fVar4) - (float)iVar1) - (float)iVar2;
		//     *unaff_x22 = fVar4;
		//   }
		//   *unaff_x22 = fVar4;
		//   *(undefined1 *)(unaff_x19 + 0x58) = 0;
		//   return;
		// }
	}

	// RVA: 0x728DB4
	protected override void OnClose() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Dialog$$OnClose @ 0x728DB4
		// // void Dialog__OnClose (Dialog_o* __this, const MethodInfo* method);
		//
		// void FUN_00728db4(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   long unaff_x20;
		//   float *unaff_x22;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float fVar4;
		//
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = FUN_0071e644();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar1 = func_0x00ba3c54(lVar3,0);
		//   lVar3 = *(long *)(unaff_x19 + 0x20);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = FUN_0071e644(lVar3);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar2 = func_0x00ba3cc0(lVar3,0);
		//   fVar4 = ((unaff_s9 - unaff_s8) - (float)iVar1) - (float)iVar2;
		//   *unaff_x22 = fVar4;
		//   *unaff_x22 = fVar4;
		//   *(undefined1 *)(unaff_x19 + 0x58) = 0;
		//   return;
		// }
	}

	// RVA: 0x72067C
	public static void Show(string text, NotifyEvent callback) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Dialog$$Show @ 0x72067C
		// // void Dialog__Show (System_String_o* text, NotifyEvent_o* callback, const MethodInfo* method);
		//
		// undefined8 FUN_0072067c(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long unaff_x21;
		//   long *unaff_x23;
		//
		//   func_0x00d03ef8(&stack0x00000008,**(undefined8 **)(param_1 + 0x1e8));
		//   if (unaff_x21 != 0) {
		//     FUN_0051e99c();
		//   }
		//   uVar1 = func_0x00bd1804();
		//   lVar2 = *unaff_x23;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar2);
		//     lVar2 = *unaff_x23;
		//   }
		//   *(int *)(*(long *)(lVar2 + 0xb8) + 0x10) = *(int *)(*(long *)(lVar2 + 0xb8) + 0x10) + -4;
		//   return uVar1;
		// }
	}

	// RVA: 0x728DF8
	private static void DoClose() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Dialog$$DoClose @ 0x728DF8
		// // void Dialog__DoClose (const MethodInfo* method);
		//
		// void FUN_00728df8(void)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   long unaff_x19;
		//   int unaff_w20;
		//   float *unaff_x22;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float fVar3;
		//
		//   lVar2 = FUN_0071e644();
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar1 = func_0x00ba3cc0(lVar2,0);
		//   fVar3 = ((unaff_s9 - unaff_s8) - (float)unaff_w20) - (float)iVar1;
		//   *unaff_x22 = fVar3;
		//   *unaff_x22 = fVar3;
		//   *(undefined1 *)(unaff_x19 + 0x58) = 0;
		//   return;
		// }
	}

	// RVA: 0x728EC8
	public static void Hide() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Dialog$$Hide @ 0x728EC8
		// // void Dialog__Hide (const MethodInfo* method);
		//
		// void FUN_00728ec8(long param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x00728ed8. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(param_1 + 0x188))(param_2,*(undefined8 *)(param_1 + 400));
		//   return;
		// }
	}

	// RVA: 0x728F28
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Dialog$$.ctor @ 0x728F28
		// // void Dialog___ctor (Dialog_o* __this, const MethodInfo* method);
		//
		// void FUN_00728f28(void)
		//
		// {
		//   long *unaff_x19;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00728f40. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*unaff_x19 + 0x198))();
		//   return;
		// }
	}
}
