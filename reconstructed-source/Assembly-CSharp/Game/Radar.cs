// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3858 | Namespace: (global) | Type: Radar
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public struct Radar
{
	// Fields
	public float eyeWidth; // 0x0
	public float targetWidth; // 0x4
	public Vector2 eyePoint; // 0x8
	public Vector2 targetPoint; // 0x10

	// Properties
	public Vector2 center { get; }
	public Vector2 direction { get; }
	public float length { get; set; }
	public Vector2[] corners { get; }

	// Methods

	// RVA: 0x4EDF88
	public Vector2 get_center() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Radar$$get_center @ 0x4EDF88
		// // UnityEngine_Vector2_o Radar__get_center (Radar_o __this, const MethodInfo* method);
		//
		// undefined8 FUN_004edf88(void)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   long unaff_x19;
		//   undefined4 in_stack_00000008;
		//
		//   memset(&stack0x0000000c,0,0x102);
		//   in_stack_00000008 = 0x102;
		//   iVar1 = getsockname(*(undefined4 *)(unaff_x19 + 4),&stack0x0000000c,&stack0x00000008);
		//   if (iVar1 == -1) {
		//     FUN_004edab0();
		//   }
		//   else {
		//     uVar2 = FUN_004ee000(&stack0x0000000c,in_stack_00000008);
		//     if ((uVar2 & 1) != 0) {
		//       return 0;
		//     }
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0x273f;
		//   }
		//   return 0xfffffffd;
		// }
	}

	// RVA: 0x4EDF90
	public Vector2 get_direction() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Radar$$get_direction @ 0x4EDF90
		// // UnityEngine_Vector2_o Radar__get_direction (Radar_o __this, const MethodInfo* method);
		//
		// undefined8 FUN_004edf90(undefined8 param_1)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   long unaff_x19;
		//   undefined4 in_stack_00000008;
		//
		//   memset(param_1,0);
		//   in_stack_00000008 = 0x102;
		//   iVar1 = getsockname(*(undefined4 *)(unaff_x19 + 4),&stack0x0000000c,&stack0x00000008);
		//   if (iVar1 == -1) {
		//     FUN_004edab0();
		//   }
		//   else {
		//     uVar2 = FUN_004ee000(&stack0x0000000c,in_stack_00000008);
		//     if ((uVar2 & 1) != 0) {
		//       return 0;
		//     }
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0x273f;
		//   }
		//   return 0xfffffffd;
		// }
	}

	// RVA: 0x4EDF98
	public float get_length() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Radar$$get_length @ 0x4EDF98
		// // float Radar__get_length (Radar_o __this, const MethodInfo* method);
		//
		// undefined8 FUN_004edf98(void)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   long unaff_x19;
		//   undefined4 unaff_w21;
		//   undefined4 in_stack_00000008;
		//
		//   memset();
		//   in_stack_00000008 = unaff_w21;
		//   iVar1 = getsockname(*(undefined4 *)(unaff_x19 + 4),&stack0x0000000c,&stack0x00000008);
		//   if (iVar1 == -1) {
		//     FUN_004edab0();
		//   }
		//   else {
		//     uVar2 = FUN_004ee000(&stack0x0000000c,in_stack_00000008);
		//     if ((uVar2 & 1) != 0) {
		//       return 0;
		//     }
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0x273f;
		//   }
		//   return 0xfffffffd;
		// }
	}

	// RVA: 0x4EDFA0
	public void set_length(float value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Radar$$set_length @ 0x4EDFA0
		// // void Radar__set_length (Radar_o __this, float value, const MethodInfo* method);
		//
		// undefined8 FUN_004edfa0(void)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   long unaff_x19;
		//   undefined4 in_stack_00000008;
		//
		//   iVar1 = getsockname(*(undefined4 *)(unaff_x19 + 4),&stack0x0000000c,&stack0x00000008);
		//   if (iVar1 == -1) {
		//     FUN_004edab0();
		//   }
		//   else {
		//     uVar2 = FUN_004ee000(&stack0x0000000c,in_stack_00000008);
		//     if ((uVar2 & 1) != 0) {
		//       return 0;
		//     }
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0x273f;
		//   }
		//   return 0xfffffffd;
		// }
	}

	// RVA: 0x4EDFA8
	public void .ctor(Vector2 EyePoint, Vector2 TargetPoint, float EyeWidth, float TargetWidth) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Radar$$.ctor @ 0x4EDFA8
		// // void Radar___ctor (Radar_o __this, UnityEngine_Vector2_o EyePoint, UnityEngine_Vector2_o TargetPoint, float EyeWidth, float TargetWidth, const MethodInfo* method);
		//
		// undefined8 FUN_004edfa8(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   long unaff_x19;
		//   undefined4 in_stack_00000008;
		//
		//   iVar1 = getsockname(param_1,param_2,&stack0x00000008);
		//   if (iVar1 == -1) {
		//     FUN_004edab0();
		//   }
		//   else {
		//     uVar2 = FUN_004ee000(&stack0x0000000c,in_stack_00000008);
		//     if ((uVar2 & 1) != 0) {
		//       return 0;
		//     }
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0x273f;
		//   }
		//   return 0xfffffffd;
		// }
	}

	// RVA: 0x4EDFB8
	public Vector2[] get_corners() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Radar$$get_corners @ 0x4EDFB8
		// // UnityEngine_Vector2_array* Radar__get_corners (Radar_o __this, const MethodInfo* method);
		//
		// undefined8 FUN_004edfb8(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   undefined4 in_stack_00000008;
		//
		//   uVar1 = FUN_004ee000(&stack0x0000000c,in_stack_00000008);
		//   if ((uVar1 & 1) == 0) {
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0x273f;
		//     uVar2 = 0xfffffffd;
		//   }
		//   else {
		//     uVar2 = 0;
		//   }
		//   return uVar2;
		// }
	}

	// RVA: 0x4EDFC0
	public bool InArea(Vector2 point) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Radar$$InArea @ 0x4EDFC0
		// // bool Radar__InArea (Radar_o __this, UnityEngine_Vector2_o point, const MethodInfo* method);
		//
		// undefined8 FUN_004edfc0(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//
		//   uVar1 = FUN_004ee000();
		//   if ((uVar1 & 1) == 0) {
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0x273f;
		//     uVar2 = 0xfffffffd;
		//   }
		//   else {
		//     uVar2 = 0;
		//   }
		//   return uVar2;
		// }
	}
}
