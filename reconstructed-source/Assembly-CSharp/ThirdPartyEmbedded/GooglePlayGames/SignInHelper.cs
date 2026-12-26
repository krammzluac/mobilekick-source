// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4174 | Namespace: GooglePlayGames.BasicApi | Type: SignInHelper
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi
{
public class SignInHelper
{
	// Fields
	private static int True; // 0x0
	private static int False; // 0x4
	private const string PromptSignInKey = "prompt_sign_in";

	// Methods

	// RVA: 0x6DEE08
	public static SignInStatus ToSignInStatus(int code) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] SignInHelper$$ToSignInStatus @ 0x6DEE08
		// // public static SignInStatus ToSignInStatus(int code) { }
		//
		// void FUN_006dee08(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4,
		//                  long param_5)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined4 uVar5;
		//   uint uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//
		//   if ((DAT_014c8b64 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0144c168);
		//     DAT_014c8b64 = 1;
		//   }
		//   puVar2 = PTR_DAT_01447398;
		//   in_stack_00000010 = 0;
		//   in_stack_00000018 = 0;
		//   lVar3 = *(long *)PTR_DAT_01447398;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar3 = *(long *)puVar2;
		//   }
		//   in_stack_00000010 = **(undefined8 **)(lVar3 + 0xb8);
		//   in_stack_00000018 = (*(undefined8 **)(lVar3 + 0xb8))[1];
		//   uVar4 = FUN_009a9440(&stack0x00000010,0);
		//   *(undefined8 *)(param_5 + 0x18) = uVar4;
		//   in_stack_00000010 = **(undefined8 **)(*(long *)puVar2 + 0xb8);
		//   in_stack_00000018 = (*(undefined8 **)(*(long *)puVar2 + 0xb8))[1];
		//   uVar4 = FUN_009a9440(&stack0x00000010,0);
		//   *(undefined8 *)(param_5 + 0x20) = uVar4;
		//   in_stack_00000010 = **(undefined8 **)(*(long *)puVar2 + 0xb8);
		//   in_stack_00000018 = (*(undefined8 **)(*(long *)puVar2 + 0xb8))[1];
		//   uVar4 = FUN_009a9440(&stack0x00000010,0);
		//   *(undefined8 *)(param_5 + 0x28) = uVar4;
		//   in_stack_00000010 = **(undefined8 **)(*(long *)puVar2 + 0xb8);
		//   in_stack_00000018 = (*(undefined8 **)(*(long *)puVar2 + 0xb8))[1];
		//   uVar4 = FUN_009a9440(&stack0x00000010,0);
		//   *(undefined8 *)(param_5 + 0x30) = uVar4;
		//   in_stack_00000010 = **(undefined8 **)(*(long *)puVar2 + 0xb8);
		//   in_stack_00000018 = (*(undefined8 **)(*(long *)puVar2 + 0xb8))[1];
		//   uVar4 = FUN_009a9440(&stack0x00000010,0);
		//   *(undefined8 *)(param_5 + 0x38) = uVar4;
		//   *(undefined1 *)(param_5 + 0x40) = 0;
		//   *(undefined8 *)(param_5 + 0x44) = 10;
		//   *(undefined4 *)(param_5 + 0x4c) = 3;
		//   *(undefined1 *)(param_5 + 0x61) = 1;
		//   *(undefined1 *)(param_5 + 0x62) = 1;
		//   puVar2 = PTR_DAT_01438a40;
		//   lVar3 = *(long *)PTR_DAT_01438a40;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar3 = *(long *)puVar2;
		//   }
		//   iVar1 = **(int **)(lVar3 + 0xb8);
		//   **(int **)(lVar3 + 0xb8) = iVar1 + 1;
		//   *(int *)(param_5 + 0x6c) = iVar1;
		//   _in_stack_00000010 = FUN_009aa158(0);
		//   uVar4 = FUN_009a9440(&stack0x00000010,0);
		//   *(undefined8 *)(param_5 + 0x88) = uVar4;
		//   uVar4 = FUN_005331c4(*(undefined8 *)PTR_DAT_0145a260,0);
		//   *(undefined8 *)(param_5 + 0x110) = uVar4;
		//   uVar5 = FUN_00c29dd0(0);
		//   *(undefined4 *)(param_5 + 0x11c) = uVar5;
		//   *(undefined4 *)(param_5 + 0x120) = param_2;
		//   *(undefined4 *)(param_5 + 0x124) = param_3;
		//   *(undefined4 *)(param_5 + 0x128) = param_4;
		//   *(undefined1 *)(param_5 + 0x155) = 1;
		//   *(undefined2 *)(param_5 + 0x152) = 0x101;
		//   *(undefined1 *)(param_5 + 0x180) = 1;
		//   uVar5 = FUN_00c29e50(0);
		//   *(undefined4 *)(param_5 + 0x1a4) = uVar5;
		//   *(undefined4 *)(param_5 + 0x1a8) = param_2;
		//   *(undefined4 *)(param_5 + 0x1ac) = param_3;
		//   *(undefined4 *)(param_5 + 0x1b0) = param_4;
		//   uVar5 = FUN_00c29e50(0);
		//   *(undefined4 *)(param_5 + 0x1b4) = uVar5;
		//   *(undefined4 *)(param_5 + 0x1b8) = param_2;
		//   *(undefined4 *)(param_5 + 0x1bc) = param_3;
		//   *(undefined4 *)(param_5 + 0x1c0) = param_4;
		//   *(undefined8 *)(param_5 + 0x1c8) = 0;
		//   *(undefined8 *)(param_5 + 0x1d0) = 0;
		//   uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142e930);
		//   FUN_0071ae30(uVar4,0);
		//   uVar5 = DAT_00f049c8;
		//   *(undefined8 *)(param_5 + 0x1d8) = uVar4;
		//   *(undefined4 *)(param_5 + 0x1e0) = 0;
		//   *(undefined1 *)(param_5 + 0x1f0) = 1;
		//   *(undefined1 *)(param_5 + 0x202) = 1;
		//   *(undefined1 *)(param_5 + 0x203) = 1;
		//   *(undefined1 *)(param_5 + 0x204) = 1;
		//   *(undefined4 *)(param_5 + 0x208) = 0;
		//   uStack0000000000000004 = 0;
		//   uStack000000000000000c = 0;
		//   FUN_00ba323c(0,0,uVar5,uVar5);
		//   *(undefined4 *)(param_5 + 0x324) = 0;
		//   *(undefined1 *)(param_5 + 0x338) = 0;
		//   *(undefined1 *)(param_5 + 0x340) = 1;
		//   *(undefined1 *)(param_5 + 0x341) = 1;
		//   *(undefined4 *)(param_5 + 0x33c) = 0xffffffff;
		//   *(undefined4 *)(param_5 + 0x2d4) = 0;
		//   *(ulong *)(param_5 + 0x2d8) = (ulong)uStack0000000000000004;
		//   *(undefined4 *)(param_5 + 0x2e0) = uStack000000000000000c;
		//   *(undefined4 *)(param_5 + 0x344) = 4;
		//   FUN_00b9b730(param_5,0);
		//   return;
		// }
	}

	// RVA: 0x6DF0F4
	public static void SetPromptUiSignIn(bool value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] SignInHelper$$SetPromptUiSignIn @ 0x6DF0F4
		// // public static void SetPromptUiSignIn(bool value) { }
		//
		// undefined8 FUN_006df0f4(float param_1,float param_2)
		//
		// {
		//   undefined4 uVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   undefined4 *puVar4;
		//   long unaff_x19;
		//   long lVar5;
		//   long *plVar6;
		//   long *plVar7;
		//   float fVar8;
		//   float fVar9;
		//   undefined4 uVar10;
		//   float fVar11;
		//
		//   *(undefined4 *)(unaff_x19 + 0x10) = 0xffffffff;
		//   if (param_1 == param_2) {
		//     return 0;
		//   }
		//   uVar10 = *(undefined4 *)(unaff_x19 + 0x28);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_00b98dc0(uVar10,0,0);
		//   if ((uVar2 & 1) != 0) {
		//     return 0;
		//   }
		//   plVar7 = (long *)(unaff_x19 + 0x30);
		//   if (*plVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(char *)(*plVar7 + 0x38d) != '\0') {
		//     lVar5 = *plVar7;
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(char *)(lVar5 + 0x38d) != '\0') {
		//       *(undefined1 *)(lVar5 + 0x38e) = 1;
		//     }
		//     if (*plVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(char *)(*plVar7 + 0x38d) != '\0') {
		//       uVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448ee8);
		//       FUN_0074f328(uVar3,0);
		//       *(undefined8 *)(unaff_x19 + 0x18) = uVar3;
		//       *(undefined4 *)(unaff_x19 + 0x10) = 1;
		//       return 1;
		//     }
		//   }
		//   if (*plVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined1 *)(*plVar7 + 0x38d) = 1;
		//   fVar11 = *(float *)(unaff_x19 + 0x20);
		//   if (*plVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   fVar8 = *(float *)(*plVar7 + 0x388);
		//   if (fVar11 == fVar8 || fVar11 < fVar8 != (NAN(fVar11) || NAN(fVar8))) {
		//     if (*plVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(float *)(unaff_x19 + 0x20) < *(float *)(*plVar7 + 900)) {
		//       if (*plVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       puVar4 = (undefined4 *)(*plVar7 + 900);
		//       goto LAB_006df280;
		//     }
		//   }
		//   else {
		//     if (*plVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     puVar4 = (undefined4 *)(*plVar7 + 0x388);
		// LAB_006df280:
		//     *(undefined4 *)(unaff_x19 + 0x20) = *puVar4;
		//   }
		//   fVar11 = *(float *)(unaff_x19 + 0x24);
		//   if (*plVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   fVar8 = *(float *)(*plVar7 + 0x388);
		//   if (fVar11 == fVar8 || fVar11 < fVar8 != (NAN(fVar11) || NAN(fVar8))) {
		//     if (*plVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(float *)(*plVar7 + 900) <= *(float *)(unaff_x19 + 0x24)) goto LAB_006df2fc;
		//     if (*plVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     puVar4 = (undefined4 *)(*plVar7 + 900);
		//   }
		//   else {
		//     if (*plVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     puVar4 = (undefined4 *)(*plVar7 + 0x388);
		//   }
		//   *(undefined4 *)(unaff_x19 + 0x24) = *puVar4;
		// LAB_006df2fc:
		//   fVar11 = *(float *)(unaff_x19 + 0x28);
		//   if (0.0 <= fVar11) {
		//     uVar10 = *(undefined4 *)(unaff_x19 + 0x20);
		//   }
		//   else {
		//     uVar1 = *(undefined4 *)(unaff_x19 + 0x20);
		//     uVar10 = *(undefined4 *)(unaff_x19 + 0x24);
		//     *(float *)(unaff_x19 + 0x28) = -fVar11;
		//     *(undefined4 *)(unaff_x19 + 0x48) = uVar1;
		//     *(undefined4 *)(unaff_x19 + 0x20) = uVar10;
		//     *(undefined4 *)(unaff_x19 + 0x24) = uVar1;
		//   }
		//   plVar6 = (long *)*plVar7;
		//   if (plVar6 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar6 + 0x4e8))(uVar10,plVar6,*(undefined8 *)(*plVar6 + 0x4f0));
		//   fVar9 = *(float *)(unaff_x19 + 0x20);
		//   fVar11 = *(float *)(unaff_x19 + 0x24);
		//   *(undefined4 *)(unaff_x19 + 0x44) = 0;
		//   fVar8 = fVar9;
		//   if (fVar11 <= fVar9) {
		//     fVar8 = fVar11;
		//     fVar11 = fVar9;
		//   }
		//   *(float *)(unaff_x19 + 0x38) = fVar11;
		//   *(float *)(unaff_x19 + 0x3c) = fVar8;
		//   *(float *)(unaff_x19 + 0x40) = fVar11 - fVar8;
		//   lVar5 = *plVar7;
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(float *)(unaff_x19 + 0x28) <= 0.0) {
		//     *(undefined1 *)(lVar5 + 0x38d) = 0;
		//     return 0;
		//   }
		//   if (*(char *)(lVar5 + 0x38e) == '\0') {
		//     fVar11 = (*(float *)(unaff_x19 + 0x40) * *(float *)(unaff_x19 + 0x44)) /
		//              *(float *)(unaff_x19 + 0x28);
		//     *(float *)(unaff_x19 + 0x4c) = fVar11;
		//     plVar7 = (long *)*plVar7;
		//     if (*(float *)(unaff_x19 + 0x24) <= *(float *)(unaff_x19 + 0x20)) {
		//       fVar11 = *(float *)(unaff_x19 + 0x38) - fVar11;
		//     }
		//     else {
		//       fVar11 = fVar11 + *(float *)(unaff_x19 + 0x3c);
		//     }
		//     if (plVar7 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar7 + 0x4e8))(fVar11,plVar7,*(undefined8 *)(*plVar7 + 0x4f0));
		//     uVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448ee8);
		//     FUN_0074f328(uVar3,0);
		//     *(undefined8 *)(unaff_x19 + 0x18) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x10) = 2;
		//     return 1;
		//   }
		//   if (*plVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined1 *)(*plVar7 + 0x38e) = 0;
		//   if (*plVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined1 *)(*plVar7 + 0x38d) = 0;
		//   return 0;
		// }
	}

	// RVA: 0x6DF1A0
	public static bool ShouldPromptUiSignIn() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] SignInHelper$$ShouldPromptUiSignIn @ 0x6DF1A0
		// // public static bool ShouldPromptUiSignIn() { }
		//
		// void FUN_006df1a0(undefined8 param_1)
		//
		// {
		//   long unaff_x19;
		//
		//   FUN_0074f328(param_1,0);
		//   *(undefined8 *)(unaff_x19 + 0x18) = param_1;
		//   *(undefined4 *)(unaff_x19 + 0x10) = 1;
		//   return;
		// }
	}

	// RVA: 0x6DF230
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] SignInHelper$$.ctor @ 0x6DF230
		// // public void .ctor() { }
		//
		// undefined8 FUN_006df230(void)
		//
		// {
		//   undefined4 uVar1;
		//   char in_NG;
		//   bool in_ZR;
		//   char in_OV;
		//   undefined8 uVar2;
		//   undefined4 *puVar3;
		//   long unaff_x19;
		//   long *plVar4;
		//   long lVar5;
		//   long *unaff_x21;
		//   float fVar6;
		//   float fVar7;
		//   float fVar8;
		//   undefined4 uVar9;
		//
		//   if (in_ZR || in_NG != in_OV) {
		//     if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(float *)(unaff_x19 + 0x20) < *(float *)(*unaff_x21 + 900)) {
		//       if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       puVar3 = (undefined4 *)(*unaff_x21 + 900);
		//       goto LAB_006df280;
		//     }
		//   }
		//   else {
		//     if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     puVar3 = (undefined4 *)(*unaff_x21 + 0x388);
		// LAB_006df280:
		//     *(undefined4 *)(unaff_x19 + 0x20) = *puVar3;
		//   }
		//   fVar8 = *(float *)(unaff_x19 + 0x24);
		//   if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   fVar6 = *(float *)(*unaff_x21 + 0x388);
		//   if (fVar8 == fVar6 || fVar8 < fVar6 != (NAN(fVar8) || NAN(fVar6))) {
		//     if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(float *)(*unaff_x21 + 900) <= *(float *)(unaff_x19 + 0x24)) goto LAB_006df2fc;
		//     if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     puVar3 = (undefined4 *)(*unaff_x21 + 900);
		//   }
		//   else {
		//     if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     puVar3 = (undefined4 *)(*unaff_x21 + 0x388);
		//   }
		//   *(undefined4 *)(unaff_x19 + 0x24) = *puVar3;
		// LAB_006df2fc:
		//   fVar8 = *(float *)(unaff_x19 + 0x28);
		//   if (0.0 <= fVar8) {
		//     uVar9 = *(undefined4 *)(unaff_x19 + 0x20);
		//   }
		//   else {
		//     uVar1 = *(undefined4 *)(unaff_x19 + 0x20);
		//     uVar9 = *(undefined4 *)(unaff_x19 + 0x24);
		//     *(float *)(unaff_x19 + 0x28) = -fVar8;
		//     *(undefined4 *)(unaff_x19 + 0x48) = uVar1;
		//     *(undefined4 *)(unaff_x19 + 0x20) = uVar9;
		//     *(undefined4 *)(unaff_x19 + 0x24) = uVar1;
		//   }
		//   plVar4 = (long *)*unaff_x21;
		//   if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar4 + 0x4e8))(uVar9,plVar4,*(undefined8 *)(*plVar4 + 0x4f0));
		//   fVar7 = *(float *)(unaff_x19 + 0x20);
		//   fVar8 = *(float *)(unaff_x19 + 0x24);
		//   *(undefined4 *)(unaff_x19 + 0x44) = 0;
		//   fVar6 = fVar7;
		//   if (fVar8 <= fVar7) {
		//     fVar6 = fVar8;
		//     fVar8 = fVar7;
		//   }
		//   *(float *)(unaff_x19 + 0x38) = fVar8;
		//   *(float *)(unaff_x19 + 0x3c) = fVar6;
		//   *(float *)(unaff_x19 + 0x40) = fVar8 - fVar6;
		//   lVar5 = *unaff_x21;
		//   if (lVar5 != 0) {
		//     if (0.0 < *(float *)(unaff_x19 + 0x28)) {
		//       if (*(char *)(lVar5 + 0x38e) == '\0') {
		//         fVar8 = (*(float *)(unaff_x19 + 0x40) * *(float *)(unaff_x19 + 0x44)) /
		//                 *(float *)(unaff_x19 + 0x28);
		//         *(float *)(unaff_x19 + 0x4c) = fVar8;
		//         plVar4 = (long *)*unaff_x21;
		//         if (*(float *)(unaff_x19 + 0x24) <= *(float *)(unaff_x19 + 0x20)) {
		//           fVar8 = *(float *)(unaff_x19 + 0x38) - fVar8;
		//         }
		//         else {
		//           fVar8 = fVar8 + *(float *)(unaff_x19 + 0x3c);
		//         }
		//         if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         (**(code **)(*plVar4 + 0x4e8))(fVar8,plVar4,*(undefined8 *)(*plVar4 + 0x4f0));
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
		//       *(undefined1 *)(lVar5 + 0x38d) = 0;
		//     }
		//     return uVar2;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6DF238
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] SignInHelper$$.cctor @ 0x6DF238
		// // private static void .cctor() { }
		//
		// undefined8 FUN_006df238(void)
		//
		// {
		//   undefined4 uVar1;
		//   undefined8 uVar2;
		//   undefined4 *puVar3;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *plVar4;
		//   long lVar5;
		//   long *unaff_x21;
		//   float fVar6;
		//   float fVar7;
		//   float fVar8;
		//   undefined4 uVar9;
		//
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined4 *)(unaff_x19 + 0x20) = *(undefined4 *)(unaff_x20 + 0x388);
		//   fVar8 = *(float *)(unaff_x19 + 0x24);
		//   if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   fVar6 = *(float *)(*unaff_x21 + 0x388);
		//   if (fVar8 == fVar6 || fVar8 < fVar6 != (NAN(fVar8) || NAN(fVar6))) {
		//     if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(float *)(*unaff_x21 + 900) <= *(float *)(unaff_x19 + 0x24)) goto LAB_006df2fc;
		//     if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     puVar3 = (undefined4 *)(*unaff_x21 + 900);
		//   }
		//   else {
		//     if (*unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     puVar3 = (undefined4 *)(*unaff_x21 + 0x388);
		//   }
		//   *(undefined4 *)(unaff_x19 + 0x24) = *puVar3;
		// LAB_006df2fc:
		//   fVar8 = *(float *)(unaff_x19 + 0x28);
		//   if (0.0 <= fVar8) {
		//     uVar9 = *(undefined4 *)(unaff_x19 + 0x20);
		//   }
		//   else {
		//     uVar1 = *(undefined4 *)(unaff_x19 + 0x20);
		//     uVar9 = *(undefined4 *)(unaff_x19 + 0x24);
		//     *(float *)(unaff_x19 + 0x28) = -fVar8;
		//     *(undefined4 *)(unaff_x19 + 0x48) = uVar1;
		//     *(undefined4 *)(unaff_x19 + 0x20) = uVar9;
		//     *(undefined4 *)(unaff_x19 + 0x24) = uVar1;
		//   }
		//   plVar4 = (long *)*unaff_x21;
		//   if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar4 + 0x4e8))(uVar9,plVar4,*(undefined8 *)(*plVar4 + 0x4f0));
		//   fVar7 = *(float *)(unaff_x19 + 0x20);
		//   fVar8 = *(float *)(unaff_x19 + 0x24);
		//   *(undefined4 *)(unaff_x19 + 0x44) = 0;
		//   fVar6 = fVar7;
		//   if (fVar8 <= fVar7) {
		//     fVar6 = fVar8;
		//     fVar8 = fVar7;
		//   }
		//   *(float *)(unaff_x19 + 0x38) = fVar8;
		//   *(float *)(unaff_x19 + 0x3c) = fVar6;
		//   *(float *)(unaff_x19 + 0x40) = fVar8 - fVar6;
		//   lVar5 = *unaff_x21;
		//   if (lVar5 != 0) {
		//     if (0.0 < *(float *)(unaff_x19 + 0x28)) {
		//       if (*(char *)(lVar5 + 0x38e) == '\0') {
		//         fVar8 = (*(float *)(unaff_x19 + 0x40) * *(float *)(unaff_x19 + 0x44)) /
		//                 *(float *)(unaff_x19 + 0x28);
		//         *(float *)(unaff_x19 + 0x4c) = fVar8;
		//         plVar4 = (long *)*unaff_x21;
		//         if (*(float *)(unaff_x19 + 0x24) <= *(float *)(unaff_x19 + 0x20)) {
		//           fVar8 = *(float *)(unaff_x19 + 0x38) - fVar8;
		//         }
		//         else {
		//           fVar8 = fVar8 + *(float *)(unaff_x19 + 0x3c);
		//         }
		//         if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         (**(code **)(*plVar4 + 0x4e8))(fVar8,plVar4,*(undefined8 *)(*plVar4 + 0x4f0));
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
		//       *(undefined1 *)(lVar5 + 0x38d) = 0;
		//     }
		//     return uVar2;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}
}
}
