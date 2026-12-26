// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4192 | Namespace: GooglePlayGames.BasicApi.Nearby | Type: ConnectionRequest
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Nearby
{
public struct ConnectionRequest
{
	// Fields
	private readonly EndpointDetails mRemoteEndpoint; // 0x0
	private readonly byte[] mPayload; // 0x18

	// Properties
	public EndpointDetails RemoteEndpoint { get; }
	public byte[] Payload { get; }

	// Methods

	// RVA: 0x4EE3E4
	public void .ctor(string remoteEndpointId, string remoteEndpointName, string serviceId, byte[] payload) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionRequest$$.ctor @ 0x4EE3E4
		// // public void .ctor(string remoteEndpointId, string remoteEndpointName, string serviceId, byte[] payload) { }
		//
		// undefined4 FUN_004ee3e4(undefined4 param_1)
		//
		// {
		//   undefined4 in_w8;
		//   undefined4 *unaff_x19;
		//
		//   *unaff_x19 = param_1;
		//   return in_w8;
		// }
	}

	// RVA: 0x4EE3EC
	public EndpointDetails get_RemoteEndpoint() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionRequest$$get_RemoteEndpoint @ 0x4EE3EC
		// // public EndpointDetails get_RemoteEndpoint() { }
		//
		// undefined8 FUN_004ee3ec(void)
		//
		// {
		//   undefined4 *puVar1;
		//
		//   puVar1 = (undefined4 *)__errno();
		//   *puVar1 = 4;
		//   FUN_004edab0();
		//   return 0xfffffffd;
		// }
	}

	// RVA: 0x4EE400
	public byte[] get_Payload() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ConnectionRequest$$get_Payload @ 0x4EE400
		// // public byte[] get_Payload() { }
		//
		// undefined8 FUN_004ee400(void)
		//
		// {
		//   return 0xfffffffd;
		// }
	}
}
}
