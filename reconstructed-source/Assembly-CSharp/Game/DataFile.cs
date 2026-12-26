// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3767 | Namespace: (global) | Type: DataFile
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public static class DataFile
{
	// Fields
	private static string[] _persistentDataPaths; // 0x0

	// Properties
	public static string persistentDataPathInternal { get; }
	public static string persistentDataPathExternal { get; }
	public static string[] persistentDataPaths { get; }
	public static string persistentDataPath { get; }

	// Methods

	// RVA: 0x722C60
	public static void DeleteFile(string filename) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$DeleteFile @ 0x722C60
		// // void DataFile__DeleteFile (System_String_o* filename, const MethodInfo* method);
		//
		// void FUN_00722c60(undefined1 param_1 [16],undefined8 param_2,undefined1 param_3 [16],
		//                  undefined8 param_4)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   undefined8 *unaff_x22;
		//   long lVar6;
		//   undefined8 *unaff_x23;
		//   uint uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//
		//   func_0x00db25d4();
		//   lVar3 = *(long *)(unaff_x19 + 0x60);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*unaff_x22);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x68);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01457ac8;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01457ac8,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x68);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x70);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01433ca8;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01433ca8,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x70);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x78);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01436b10;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01436b10,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x78);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x80);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0144fe70;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_0144fe70,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x80);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01438798;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01438798,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x90);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01449918;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01449918,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x90);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x98);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01460450;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01460450,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x98);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xa0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_014425c0;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_014425c0,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xa0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xa8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01443a50;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01443a50,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xa8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xb0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01459570;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01459570,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xb0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xb8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0142be58;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_0142be58,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xb8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   uVar9 = (undefined4)param_4;
		//   uVar8 = (undefined4)param_2;
		//   lVar3 = *(long *)(unaff_x19 + 0xc0);
		//   if (lVar3 != 0) {
		//     uVar7 = 0;
		//     while( true ) {
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = (undefined4)param_4;
		//       uVar8 = (undefined4)param_2;
		//       if (*(int *)(lVar3 + 0x18) <= (int)uVar7) break;
		//       lVar3 = *(long *)(unaff_x19 + 0xc0);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = (long)(int)uVar7;
		//       if (*(uint *)(lVar3 + 0x18) <= uVar7) {
		//         uVar4 = FUN_0051f84c();
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if (*(long *)(lVar3 + lVar6 * 8 + 0x20) != 0) {
		//         lVar5 = *(long *)(unaff_x19 + 0xc0);
		//         lVar3 = *(long *)(unaff_x19 + 0xd0);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		//           uVar4 = FUN_0051f84c();
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar5 = *(long *)(lVar5 + lVar6 * 8 + 0x20);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = FUN_00716afc(lVar5);
		//         lVar5 = *(long *)(unaff_x19 + 0xc0);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         uVar2 = *(undefined8 *)(lVar5 + lVar6 * 8 + 0x20);
		//         if (lVar3 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         func_0x00db25d4(lVar3,uVar4,uVar2,*unaff_x23);
		//       }
		//       lVar3 = *(long *)(unaff_x19 + 0xc0);
		//       uVar7 = uVar7 + 1;
		//     }
		//   }
		//   lVar3 = FUN_007224cc();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   FUN_00723178(lVar3,1);
		//   lVar3 = FUN_007224cc();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = FUN_007231ec(lVar3);
		//   func_0x00c29d94(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack0000000000000004 = uVar8;
		//   uStack000000000000000c = uVar9;
		//   FUN_00725988(lVar3);
		//   return;
		// }
	}

	// RVA: 0x722D44
	public static bool Exists(string filename) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$Exists @ 0x722D44
		// // bool DataFile__Exists (System_String_o* filename, const MethodInfo* method);
		//
		// void FUN_00722d44(undefined1 param_1 [16],undefined8 param_2,undefined1 param_3 [16],
		//                  undefined8 param_4)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   undefined8 *unaff_x22;
		//   long lVar6;
		//   undefined8 *unaff_x23;
		//   uint uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//
		//   func_0x00db25d4();
		//   lVar3 = *(long *)(unaff_x19 + 0x78);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*unaff_x22);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x80);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0144fe70;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_0144fe70,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x80);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01438798;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01438798,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x90);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01449918;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01449918,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x90);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x98);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01460450;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01460450,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x98);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xa0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_014425c0;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_014425c0,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xa0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xa8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01443a50;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01443a50,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xa8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xb0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01459570;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01459570,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xb0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xb8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0142be58;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_0142be58,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xb8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   uVar9 = (undefined4)param_4;
		//   uVar8 = (undefined4)param_2;
		//   lVar3 = *(long *)(unaff_x19 + 0xc0);
		//   if (lVar3 != 0) {
		//     uVar7 = 0;
		//     while( true ) {
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = (undefined4)param_4;
		//       uVar8 = (undefined4)param_2;
		//       if (*(int *)(lVar3 + 0x18) <= (int)uVar7) break;
		//       lVar3 = *(long *)(unaff_x19 + 0xc0);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = (long)(int)uVar7;
		//       if (*(uint *)(lVar3 + 0x18) <= uVar7) {
		//         uVar4 = FUN_0051f84c();
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if (*(long *)(lVar3 + lVar6 * 8 + 0x20) != 0) {
		//         lVar5 = *(long *)(unaff_x19 + 0xc0);
		//         lVar3 = *(long *)(unaff_x19 + 0xd0);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		//           uVar4 = FUN_0051f84c();
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar5 = *(long *)(lVar5 + lVar6 * 8 + 0x20);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = FUN_00716afc(lVar5);
		//         lVar5 = *(long *)(unaff_x19 + 0xc0);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         uVar2 = *(undefined8 *)(lVar5 + lVar6 * 8 + 0x20);
		//         if (lVar3 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         func_0x00db25d4(lVar3,uVar4,uVar2,*unaff_x23);
		//       }
		//       lVar3 = *(long *)(unaff_x19 + 0xc0);
		//       uVar7 = uVar7 + 1;
		//     }
		//   }
		//   lVar3 = FUN_007224cc();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   FUN_00723178(lVar3,1);
		//   lVar3 = FUN_007224cc();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = FUN_007231ec(lVar3);
		//   func_0x00c29d94(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack0000000000000004 = uVar8;
		//   uStack000000000000000c = uVar9;
		//   FUN_00725988(lVar3);
		//   return;
		// }
	}

	// RVA: 0x722DA4
	public static void SaveString(string filename, string data) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$SaveString @ 0x722DA4
		// // void DataFile__SaveString (System_String_o* filename, System_String_o* data, const MethodInfo* method);
		//
		// void FUN_00722da4(undefined1 param_1 [16],undefined8 param_2,undefined1 param_3 [16],
		//                  undefined8 param_4)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   undefined8 *unaff_x22;
		//   long lVar6;
		//   undefined8 *unaff_x23;
		//   uint uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//
		//   lVar3 = *(long *)(unaff_x19 + 0x80);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*unaff_x22);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01438798;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01438798,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x90);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01449918;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01449918,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x90);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x98);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01460450;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01460450,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x98);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xa0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_014425c0;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_014425c0,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xa0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xa8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01443a50;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01443a50,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xa8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xb0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01459570;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01459570,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xb0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xb8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0142be58;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_0142be58,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xb8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   uVar9 = (undefined4)param_4;
		//   uVar8 = (undefined4)param_2;
		//   lVar3 = *(long *)(unaff_x19 + 0xc0);
		//   if (lVar3 != 0) {
		//     uVar7 = 0;
		//     while( true ) {
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = (undefined4)param_4;
		//       uVar8 = (undefined4)param_2;
		//       if (*(int *)(lVar3 + 0x18) <= (int)uVar7) break;
		//       lVar3 = *(long *)(unaff_x19 + 0xc0);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = (long)(int)uVar7;
		//       if (*(uint *)(lVar3 + 0x18) <= uVar7) {
		//         uVar4 = FUN_0051f84c();
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if (*(long *)(lVar3 + lVar6 * 8 + 0x20) != 0) {
		//         lVar5 = *(long *)(unaff_x19 + 0xc0);
		//         lVar3 = *(long *)(unaff_x19 + 0xd0);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		//           uVar4 = FUN_0051f84c();
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar5 = *(long *)(lVar5 + lVar6 * 8 + 0x20);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = FUN_00716afc(lVar5);
		//         lVar5 = *(long *)(unaff_x19 + 0xc0);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         uVar2 = *(undefined8 *)(lVar5 + lVar6 * 8 + 0x20);
		//         if (lVar3 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         func_0x00db25d4(lVar3,uVar4,uVar2,*unaff_x23);
		//       }
		//       lVar3 = *(long *)(unaff_x19 + 0xc0);
		//       uVar7 = uVar7 + 1;
		//     }
		//   }
		//   lVar3 = FUN_007224cc();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   FUN_00723178(lVar3,1);
		//   lVar3 = FUN_007224cc();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = FUN_007231ec(lVar3);
		//   func_0x00c29d94(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack0000000000000004 = uVar8;
		//   uStack000000000000000c = uVar9;
		//   FUN_00725988(lVar3);
		//   return;
		// }
	}

	// RVA: 0x722FF4
	public static string LoadString(string filename) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$LoadString @ 0x722FF4
		// // System_String_o* DataFile__LoadString (System_String_o* filename, const MethodInfo* method);
		//
		// void FUN_00722ff4(undefined1 param_1 [16],undefined8 param_2,undefined1 param_3 [16],
		//                  undefined8 param_4)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar3;
		//   long lVar4;
		//   long lVar5;
		//   undefined8 *unaff_x23;
		//   uint unaff_w24;
		//   undefined4 uVar6;
		//   undefined4 uVar7;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//
		//   while( true ) {
		//     lVar5 = (long)(int)unaff_w24;
		//     if (*(uint *)(unaff_x20 + 0x18) <= unaff_w24) {
		//       uVar1 = FUN_0051f84c();
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     if (*(long *)(unaff_x20 + lVar5 * 8 + 0x20) != 0) {
		//       lVar4 = *(long *)(unaff_x19 + 0xc0);
		//       lVar3 = *(long *)(unaff_x19 + 0xd0);
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar4 + 0x18) <= unaff_w24) {
		//         uVar1 = FUN_0051f84c();
		//         FUN_0051e99c(uVar1,0,0);
		//       }
		//       lVar4 = *(long *)(lVar4 + lVar5 * 8 + 0x20);
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar1 = FUN_00716afc(lVar4);
		//       lVar4 = *(long *)(unaff_x19 + 0xc0);
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar4 + 0x18) <= unaff_w24) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       uVar2 = *(undefined8 *)(lVar4 + lVar5 * 8 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       func_0x00db25d4(lVar3,uVar1,uVar2,*unaff_x23);
		//     }
		//     lVar5 = *(long *)(unaff_x19 + 0xc0);
		//     unaff_w24 = unaff_w24 + 1;
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = (undefined4)param_4;
		//     uVar6 = (undefined4)param_2;
		//     if (*(int *)(lVar5 + 0x18) <= (int)unaff_w24) break;
		//     unaff_x20 = *(long *)(unaff_x19 + 0xc0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   lVar5 = FUN_007224cc();
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   FUN_00723178(lVar5,1);
		//   lVar5 = FUN_007224cc();
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar5 = FUN_007231ec(lVar5);
		//   func_0x00c29d94(0);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack0000000000000004 = uVar6;
		//   uStack000000000000000c = uVar7;
		//   FUN_00725988(lVar5);
		//   return;
		// }
	}

	// RVA: -1
	public static void SaveClass<T>(string filename, T data) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: -1
	public static T LoadClass<T>(string filename) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: 0x719A5C
	public static GameObject LoadResObj(string filename) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$LoadResObj @ 0x719A5C
		// // UnityEngine_GameObject_o* DataFile__LoadResObj (System_String_o* filename, const MethodInfo* method);
		//
		// void FUN_00719a5c(long *param_1)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   undefined8 *puVar10;
		//   ulong uVar11;
		//   long lVar12;
		//   int *piVar13;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   long unaff_x21;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long lVar14;
		//   long lVar15;
		//   long *unaff_x26;
		//   long *unaff_x27;
		//   long unaff_x28;
		//
		//   lVar6 = FUN_00719e54();
		//   if (param_1 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar6 != 0) && (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*param_1 + 0x40)), lVar7 == 0)) {
		//     uVar8 = FUN_0051fe50();
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if ((int)param_1[3] == 0) {
		//     uVar8 = FUN_0051f84c();
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   param_1[4] = lVar6;
		//   lVar6 = FUN_00719ee4();
		//   if ((lVar6 != 0) && (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*param_1 + 0x40)), lVar7 == 0)) {
		//     uVar8 = FUN_0051fe50();
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (*(uint *)(param_1 + 3) < 2) {
		//     uVar8 = FUN_0051f84c();
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   param_1[5] = lVar6;
		//   puVar3 = PTR_DAT_0143e520;
		//   if (((*(byte *)(*(long *)PTR_DAT_0143e520 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143e520 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00719f78(unaff_w20);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00711df0();
		//   if (unaff_x21 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0071a2d0();
		//   if ((*(byte *)(unaff_x28 + 0xd62) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     *(undefined1 *)(unaff_x28 + 0xd62) = 1;
		//   }
		//   lVar6 = **(long **)(*unaff_x26 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar4 = FUN_0070e7c0(lVar6);
		//   if (iVar4 == 8) {
		//     if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_0071a710();
		//   }
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if ((bRam00000000014c8ded & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01448d20);
		//     bRam00000000014c8ded = 1;
		//   }
		//   FUN_00711e58();
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if ((bRam00000000014c8def & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01458d70);
		//     bRam00000000014c8def = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar5 = func_0x00b9e528();
		//   if ((uVar5 & 1) == 0) {
		//     unaff_x19 = FUN_00712004();
		//   }
		//   puVar3 = PTR_DAT_0145a070;
		//   lVar6 = *(long *)PTR_DAT_0145a070;
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar6 = *(long *)puVar3;
		//   }
		//   *(long *)(*(long *)(lVar6 + 0xb8) + 0x38) = unaff_x19;
		//   if (unaff_x19 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((bRam00000000014c8ed0 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014404f0);
		//     bRam00000000014c8ed0 = 1;
		//   }
		//   puVar3 = PTR_DAT_01437c48;
		//   *(long *)(*(long *)(*(long *)PTR_DAT_01437c48 + 0xb8) + 0x10) = unaff_x19;
		//   uVar8 = *(undefined8 *)(unaff_x19 + 0x18);
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00722338(uVar8);
		//   lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//   if (lVar6 == 0) {
		//     return;
		//   }
		//   lVar7 = *(long *)(lVar6 + 0x68);
		//   if (lVar7 == 0) {
		//     plVar1 = *(long **)(lVar6 + 0x20);
		//     puVar10 = *(undefined8 **)(lVar6 + 0x28);
		//     UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar6 + 0x10);
		//     if (*(short *)(puVar10 + 9) == -1) {
		//       FUN_005011d8(puVar10);
		//     }
		//     uVar5 = FUN_00536414(puVar10);
		//     if ((uVar5 & 1) == 0) {
		//       if (*(char *)((long)puVar10 + 0x4a) == '\0') {
		//                     /* WARNING: Could not recover jumptable at 0x00723688. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//         (*UNRECOVERED_JUMPTABLE_00)(puVar10);
		//         return;
		//       }
		//     }
		//     else if ((*(short *)(puVar10 + 9) != -1) &&
		//             (((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) &&
		//              (*(long *)(lVar6 + 0x18) != 0)))) {
		//       if ((plVar1 != (long *)0x0) && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) {
		//         return;
		//       }
		//       uVar5 = FUN_00536400(puVar10);
		//       FUN_0053647c(puVar10);
		//       uVar11 = FUN_004e9ad8();
		//       if ((uVar5 & 1) == 0) {
		//         uVar2 = *(ushort *)(puVar10 + 9);
		//         if ((uVar11 & 1) == 0) {
		//           lVar6 = *plVar1 + (ulong)uVar2 * 0x10;
		//           UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar6 + 0x128);
		//           puVar10 = *(undefined8 **)(lVar6 + 0x130);
		//         }
		//         else {
		//           lVar6 = FUN_0053647c(puVar10);
		//           lVar7 = *plVar1;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar13 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar13 + -2) == lVar6) {
		//                 puVar10 = (undefined8 *)(lVar7 + (ulong)(*piVar13 + (uint)uVar2) * 0x10 + 0x128);
		//                 goto code_r0x0072374c;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar13 = piVar13 + 4;
		//             } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           puVar10 = (undefined8 *)FUN_004ebb78(plVar1,lVar6,(ulong)uVar2);
		// code_r0x0072374c:
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar10;
		//           puVar10 = (undefined8 *)puVar10[1];
		//         }
		//       }
		//       else {
		//         if ((uVar11 & 1) == 0) {
		//           uVar8 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(puVar10 + 9) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar6 = *plVar1;
		//           if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar13 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar13 + -2) == puVar10[3]) {
		//                 lVar6 = lVar6 + (ulong)(*piVar13 + (uint)*(ushort *)(puVar10 + 9)) * 0x10 + 0x128;
		//                 goto code_r0x0072371c;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar13 = piVar13 + 4;
		//             } while (uVar5 < *(ushort *)(lVar6 + 0x11e));
		//           }
		//           lVar6 = FUN_004ebb78(plVar1);
		// code_r0x0072371c:
		//           uVar8 = *(undefined8 *)(lVar6 + 8);
		//         }
		//         puVar10 = (undefined8 *)FUN_00501104(uVar8,puVar10);
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar10;
		//       }
		//     }
		//                     /* WARNING: Could not recover jumptable at 0x00723668. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (*UNRECOVERED_JUMPTABLE_00)(plVar1,puVar10);
		//     return;
		//   }
		//   lVar14 = *(long *)(lVar7 + 0x18);
		//   if (lVar14 != 0) {
		//     lVar15 = 0;
		//     do {
		//       lVar12 = *(long *)(lVar7 + lVar15 * 8 + 0x20);
		//       plVar1 = *(long **)(lVar12 + 0x20);
		//       lVar9 = *(long *)(lVar12 + 0x28);
		//       UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar12 + 0x10);
		//       if (*(short *)(lVar9 + 0x48) == -1) {
		//         FUN_005011d8(lVar9);
		//       }
		//       uVar5 = FUN_00536414(lVar9);
		//       if ((uVar5 & 1) == 0) {
		//         if (*(char *)(lVar9 + 0x4a) != '\0') goto code_r0x0072353c;
		//         (*UNRECOVERED_JUMPTABLE_00)(lVar9);
		//       }
		//       else if (((*(short *)(lVar9 + 0x48) == -1) ||
		//                ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//               (*(long *)(lVar6 + 0x18) == 0)) {
		// code_r0x0072353c:
		//         (*UNRECOVERED_JUMPTABLE_00)(plVar1,lVar9);
		//       }
		//       else if ((plVar1 == (long *)0x0) || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) {
		//         uVar5 = FUN_00536400(lVar9);
		//         FUN_0053647c(lVar9);
		//         uVar11 = FUN_004e9ad8();
		//         if ((uVar5 & 1) == 0) {
		//           uVar2 = *(ushort *)(lVar9 + 0x48);
		//           if ((uVar11 & 1) == 0) {
		//             lVar9 = *plVar1 + (ulong)uVar2 * 0x10;
		//             (**(code **)(lVar9 + 0x128))(plVar1,*(undefined8 *)(lVar9 + 0x130));
		//           }
		//           else {
		//             lVar9 = FUN_0053647c(lVar9);
		//             lVar12 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar12 + 0x11e) != 0) {
		//               uVar5 = 0;
		//               piVar13 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar13 + -2) == lVar9) {
		//                   puVar10 = (undefined8 *)(lVar12 + (ulong)(*piVar13 + (uint)uVar2) * 0x10 + 0x128);
		//                   goto code_r0x00723458;
		//                 }
		//                 uVar5 = uVar5 + 1;
		//                 piVar13 = piVar13 + 4;
		//               } while (uVar5 < *(ushort *)(lVar12 + 0x11e));
		//             }
		//             puVar10 = (undefined8 *)FUN_004ebb78(plVar1,lVar9,(ulong)uVar2);
		// code_r0x00723458:
		//             (*(code *)*puVar10)(plVar1,puVar10[1]);
		//           }
		//         }
		//         else {
		//           if ((uVar11 & 1) == 0) {
		//             uVar8 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar9 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar12 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar12 + 0x11e) != 0) {
		//               uVar5 = 0;
		//               piVar13 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar13 + -2) == *(long *)(lVar9 + 0x18)) {
		//                   lVar12 = lVar12 + (ulong)(*piVar13 + (uint)*(ushort *)(lVar9 + 0x48)) * 0x10 +
		//                            0x128;
		//                   goto code_r0x00723424;
		//                 }
		//                 uVar5 = uVar5 + 1;
		//                 piVar13 = piVar13 + 4;
		//               } while (uVar5 < *(ushort *)(lVar12 + 0x11e));
		//             }
		//             lVar12 = FUN_004ebb78(plVar1);
		// code_r0x00723424:
		//             uVar8 = *(undefined8 *)(lVar12 + 8);
		//           }
		//           puVar10 = (undefined8 *)FUN_00501104(uVar8,lVar9);
		//           (*(code *)*puVar10)(plVar1,puVar10);
		//         }
		//       }
		//       lVar15 = lVar15 + 1;
		//     } while (lVar15 != lVar14);
		//   }
		//   return;
		// }
	}

	// RVA: 0x723250
	public static string LoadResText(string filename) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$LoadResText @ 0x723250
		// // System_String_o* DataFile__LoadResText (System_String_o* filename, const MethodInfo* method);
		//
		// void FUN_00723250(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x71A118
	public static Texture LoadResTexture(string filename) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$LoadResTexture @ 0x71A118
		// // UnityEngine_Texture_o* DataFile__LoadResTexture (System_String_o* filename, const MethodInfo* method);
		//
		// void FUN_0071a118(long param_1)
		//
		// {
		//   ushort uVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   int *piVar7;
		//   long unaff_x19;
		//   ulong uVar8;
		//   long lVar9;
		//   long lVar10;
		//   long *plVar11;
		//   undefined8 uVar12;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long *unaff_x24;
		//   undefined8 *unaff_x25;
		//   long lVar13;
		//   long lVar14;
		//   undefined1 auVar15 [16];
		//
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x24;
		//   }
		//   lVar10 = *(long *)(*(long *)(param_1 + 0xb8) + 0x10);
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar11 = *(long **)(lVar10 + 0x10);
		//   if (plVar11 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar11 + 0x1f8))(plVar11);
		//   lVar10 = *unaff_x24;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *unaff_x24;
		//   }
		//   lVar10 = *(long *)(*(long *)(lVar10 + 0xb8) + 0x10);
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar11 = *(long **)(lVar10 + 0x18);
		//   if (plVar11 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar11 + 0x1f8))(plVar11,*(undefined8 *)(*plVar11 + 0x200));
		//   lVar9 = *(long *)(*(long *)(*unaff_x24 + 0xb8) + 0x10);
		//   lVar10 = lVar9;
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//     lVar10 = *(long *)(*(long *)(*unaff_x24 + 0xb8) + 0x10);
		//     if (lVar10 != 0) goto code_r0x0071a1e4;
		//   }
		//   else {
		// code_r0x0071a1e4:
		//     plVar11 = *(long **)(lVar9 + 0x18);
		//     uVar12 = *(undefined8 *)(lVar10 + 0x10);
		//     if (plVar11 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar11 + 600))(plVar11,uVar12,*(undefined8 *)(*plVar11 + 0x260));
		//     lVar10 = *(long *)(*(long *)(*unaff_x24 + 0xb8) + 0x10);
		//     uVar12 = FUN_0052c8f8(*unaff_x25);
		//     FUN_0071d814();
		//     *(undefined8 *)(unaff_x19 + 0x20) = uVar12;
		//     if (lVar10 != 0) {
		//       *(undefined8 *)(lVar10 + 0x20) = uVar12;
		//       return;
		//     }
		//   }
		//   auVar15 = FUN_0051ea2c(0);
		//   lVar10 = auVar15._0_8_;
		//   lVar9 = *(long *)(lVar10 + 0x68);
		//   uVar8 = auVar15._8_8_ & 0xffffffff;
		//   if (lVar9 != 0) {
		//     lVar13 = *(long *)(lVar9 + 0x18);
		//     if (lVar13 != 0) {
		//       lVar14 = 0;
		//       do {
		//         lVar6 = *(long *)(lVar9 + lVar14 * 8 + 0x20);
		//         plVar11 = *(long **)(lVar6 + 0x20);
		//         lVar2 = *(long *)(lVar6 + 0x28);
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar6 + 0x10);
		//         if (*(short *)(lVar2 + 0x48) == -1) {
		//           FUN_005011d8(lVar2);
		//         }
		//         uVar4 = FUN_00536414(lVar2);
		//         if ((uVar4 & 1) == 0) {
		//           if (*(char *)(lVar2 + 0x4a) != '\x01') goto code_r0x0071a5a4;
		// code_r0x0071a594:
		//           (*UNRECOVERED_JUMPTABLE_00)(uVar8,lVar2);
		//         }
		//         else if ((*(short *)(lVar2 + 0x48) == -1) ||
		//                 (((plVar11 != (long *)0x0 && ((*(byte *)(*plVar11 + 0x109) & 1) != 0)) ||
		//                  (*(long *)(lVar10 + 0x18) == 0)))) {
		// code_r0x0071a5a4:
		//           (*UNRECOVERED_JUMPTABLE_00)(plVar11,uVar8,lVar2);
		//         }
		//         else {
		//           if (plVar11 == (long *)0x0) goto code_r0x0071a594;
		//           if ((*(byte *)(*plVar11 + 0x109) & 1) == 0) {
		//             uVar4 = FUN_00536400(lVar2);
		//             FUN_0053647c(lVar2);
		//             uVar5 = FUN_004e9ad8();
		//             if ((uVar4 & 1) == 0) {
		//               uVar1 = *(ushort *)(lVar2 + 0x48);
		//               if ((uVar5 & 1) == 0) {
		//                 lVar2 = *plVar11 + (ulong)uVar1 * 0x10;
		//                 (**(code **)(lVar2 + 0x128))(plVar11,uVar8,*(undefined8 *)(lVar2 + 0x130));
		//               }
		//               else {
		//                 lVar2 = FUN_0053647c(lVar2);
		//                 lVar6 = *plVar11;
		//                 if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//                   uVar4 = 0;
		//                   piVar7 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar7 + -2) == lVar2) {
		//                       puVar3 = (undefined8 *)(lVar6 + (ulong)(*piVar7 + (uint)uVar1) * 0x10 + 0x128)
		//                       ;
		//                       goto code_r0x0071a4a8;
		//                     }
		//                     uVar4 = uVar4 + 1;
		//                     piVar7 = piVar7 + 4;
		//                   } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//                 }
		//                 puVar3 = (undefined8 *)FUN_004ebb78(plVar11,lVar2,(ulong)uVar1);
		// code_r0x0071a4a8:
		//                 (*(code *)*puVar3)(plVar11,uVar8,puVar3[1]);
		//               }
		//             }
		//             else {
		//               if ((uVar5 & 1) == 0) {
		//                 uVar12 = *(undefined8 *)(*plVar11 + (ulong)*(ushort *)(lVar2 + 0x48) * 0x10 + 0x130)
		//                 ;
		//               }
		//               else {
		//                 lVar6 = *plVar11;
		//                 if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//                   uVar4 = 0;
		//                   piVar7 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar7 + -2) == *(long *)(lVar2 + 0x18)) {
		//                       lVar6 = lVar6 + (ulong)(*piVar7 + (uint)*(ushort *)(lVar2 + 0x48)) * 0x10 +
		//                               0x128;
		//                       goto code_r0x0071a470;
		//                     }
		//                     uVar4 = uVar4 + 1;
		//                     piVar7 = piVar7 + 4;
		//                   } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//                 }
		//                 lVar6 = FUN_004ebb78(plVar11);
		// code_r0x0071a470:
		//                 uVar12 = *(undefined8 *)(lVar6 + 8);
		//               }
		//               puVar3 = (undefined8 *)FUN_00501104(uVar12,lVar2);
		//               (*(code *)*puVar3)(plVar11,uVar8,puVar3);
		//             }
		//           }
		//         }
		//         lVar14 = lVar14 + 1;
		//       } while (lVar14 != lVar13);
		//     }
		//     return;
		//   }
		//   plVar11 = *(long **)(lVar10 + 0x20);
		//   puVar3 = *(undefined8 **)(lVar10 + 0x28);
		//   UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar10 + 0x10);
		//   if (*(short *)(puVar3 + 9) == -1) {
		//     FUN_005011d8(puVar3);
		//   }
		//   uVar4 = FUN_00536414(puVar3);
		//   if ((uVar4 & 1) == 0) {
		//     if (*(char *)((long)puVar3 + 0x4a) == '\x01') {
		// code_r0x0071a5e8:
		//                     /* WARNING: Could not recover jumptable at 0x0071a60c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*UNRECOVERED_JUMPTABLE_00)(uVar8,puVar3);
		//       return;
		//     }
		//   }
		//   else if (((*(short *)(puVar3 + 9) != -1) &&
		//            ((plVar11 == (long *)0x0 || ((*(byte *)(*plVar11 + 0x109) & 1) == 0)))) &&
		//           (*(long *)(lVar10 + 0x18) != 0)) {
		//     if (plVar11 == (long *)0x0) goto code_r0x0071a5e8;
		//     if ((*(byte *)(*plVar11 + 0x109) & 1) != 0) {
		//       return;
		//     }
		//     uVar4 = FUN_00536400(puVar3);
		//     FUN_0053647c(puVar3);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) == 0) {
		//       uVar1 = *(ushort *)(puVar3 + 9);
		//       if ((uVar5 & 1) == 0) {
		//         lVar10 = *plVar11 + (ulong)uVar1 * 0x10;
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar10 + 0x128);
		//         puVar3 = *(undefined8 **)(lVar10 + 0x130);
		//       }
		//       else {
		//         lVar10 = FUN_0053647c(puVar3);
		//         lVar9 = *plVar11;
		//         if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar7 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar7 + -2) == lVar10) {
		//               puVar3 = (undefined8 *)(lVar9 + (ulong)(*piVar7 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x0071a700;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar7 = piVar7 + 4;
		//           } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(plVar11,lVar10,(ulong)uVar1);
		// code_r0x0071a700:
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar3;
		//         puVar3 = (undefined8 *)puVar3[1];
		//       }
		//     }
		//     else {
		//       if ((uVar5 & 1) == 0) {
		//         uVar12 = *(undefined8 *)(*plVar11 + (ulong)*(ushort *)(puVar3 + 9) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar10 = *plVar11;
		//         if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar7 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar7 + -2) == puVar3[3]) {
		//               lVar10 = lVar10 + (ulong)(*piVar7 + (uint)*(ushort *)(puVar3 + 9)) * 0x10 + 0x128;
		//               goto code_r0x0071a6cc;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar7 = piVar7 + 4;
		//           } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//         }
		//         lVar10 = FUN_004ebb78(plVar11);
		// code_r0x0071a6cc:
		//         uVar12 = *(undefined8 *)(lVar10 + 8);
		//       }
		//       puVar3 = (undefined8 *)FUN_00501104(uVar12,puVar3);
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar3;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0071a638. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)(plVar11,uVar8,puVar3);
		//   return;
		// }
	}

	// RVA: 0x72331C
	public static JSONNode LoadResJSon(string filename) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$LoadResJSon @ 0x72331C
		// // SimpleJSON_JSONNode_o* DataFile__LoadResJSon (System_String_o* filename, const MethodInfo* method);
		//
		// undefined8 FUN_0072331c(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_0051ea2c();
		//   uVar1 = func_0x00db4b38(0);
		//   if ((uVar1 & 1) == 0) {
		//     in_stack_00000008 = 0;
		//   }
		//   return in_stack_00000008;
		// }
	}

	// RVA: 0x723334
	public static bool IsDirectoryWritable(string path) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$IsDirectoryWritable @ 0x723334
		// // bool DataFile__IsDirectoryWritable (System_String_o* path, const MethodInfo* method);
		//
		// undefined8 FUN_00723334(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 in_stack_00000008;
		//
		//   uVar1 = func_0x00db4b38();
		//   if ((uVar1 & 1) == 0) {
		//     in_stack_00000008 = 0;
		//   }
		//   return in_stack_00000008;
		// }
	}

	// RVA: 0x7234D8
	private static string GetPersistentDataPath(string[] components) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$GetPersistentDataPath @ 0x7234D8
		// // System_String_o* DataFile__GetPersistentDataPath (System_String_array* components, const MethodInfo* method);
		//
		// void FUN_007234d8(void)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   long lVar6;
		//   int *piVar7;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long unaff_x21;
		//   code *pcVar8;
		//   ulong unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   long unaff_x25;
		//
		//   do {
		//     FUN_0053647c(unaff_x21);
		//     uVar4 = FUN_004e9ad8();
		//     if ((unaff_x22 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//       if ((uVar4 & 1) == 0) {
		//         lVar5 = *unaff_x20 + (ulong)uVar1 * 0x10;
		//         (**(code **)(lVar5 + 0x128))(unaff_x20,*(undefined8 *)(lVar5 + 0x130));
		//       }
		//       else {
		//         lVar5 = FUN_0053647c(unaff_x21);
		//         lVar6 = *unaff_x20;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar7 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar7 + -2) == lVar5) {
		//               puVar3 = (undefined8 *)(lVar6 + (ulong)(*piVar7 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x00723458;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar7 = piVar7 + 4;
		//           } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(unaff_x20,lVar5,(ulong)uVar1);
		// code_r0x00723458:
		//         (*(code *)*puVar3)(unaff_x20,puVar3[1]);
		//       }
		//     }
		//     else {
		//       if ((uVar4 & 1) == 0) {
		//         uVar2 = *(undefined8 *)(*unaff_x20 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar5 = *unaff_x20;
		//         if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar7 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//               lVar5 = lVar5 + (ulong)(*piVar7 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 + 0x128;
		//               goto code_r0x00723424;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar7 = piVar7 + 4;
		//           } while (uVar4 < *(ushort *)(lVar5 + 0x11e));
		//         }
		//         lVar5 = FUN_004ebb78(unaff_x20);
		// code_r0x00723424:
		//         uVar2 = *(undefined8 *)(lVar5 + 8);
		//       }
		//       puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x21);
		//       (*(code *)*puVar3)(unaff_x20,puVar3);
		//     }
		//     do {
		//       while( true ) {
		//         unaff_x25 = unaff_x25 + 1;
		//         if (unaff_x25 == unaff_x24) {
		//           return;
		//         }
		//         lVar5 = *(long *)(unaff_x23 + unaff_x25 * 8 + 0x20);
		//         unaff_x20 = *(long **)(lVar5 + 0x20);
		//         unaff_x21 = *(long *)(lVar5 + 0x28);
		//         pcVar8 = *(code **)(lVar5 + 0x10);
		//         if (*(short *)(unaff_x21 + 0x48) == -1) {
		//           FUN_005011d8(unaff_x21);
		//         }
		//         uVar4 = FUN_00536414(unaff_x21);
		//         if ((uVar4 & 1) != 0) break;
		//         if (*(char *)(unaff_x21 + 0x4a) == '\0') {
		//           (*pcVar8)(unaff_x21);
		//         }
		//         else {
		// code_r0x0072353c:
		//           (*pcVar8)(unaff_x20,unaff_x21);
		//         }
		//       }
		//       if ((*(short *)(unaff_x21 + 0x48) == -1) ||
		//          (((unaff_x20 != (long *)0x0 && ((*(byte *)(*unaff_x20 + 0x109) & 1) != 0)) ||
		//           (*(long *)(unaff_x19 + 0x18) == 0)))) goto code_r0x0072353c;
		//     } while ((unaff_x20 != (long *)0x0) && ((*(byte *)(*unaff_x20 + 0x109) & 1) != 0));
		//     uVar4 = FUN_00536400(unaff_x21);
		//     unaff_x22 = uVar4 & 0xffffffff;
		//   } while( true );
		// }
	}

	// RVA: 0x723778
	public static string get_persistentDataPathInternal() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$get_persistentDataPathInternal @ 0x723778
		// // System_String_o* DataFile__get_persistentDataPathInternal (const MethodInfo* method);
		//
		// void FUN_00723778(void)
		//
		// {
		//   long lVar1;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_01451428);
		//   *(undefined1 *)(unaff_x20 + 0xed1) = 1;
		//   lVar1 = *(long *)(unaff_x19 + 0xd0);
		//   if (lVar1 == 0) {
		//     FUN_00722668();
		//     lVar1 = *(long *)(unaff_x19 + 0xd0);
		//     if (lVar1 == 0) {
		//       FUN_0051ea2c();
		//       lVar1 = 0;
		//     }
		//   }
		//   lVar1 = func_0x00db23f0(lVar1,*(undefined8 *)PTR_DAT_01450098);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   func_0x00c9129c(&stack0x00000018,lVar1,*(undefined8 *)PTR_DAT_01438268);
		//   FUN_0052c85c(*(undefined8 *)PTR_DAT_01444270);
		//   return;
		// }
	}

	// RVA: 0x723BFC
	public static string get_persistentDataPathExternal() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$get_persistentDataPathExternal @ 0x723BFC
		// // System_String_o* DataFile__get_persistentDataPathExternal (const MethodInfo* method);
		//
		// void FUN_00723bfc(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//   undefined8 uVar1;
		//   long unaff_x20;
		//
		//   UNRECOVERED_JUMPTABLE = (code *)FUN_00554b40();
		//   if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//     uVar1 = FUN_0051ff98("UnityEngine.GUIStyle::get_wordWrap()");
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   *(code **)(unaff_x20 + 0xf08) = UNRECOVERED_JUMPTABLE;
		//                     /* WARNING: Could not recover jumptable at 0x00723c3c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x7242F4
	public static string[] get_persistentDataPaths() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$get_persistentDataPaths @ 0x7242F4
		// // System_String_array* DataFile__get_persistentDataPaths (const MethodInfo* method);
		//
		// void FUN_007242f4(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   undefined8 uVar1;
		//   code *UNRECOVERED_JUMPTABLE;
		//   long unaff_x24;
		//
		//   if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//     UNRECOVERED_JUMPTABLE =
		//          (code *)FUN_00554b40(
		//                              "UnityEngine.GUIStyle::Internal_Draw2_Injected(UnityEngine.Rect&,UnityEngine.GUIContent,System.Int32,System.Boolean)"
		//                              );
		//     if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//       uVar1 = FUN_0051ff98(
		//                           "UnityEngine.GUIStyle::Internal_Draw2_Injected(UnityEngine.Rect&,UnityEngine.GUIContent,System.Int32,System.Boolean)"
		//                           );
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     *(code **)(unaff_x24 + 0xfd0) = UNRECOVERED_JUMPTABLE;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00724360. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)(param_1,param_2);
		//   return;
		// }
	}

	// RVA: 0x722CE0
	public static string get_persistentDataPath() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$get_persistentDataPath @ 0x722CE0
		// // System_String_o* DataFile__get_persistentDataPath (const MethodInfo* method);
		//
		// void FUN_00722ce0(undefined1 param_1 [16],undefined8 param_2,undefined1 param_3 [16],
		//                  undefined8 param_4)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long lVar6;
		//   undefined8 *unaff_x23;
		//   uint uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01433ca8;
		//   func_0x00db25d4();
		//   lVar3 = *(long *)(unaff_x19 + 0x70);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x78);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01436b10;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01436b10,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x78);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x80);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0144fe70;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_0144fe70,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x80);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01438798;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01438798,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x90);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01449918;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01449918,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x90);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x98);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01460450;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01460450,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x98);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xa0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_014425c0;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_014425c0,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xa0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xa8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01443a50;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01443a50,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xa8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xb0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01459570;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01459570,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xb0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xb8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0142be58;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_0142be58,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xb8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   uVar9 = (undefined4)param_4;
		//   uVar8 = (undefined4)param_2;
		//   lVar3 = *(long *)(unaff_x19 + 0xc0);
		//   if (lVar3 != 0) {
		//     uVar7 = 0;
		//     while( true ) {
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = (undefined4)param_4;
		//       uVar8 = (undefined4)param_2;
		//       if (*(int *)(lVar3 + 0x18) <= (int)uVar7) break;
		//       lVar3 = *(long *)(unaff_x19 + 0xc0);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = (long)(int)uVar7;
		//       if (*(uint *)(lVar3 + 0x18) <= uVar7) {
		//         uVar4 = FUN_0051f84c();
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if (*(long *)(lVar3 + lVar6 * 8 + 0x20) != 0) {
		//         lVar5 = *(long *)(unaff_x19 + 0xc0);
		//         lVar3 = *(long *)(unaff_x19 + 0xd0);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		//           uVar4 = FUN_0051f84c();
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar5 = *(long *)(lVar5 + lVar6 * 8 + 0x20);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = FUN_00716afc(lVar5);
		//         lVar5 = *(long *)(unaff_x19 + 0xc0);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         uVar2 = *(undefined8 *)(lVar5 + lVar6 * 8 + 0x20);
		//         if (lVar3 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         func_0x00db25d4(lVar3,uVar4,uVar2,*unaff_x23);
		//       }
		//       lVar3 = *(long *)(unaff_x19 + 0xc0);
		//       uVar7 = uVar7 + 1;
		//     }
		//   }
		//   lVar3 = FUN_007224cc();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   FUN_00723178(lVar3,1);
		//   lVar3 = FUN_007224cc();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = FUN_007231ec(lVar3);
		//   func_0x00c29d94(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack0000000000000004 = uVar8;
		//   uStack000000000000000c = uVar9;
		//   FUN_00725988(lVar3);
		//   return;
		// }
	}

	// RVA: 0x72449C
	public static string GetPersistentFile(string relativePath) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$GetPersistentFile @ 0x72449C
		// // System_String_o* DataFile__GetPersistentFile (System_String_o* relativePath, const MethodInfo* method);
		//
		// void FUN_0072449c(undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5,undefined4 param_6,undefined4 param_7,undefined4 param_8)
		//
		// {
		//   long unaff_x29;
		//
		//   *(undefined4 *)(unaff_x29 + -0x10) = param_1;
		//   *(undefined4 *)(unaff_x29 + -0xc) = param_2;
		//   *(undefined4 *)(unaff_x29 + -8) = param_3;
		//   *(undefined4 *)(unaff_x29 + -4) = param_4;
		//   *(undefined4 *)(unaff_x29 + -0x20) = param_5;
		//   *(undefined4 *)(unaff_x29 + -0x1c) = param_6;
		//   *(undefined4 *)(unaff_x29 + -0x18) = param_7;
		//   *(undefined4 *)(unaff_x29 + -0x14) = param_8;
		//   FUN_007244cc();
		//   return;
		// }
	}

	// RVA: 0x724634
	public static bool SaveData(string relativePath, byte[] data) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$SaveData @ 0x724634
		// // bool DataFile__SaveData (System_String_o* relativePath, System_Byte_array* data, const MethodInfo* method);
		//
		// void FUN_00724634(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//   undefined8 uVar1;
		//   long unaff_x24;
		//
		//   UNRECOVERED_JUMPTABLE = (code *)FUN_00554b40();
		//   if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//     uVar1 = FUN_0051ff98(
		//                         "UnityEngine.GUIStyle::Internal_GetCursorPixelPosition_Injected(UnityEngine.Rect&,UnityEngine.GUIContent,System.Int32,UnityEngine.Vector2&)"
		//                         );
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   *(code **)(unaff_x24 + 0xfe8) = UNRECOVERED_JUMPTABLE;
		//                     /* WARNING: Could not recover jumptable at 0x0072468c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x7247B8
	private static bool SaveData(string relativePath, byte[] data, int pathIndex) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$SaveData @ 0x7247B8
		// // bool DataFile__SaveData (System_String_o* relativePath, System_Byte_array* data, int32_t pathIndex, const MethodInfo* method);
		//
		// void FUN_007247b8(void)
		//
		// {
		//   undefined8 uVar1;
		//   code *UNRECOVERED_JUMPTABLE;
		//   long unaff_x22;
		//
		//   if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//     uVar1 = FUN_0051ff98(
		//                         "UnityEngine.GUIStyle::Internal_CalcSize_Injected(UnityEngine.GUIContent,UnityEngine.Vector2&)"
		//                         );
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   *(code **)(unaff_x22 + 0xff8) = UNRECOVERED_JUMPTABLE;
		//                     /* WARNING: Could not recover jumptable at 0x007247fc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x724590
	public static bool FileExists(string path, string relativePath) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataFile$$FileExists @ 0x724590
		// // bool DataFile__FileExists (System_String_o* path, System_String_o* relativePath, const MethodInfo* method);
		//
		// void FUN_00724590(code *UNRECOVERED_JUMPTABLE)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x007245ac. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}
}
