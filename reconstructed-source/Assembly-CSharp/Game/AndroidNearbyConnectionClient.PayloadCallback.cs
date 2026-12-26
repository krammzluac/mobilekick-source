// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4043 | Namespace: (global) | Type: AndroidNearbyConnectionClient.PayloadCallback
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

private class AndroidNearbyConnectionClient.PayloadCallback : AndroidJavaProxy
{
	// Fields
	private IMessageListener mListener; // 0x20

	// Methods

	// RVA: 0x756384
	public void .ctor(IMessageListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient.PayloadCallback$$.ctor @ 0x756384
		// // public void .ctor(IMessageListener listener) { }
		//
		// uint FUN_00756384(void)
		//
		// {
		//   uint uVar1;
		//   bool in_CY;
		//   undefined8 uVar2;
		//   uint unaff_w19;
		//   uint unaff_w20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long lVar3;
		//   long lVar4;
		//
		//   if (in_CY) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   uVar1 = unaff_w19 >> 0x10 & 0xff;
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar3 + 0x18) <= uVar1) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar4 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar4 + 0x18) <= unaff_w19 >> 0x18) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   return unaff_w20 & 0xff | (uint)*(byte *)(unaff_x22 + unaff_x23 + 0x20) << 8 |
		//          (uint)*(byte *)(lVar3 + (ulong)uVar1 + 0x20) << 0x10 |
		//          (uint)*(byte *)(lVar4 + (ulong)(unaff_w19 >> 0x18) + 0x20) << 0x18;
		// }
	}

	// RVA: 0x7590F0
	public void onPayloadReceived(string endpointId, AndroidJavaObject payload) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient.PayloadCallback$$onPayloadReceived @ 0x7590F0
		// // public void onPayloadReceived(string endpointId, AndroidJavaObject payload) { }
		//
		// void FUN_007590f0(undefined8 param_1)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0,0);
		// }
	}
}
