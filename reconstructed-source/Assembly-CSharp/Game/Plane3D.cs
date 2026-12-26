// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3859 | Namespace: (global) | Type: Plane3D
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public struct Plane3D
{
	// Fields
	public Vector3 direction; // 0x0
	public Vector3 position; // 0xC
	public Plane plane; // 0x18

	// Methods

	// RVA: 0x4EDF80
	public void .ctor(Vector3 dir, Vector3 pos) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Plane3D$$.ctor @ 0x4EDF80
		// // void Plane3D___ctor (Plane3D_o __this, UnityEngine_Vector3_o dir, UnityEngine_Vector3_o pos, const MethodInfo* method);
		//
		// undefined8 FUN_004edf80(long param_1,undefined8 param_2)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   undefined4 in_stack_00000008;
		//
		//   memset(&stack0x0000000c,0,0x102);
		//   in_stack_00000008 = 0x102;
		//   iVar1 = getsockname(*(undefined4 *)(param_1 + 4),&stack0x0000000c,&stack0x00000008);
		//   if (iVar1 == -1) {
		//     FUN_004edab0(param_1);
		//   }
		//   else {
		//     uVar2 = FUN_004ee000(&stack0x0000000c,in_stack_00000008,param_2);
		//     if ((uVar2 & 1) != 0) {
		//       return 0;
		//     }
		//     *(undefined4 *)(param_1 + 0x14) = 0x273f;
		//   }
		//   return 0xfffffffd;
		// }
	}
}
