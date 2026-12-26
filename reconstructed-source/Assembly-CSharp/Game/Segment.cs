// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3856 | Namespace: (global) | Type: Segment
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public struct Segment
{
	// Fields
	public Vector2 start; // 0x0
	public Vector2 stop; // 0x8

	// Properties
	public Vector2 center { get; }
	public Vector2 direction { get; }
	public float length { get; }

	// Methods

	// RVA: 0x4EE008
	public Vector2 get_center() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Segment$$get_center @ 0x4EE008
		// // UnityEngine_Vector2_o Segment__get_center (Segment_o __this, const MethodInfo* method);
		//
		// undefined8 FUN_004ee008(undefined8 param_1,undefined8 param_2,undefined4 *param_3)
		//
		// {
		//   bool in_ZR;
		//   bool in_CY;
		//   undefined8 uVar1;
		//   int in_w8;
		//   undefined4 in_register_00004044;
		//   undefined4 uVar2;
		//
		//   if (!in_CY || in_ZR) {
		//                     /* WARNING: Could not recover jumptable at 0x004ee020. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     uVar1 = (*(code *)(&UNK_00f10250 +
		//                       *(int *)(&UNK_00f10250 + CONCAT44(in_register_00004044,in_w8) * 4)))();
		//     return uVar1;
		//   }
		//   if (in_w8 == 0x17) {
		//     uVar2 = 8;
		//   }
		//   else if (in_w8 == 0x16) {
		//     uVar2 = 4;
		//   }
		//   else {
		//     uVar2 = 0xffffffff;
		//   }
		//   *param_3 = uVar2;
		//   return 0;
		// }
	}

	// RVA: 0x4EE010
	public Vector2 get_direction() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Segment$$get_direction @ 0x4EE010
		// // UnityEngine_Vector2_o Segment__get_direction (Segment_o __this, const MethodInfo* method);
		//
		// void FUN_004ee010(long param_1)
		//
		// {
		//   long in_x9;
		//
		//                     /* WARNING: Could not recover jumptable at 0x004ee020. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)((long)*(int *)(in_x9 + 0x250 + param_1 * 4) + in_x9 + 0x250))();
		//   return;
		// }
	}

	// RVA: 0x4EE018
	public float get_length() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Segment$$get_length @ 0x4EE018
		// // float Segment__get_length (Segment_o __this, const MethodInfo* method);
		//
		// void FUN_004ee018(void)
		//
		// {
		//   long in_x9;
		//   long in_x10;
		//
		//                     /* WARNING: Could not recover jumptable at 0x004ee020. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)(in_x10 + in_x9))();
		//   return;
		// }
	}

	// RVA: 0x4EE020
	public void .ctor(Vector2 Start, Vector2 Stop) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Segment$$.ctor @ 0x4EE020
		// // void Segment___ctor (Segment_o __this, UnityEngine_Vector2_o Start, UnityEngine_Vector2_o Stop, const MethodInfo* method);
		//
		// void FUN_004ee020(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x004ee020. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x4EE02C
	public void Move(Vector2 direction, float distance) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Segment$$Move @ 0x4EE02C
		// // void Segment__Move (Segment_o __this, UnityEngine_Vector2_o direction, float distance, const MethodInfo* method);
		//
		// undefined8 FUN_004ee02c(long param_1,int param_2,long param_3)
		//
		// {
		//   uint uVar1;
		//   bool in_ZR;
		//   int in_w8;
		//   int iVar2;
		//
		//   if (in_ZR) {
		//     *(uint *)(param_3 + 4) =
		//          (uint)(*(ushort *)(param_1 + 2) >> 8) | (*(ushort *)(param_1 + 2) & 0xff00ff) << 8;
		//     uVar1 = (*(uint *)(param_1 + 4) & 0xff00ff00) >> 8 | (*(uint *)(param_1 + 4) & 0xff00ff) << 8;
		//     *(uint *)(param_3 + 8) = uVar1 >> 0x10 | uVar1 << 0x10;
		//   }
		//   else {
		//     if (in_w8 != 1) {
		//       return 0;
		//     }
		//     if (param_2 != 0) {
		//       iVar2 = 0;
		//       do {
		//         *(undefined1 *)(param_3 + 4 + (long)iVar2) = *(undefined1 *)(param_1 + iVar2 + 2);
		//         iVar2 = iVar2 + 1;
		//       } while (param_2 != iVar2);
		//     }
		//   }
		//   return 1;
		// }
	}

	// RVA: 0x4EE034
	public void Scale(float rate) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Segment$$Scale @ 0x4EE034
		// // void Segment__Scale (Segment_o __this, float rate, const MethodInfo* method);
		//
		// undefined8 FUN_004ee034(long param_1,int param_2,long param_3)
		//
		// {
		//   bool in_ZR;
		//   int iVar1;
		//
		//   if (!in_ZR) {
		//     return 0;
		//   }
		//   if (param_2 != 0) {
		//     iVar1 = 0;
		//     do {
		//       *(undefined1 *)(param_3 + 4 + (long)iVar1) = *(undefined1 *)(param_1 + iVar1 + 2);
		//       iVar1 = iVar1 + 1;
		//     } while (param_2 != iVar1);
		//   }
		//   return 1;
		// }
	}

	// RVA: 0x4EE03C
	public void Rotate(float angle) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Segment$$Rotate @ 0x4EE03C
		// // void Segment__Rotate (Segment_o __this, float angle, const MethodInfo* method);
		//
		// undefined8 FUN_004ee03c(long param_1,int param_2,long param_3)
		//
		// {
		//   int iVar1;
		//
		//   iVar1 = 0;
		//   do {
		//     *(undefined1 *)(param_3 + 4 + (long)iVar1) = *(undefined1 *)(param_1 + iVar1 + 2);
		//     iVar1 = iVar1 + 1;
		//   } while (param_2 != iVar1);
		//   return 1;
		// }
	}
}
