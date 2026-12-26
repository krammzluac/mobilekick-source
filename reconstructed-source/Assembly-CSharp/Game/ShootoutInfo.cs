// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3845 | Namespace: (global) | Type: ShootoutInfo
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public struct ShootoutInfo
{
	// Fields
	public float speed; // 0x0
	public List<Vector3> points; // 0x8
	public bool yDirectionEnabled; // 0x10

	// Properties
	public Vector3 startPoint { get; }
	public Vector3 endPoint { get; }

	// Methods

	// RVA: 0x4EE090
	public Vector3 get_startPoint() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] ShootoutInfo$$get_startPoint @ 0x4EE090
		// // UnityEngine_Vector3_o ShootoutInfo__get_startPoint (ShootoutInfo_o __this, const MethodInfo* method);
		//
		// undefined8 FUN_004ee090(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined2 uVar1;
		//   long lVar2;
		//
		//   uVar1 = *(undefined2 *)(param_1 + 2);
		//   lVar2 = 0;
		//   *(char *)(param_3 + 6) = (char)uVar1;
		//   *(char *)(param_3 + 7) = (char)((ushort)uVar1 >> 8);
		//   do {
		//     *(undefined1 *)(param_3 + 0xc + lVar2) = *(undefined1 *)(param_1 + 8 + lVar2);
		//     lVar2 = lVar2 + 1;
		//   } while (lVar2 != 0x10);
		//   *(char *)(param_3 + 0x1c) = (char)*(undefined4 *)(param_1 + 0x18);
		//   *(char *)(param_3 + 0x1d) = (char)((uint)*(undefined4 *)(param_1 + 0x18) >> 8);
		//   *(char *)(param_3 + 0x1e) = (char)*(undefined2 *)(param_1 + 0x1a);
		//   *(undefined1 *)(param_3 + 0x1f) = *(undefined1 *)(param_1 + 0x1b);
		//   return 1;
		// }
	}

	// RVA: 0x4EE098
	public Vector3 get_endPoint() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] ShootoutInfo$$get_endPoint @ 0x4EE098
		// // UnityEngine_Vector3_o ShootoutInfo__get_endPoint (ShootoutInfo_o __this, const MethodInfo* method);
		//
		// undefined8 FUN_004ee098(long param_1,long param_2,undefined8 param_3,long param_4)
		//
		// {
		//   undefined4 in_w10;
		//
		//   *(char *)(param_4 + 6) = (char)in_w10;
		//   *(char *)(param_4 + 7) = (char)((uint)in_w10 >> 8);
		//   do {
		//     *(undefined1 *)(param_4 + 0xc + param_1) = *(undefined1 *)(param_2 + 8 + param_1);
		//     param_1 = param_1 + 1;
		//   } while (param_1 != 0x10);
		//   *(char *)(param_4 + 0x1c) = (char)*(undefined4 *)(param_2 + 0x18);
		//   *(char *)(param_4 + 0x1d) = (char)((uint)*(undefined4 *)(param_2 + 0x18) >> 8);
		//   *(char *)(param_4 + 0x1e) = (char)*(undefined2 *)(param_2 + 0x1a);
		//   *(undefined1 *)(param_4 + 0x1f) = *(undefined1 *)(param_2 + 0x1b);
		//   return 1;
		// }
	}
}
