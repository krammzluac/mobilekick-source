// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3857 | Namespace: (global) | Type: Region
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public struct Region
{
	// Fields
	public float width; // 0x0
	public Vector2 start; // 0x4
	public Vector2 stop; // 0xC

	// Properties
	public Vector2 direction { get; }
	public float length { get; }
	public Vector2 center { get; }
	public Vector2[] corners { get; }

	// Methods

	// RVA: 0x4EDFC8
	public Vector2 get_direction() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Region$$get_direction @ 0x4EDFC8
		// // UnityEngine_Vector2_o Region__get_direction (Region_o __this, const MethodInfo* method);
		//
		// undefined8 FUN_004edfc8(ulong param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//
		//   if ((param_1 & 1) == 0) {
		//     *(undefined4 *)(unaff_x19 + 0x14) = 0x273f;
		//     uVar1 = 0xfffffffd;
		//   }
		//   else {
		//     uVar1 = 0;
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0x4EDFD0
	public float get_length() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Region$$get_length @ 0x4EDFD0
		// // float Region__get_length (Region_o __this, const MethodInfo* method);
		//
		// void FUN_004edfd0(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x4EDFD8
	public Vector2 get_center() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Region$$get_center @ 0x4EDFD8
		// // UnityEngine_Vector2_o Region__get_center (Region_o __this, const MethodInfo* method);
		//
		// undefined8 FUN_004edfd8(void)
		//
		// {
		//   FUN_004edab0();
		//   return 0xfffffffd;
		// }
	}

	// RVA: 0x4EDFE0
	public void .ctor(Vector2 Start, Vector2 Stop, float Width) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Region$$.ctor @ 0x4EDFE0
		// // void Region___ctor (Region_o __this, UnityEngine_Vector2_o Start, UnityEngine_Vector2_o Stop, float Width, const MethodInfo* method);
		//
		// undefined8 FUN_004edfe0(void)
		//
		// {
		//   long unaff_x19;
		//
		//   *(undefined4 *)(unaff_x19 + 0x14) = 0x273f;
		//   return 0xfffffffd;
		// }
	}

	// RVA: 0x4EDFF0
	public Vector2[] get_corners() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Region$$get_corners @ 0x4EDFF0
		// // UnityEngine_Vector2_array* Region__get_corners (Region_o __this, const MethodInfo* method);
		//
		// void FUN_004edff0(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x4EDFF8
	public bool Contains(Vector2 point) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Region$$Contains @ 0x4EDFF8
		// // bool Region__Contains (Region_o __this, UnityEngine_Vector2_o point, const MethodInfo* method);
		//
		// void FUN_004edff8(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x4EE000
	public Vector2 GetClosest(Vector2 point) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Region$$GetClosest @ 0x4EE000
		// // UnityEngine_Vector2_o Region__GetClosest (Region_o __this, UnityEngine_Vector2_o point, const MethodInfo* method);
		//
		// undefined8 FUN_004ee000(ushort *param_1,int param_2,uint *param_3)
		//
		// {
		//   ushort uVar1;
		//   uint uVar2;
		//   int iVar3;
		//   long lVar4;
		//   uint uVar5;
		//
		//   uVar2 = (uint)*param_1;
		//   uVar5 = 3;
		//   switch(*param_1) {
		//   case 0:
		//   case 1:
		//   case 2:
		//     *param_3 = uVar2;
		//     if (uVar2 == 2) {
		//       param_3[1] = (uint)(param_1[1] >> 8) | (param_1[1] & 0xff00ff) << 8;
		//       uVar2 = (*(uint *)(param_1 + 2) & 0xff00ff00) >> 8 | (*(uint *)(param_1 + 2) & 0xff00ff) << 8;
		//       param_3[2] = uVar2 >> 0x10 | uVar2 << 0x10;
		//       return 1;
		//     }
		//     if (uVar2 == 1) {
		//       if (param_2 == 0) {
		//         return 1;
		//       }
		//       iVar3 = 0;
		//       do {
		//         *(undefined1 *)((long)param_3 + (long)iVar3 + 4) =
		//              *(undefined1 *)((long)param_1 + (long)iVar3 + 2);
		//         iVar3 = iVar3 + 1;
		//       } while (param_2 != iVar3);
		//       return 1;
		//     }
		//     return 0;
		//   case 4:
		//     break;
		//   case 5:
		//     uVar5 = 6;
		//     break;
		//   case 10:
		//     *param_3 = 7;
		//     uVar1 = param_1[1];
		//     lVar4 = 0;
		//     *(char *)((long)param_3 + 6) = (char)uVar1;
		//     *(char *)((long)param_3 + 7) = (char)(uVar1 >> 8);
		//     do {
		//       *(undefined1 *)((long)param_3 + lVar4 + 0xc) = *(undefined1 *)((long)param_1 + lVar4 + 8);
		//       lVar4 = lVar4 + 1;
		//     } while (lVar4 != 0x10);
		//     *(char *)(param_3 + 7) = (char)*(undefined4 *)(param_1 + 0xc);
		//     *(char *)((long)param_3 + 0x1d) = (char)((uint)*(undefined4 *)(param_1 + 0xc) >> 8);
		//     *(char *)((long)param_3 + 0x1e) = (char)param_1[0xd];
		//     *(undefined1 *)((long)param_3 + 0x1f) = *(undefined1 *)((long)param_1 + 0x1b);
		//     return 1;
		//   case 0xc:
		//     uVar5 = 5;
		//     break;
		//   default:
		//     if (uVar2 == 0x17) {
		//       uVar5 = 8;
		//       break;
		//     }
		//     if (uVar2 == 0x16) {
		//       uVar5 = 4;
		//       break;
		//     }
		//   case 3:
		//   case 6:
		//   case 7:
		//   case 8:
		//   case 9:
		//   case 0xb:
		//     uVar5 = 0xffffffff;
		//   }
		//   *param_3 = uVar5;
		//   return 0;
		// }
	}
}
