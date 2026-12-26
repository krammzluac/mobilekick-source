// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4000 | Namespace: (global) | Type: AndroidClient.InvitationCallbackProxy
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

private class AndroidClient.InvitationCallbackProxy : AndroidJavaProxy
{
	// Fields
	private Action<Invitation, bool> mInvitationDelegate; // 0x20

	// Methods

	// RVA: 0x74BEA8
	public void .ctor(Action<Invitation, bool> invitationDelegate) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.InvitationCallbackProxy$$.ctor @ 0x74BEA8
		// // public void .ctor(Action<Invitation, bool> invitationDelegate) { }
		//
		// void FUN_0074bea8(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   if ((DAT_014c911c & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014238b0);
		//     DAT_014c911c = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_014255d8 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_014255d8 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_007c13bc(param_1,param_2,0);
		//   FUN_007d5664(param_1,0x80004003,0);
		//   return;
		// }
	}

	// RVA: 0x74FFCC
	public void onInvitationReceived(AndroidJavaObject invitation) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.InvitationCallbackProxy$$onInvitationReceived @ 0x74FFCC
		// // public void onInvitationReceived(AndroidJavaObject invitation) { }
		//
		// void FUN_0074ffcc(void)
		//
		// {
		//   undefined8 *puVar1;
		//   long unaff_x20;
		//   long unaff_x27;
		//
		//   puVar1 = (undefined8 *)FUN_004e1608();
		//   *(undefined8 *)(unaff_x20 + unaff_x27 * 8 + 0x20) = *puVar1;
		//   FUN_00750054();
		//   return;
		// }
	}

	// RVA: 0x75004C
	public void onInvitationRemoved(string invitationId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.InvitationCallbackProxy$$onInvitationRemoved @ 0x75004C
		// // public void onInvitationRemoved(string invitationId) { }
		//
		// void FUN_0075004c(undefined8 param_1)
		//
		// {
		//   long in_x9;
		//
		//   *(undefined8 *)(in_x9 + 0x20) = param_1;
		//   FUN_00750054();
		//   return;
		// }
	}
}
