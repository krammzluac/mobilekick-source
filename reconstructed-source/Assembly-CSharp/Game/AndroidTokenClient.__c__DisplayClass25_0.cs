// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4100 | Namespace: (global) | Type: AndroidTokenClient.<>c__DisplayClass25_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTokenClient.<>c__DisplayClass25_0
{
	// Fields
	public Action<SignInStatus> callback; // 0x10
	public AndroidTokenClient <>4__this; // 0x18
	public string[] scopes; // 0x20

	// Methods

	// RVA: 0xA15948
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient.<>c__DisplayClass25_0$$.ctor @ 0xA15948
		// // public void .ctor() { }
		//
		// void FUN_00a15948(void)
		//
		// {
		//   undefined8 *puVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   int *piVar4;
		//   long *unaff_x22;
		//
		//   if (unaff_x22 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = *unaff_x22;
		//   if ((ulong)*(ushort *)(lVar2 + 0x11e) != 0) {
		//     uVar3 = 0;
		//     piVar4 = (int *)(*(long *)(lVar2 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar4 + -2) == *(long *)PTR_DAT_01448d18) {
		//         puVar1 = (undefined8 *)(lVar2 + (ulong)(*piVar4 + 3) * 0x10 + 0x128);
		//         goto LAB_00a159b4;
		//       }
		//       uVar3 = uVar3 + 1;
		//       piVar4 = piVar4 + 4;
		//     } while (uVar3 < *(ushort *)(lVar2 + 0x11e));
		//   }
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_00a159b4:
		//                     /* WARNING: Could not recover jumptable at 0x00a159d8. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}

	// RVA: 0xA1731C
	internal void <RequestPermissions>b__0(AndroidJavaObject accountWithNewScopes) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient.<>c__DisplayClass25_0$$<RequestPermissions>b__0 @ 0xA1731C
		// // internal void <RequestPermissions>b__0(AndroidJavaObject accountWithNewScopes) { }
		//
		// void FUN_00a1731c(undefined8 param_1,undefined8 param_2,undefined4 param_3,undefined1 param_4,
		//                  undefined8 param_5,undefined8 param_6)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uStack0000000000000040;
		//   undefined8 uStack0000000000000048;
		//   undefined1 uStack0000000000000058;
		//   undefined4 uStack000000000000005c;
		//
		//   uStack0000000000000040 = param_6;
		//   uStack0000000000000048 = param_5;
		//   uStack0000000000000058 = param_4;
		//   uStack000000000000005c = param_3;
		//   if ((DAT_014f0f50 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142af68);
		//     DAT_014f0f50 = 1;
		//   }
		//   FUN_0052c85c(*(undefined8 *)PTR_DAT_01447398,param_2);
		//   FUN_0052c85c(*(undefined8 *)PTR_DAT_01457af8,&stack0x0000005c);
		//   FUN_0052c85c(*(undefined8 *)PTR_DAT_01421778,&stack0x00000058);
		//   puVar1 = PTR_DAT_0145da50;
		//   FUN_0052c85c(*(undefined8 *)PTR_DAT_0145da50,&stack0x00000048);
		//   FUN_0052c85c(*(undefined8 *)puVar1,&stack0x00000040);
		//   FUN_00540b54(param_1);
		//   return;
		// }
	}

	// RVA: 0xA17510
	internal void <RequestPermissions>b__1(AndroidJavaObject e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient.<>c__DisplayClass25_0$$<RequestPermissions>b__1 @ 0xA17510
		// // internal void <RequestPermissions>b__1(AndroidJavaObject e) { }
		//
		// undefined4 FUN_00a17510(undefined8 param_1)
		//
		// {
		//   undefined4 uVar1;
		//   code *pcVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   undefined8 uStack0000000000000000;
		//   undefined4 uStack0000000000000028;
		//   undefined1 uStack000000000000002c;
		//
		//   uStack0000000000000028 = 0;
		//   uStack000000000000002c = 0;
		//   uStack0000000000000000 = param_1;
		//   pcVar2 = (code *)FUN_00525598();
		//   *(code **)(unaff_x19 + 0xf58) = pcVar2;
		//   if (pcVar2 != (code *)0x0) {
		//     uVar1 = (*pcVar2)();
		//     FUN_005562dc();
		//     return uVar1;
		//   }
		//   uVar3 = FUN_0051fe1c("Unable to find method for p/invoke: \'GetCurrentProcessId\'");
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar3,0,0);
		// }
	}
}
