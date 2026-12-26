// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3871 | Namespace: (global) | Type: Player
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Player
{
	// Fields
	public DataPlayer data; // 0x10
	public DataPlayerStats stats; // 0x18
	private Texture _flag; // 0x20
	private Texture _photo; // 0x28
	private string _shortName; // 0x30
	private string _surname; // 0x38

	// Properties
	public Texture flag { get; }
	public Texture photo { get; }
	public string mainPosName { get; }
	public string shortName { get; }
	public string surname { get; }

	// Methods

	// RVA: 0x9F67DC
	public Texture get_flag() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Player$$get_flag @ 0x9F67DC
		// // UnityEngine_Texture_o* Player__get_flag (Player_o* __this, const MethodInfo* method);
		//
		// void FUN_009f67dc(ulong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5)
		//
		// {
		//   long unaff_x24;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 uStack0000000000000028;
		//
		//   uStack0000000000000028 = param_4;
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142ad40);
		//     *(undefined1 *)(unaff_x24 + 0xdec) = 1;
		//   }
		//   in_stack_00000020 = 0;
		//   in_stack_00000008 = param_3;
		//   in_stack_00000010 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0143c268,&stack0x00000028);
		//   in_stack_00000018 = param_5;
		//   FUN_00540b54(param_2,&stack0x00000008);
		//   return;
		// }
	}

	// RVA: 0x9F6890
	public Texture get_photo() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Player$$get_photo @ 0x9F6890
		// // UnityEngine_Texture_o* Player__get_photo (Player_o* __this, const MethodInfo* method);
		//
		// void FUN_009f6890(long param_1,undefined8 param_2,undefined8 *param_3)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = *param_3;
		//   *(undefined8 *)(param_1 + 0x20) = param_2;
		//   *(undefined8 **)(param_1 + 0x28) = param_3;
		//   *(undefined8 *)(param_1 + 0x10) = uVar1;
		//   return;
		// }
	}

	// RVA: 0x9F696C
	public string get_mainPosName() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Player$$get_mainPosName @ 0x9F696C
		// // System_String_o* Player__get_mainPosName (Player_o* __this, const MethodInfo* method);
		//
		// void FUN_009f696c(ulong param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   code *UNRECOVERED_JUMPTABLE;
		//   long lVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   int *piVar7;
		//   ulong unaff_x23;
		//   long *unaff_x24;
		//   long unaff_x25;
		//
		//   if ((unaff_x23 & 1) == 0) {
		//     uVar1 = *(ushort *)(unaff_x25 + 0x48);
		//     if ((param_1 & 1) == 0) {
		//       UNRECOVERED_JUMPTABLE = *(code **)(*unaff_x24 + (ulong)uVar1 * 0x10 + 0x128);
		//     }
		//     else {
		//       lVar4 = FUN_0053647c();
		//       lVar5 = *unaff_x24;
		//       if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//         uVar6 = 0;
		//         piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == lVar4) {
		//             puVar3 = (undefined8 *)(lVar5 + (ulong)(*piVar7 + (uint)uVar1) * 0x10 + 0x128);
		//             goto code_r0x009f6d5c;
		//           }
		//           uVar6 = uVar6 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar6 < *(ushort *)(lVar5 + 0x11e));
		//       }
		//       puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x009f6d5c:
		//       UNRECOVERED_JUMPTABLE = (code *)*puVar3;
		//     }
		//   }
		//   else {
		//     if ((param_1 & 1) == 0) {
		//       uVar2 = *(undefined8 *)(*unaff_x24 + (ulong)*(ushort *)(unaff_x25 + 0x48) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar4 = *unaff_x24;
		//       if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//         uVar6 = 0;
		//         piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *(long *)(unaff_x25 + 0x18)) {
		//             lVar4 = lVar4 + (ulong)(*piVar7 + (uint)*(ushort *)(unaff_x25 + 0x48)) * 0x10 + 0x128;
		//             goto code_r0x009f6d1c;
		//           }
		//           uVar6 = uVar6 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar6 < *(ushort *)(lVar4 + 0x11e));
		//       }
		//       lVar4 = FUN_004ebb78();
		// code_r0x009f6d1c:
		//       uVar2 = *(undefined8 *)(lVar4 + 8);
		//     }
		//     puVar3 = (undefined8 *)FUN_00501104(uVar2);
		//     UNRECOVERED_JUMPTABLE = (code *)*puVar3;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x009f6c88. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x9F69E8
	public string get_shortName() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Player$$get_shortName @ 0x9F69E8
		// // System_String_o* Player__get_shortName (Player_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_009f69e8(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined4 uVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong in_x11;
		//   int *piVar8;
		//   int *in_x12;
		//   code *pcVar9;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   ulong unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000000;
		//
		// code_r0x009f69e8:
		//   do {
		//     if (*(long *)(in_x12 + -2) == param_1) {
		//       puVar3 = (undefined8 *)(in_x9 + (ulong)(uint)(*in_x12 + (int)unaff_x26) * 0x10 + 0x128);
		//       goto code_r0x009f6aa4;
		//     }
		//     in_x11 = in_x11 + 1;
		//     in_x12 = in_x12 + 4;
		//   } while (in_x11 < in_x10);
		// code_r0x009f6a04:
		//   puVar3 = (undefined8 *)FUN_004ebb78(unaff_x24,param_1,unaff_x26 & 0xffffffff);
		// code_r0x009f6aa4:
		//   uVar2 = (*(code *)*puVar3)(unaff_x24);
		// code_r0x009f6bdc:
		//   do {
		//     while( true ) {
		//       unaff_x23 = unaff_x23 + 1;
		//       if (unaff_x23 == unaff_x28) {
		//         return uVar2;
		//       }
		//       lVar7 = *(long *)(unaff_x27 + unaff_x23 * 8 + 0x20);
		//       unaff_x24 = *(long **)(lVar7 + 0x20);
		//       lVar1 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(lVar1 + 0x48) == -1) {
		//         FUN_005011d8(lVar1);
		//       }
		//       uVar5 = FUN_00536414(lVar1);
		//       if ((uVar5 & 1) != 0) break;
		//       if (*(char *)(lVar1 + 0x4a) != '\x04') goto code_r0x009f6bbc;
		// code_r0x009f6ba0:
		//       uVar2 = (*pcVar9)();
		//     }
		//     if ((*(short *)(lVar1 + 0x48) != -1) &&
		//        (((unaff_x24 == (long *)0x0 || ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0)) &&
		//         (*(long *)(in_stack_00000000 + 0x18) != 0)))) {
		//       if (unaff_x24 == (long *)0x0) goto code_r0x009f6ba0;
		//       if ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0) goto code_r0x009f6bdc;
		//       uVar5 = FUN_00536400(lVar1);
		//       FUN_0053647c(lVar1);
		//       uVar6 = FUN_004e9ad8();
		//       if ((uVar5 & 1) == 0) {
		//         unaff_x26 = (ulong)*(ushort *)(lVar1 + 0x48);
		//         if ((uVar6 & 1) != 0) break;
		//         pcVar9 = *(code **)(*unaff_x24 + unaff_x26 * 0x10 + 0x128);
		//       }
		//       else {
		//         if ((uVar6 & 1) == 0) {
		//           uVar4 = *(undefined8 *)(*unaff_x24 + (ulong)*(ushort *)(lVar1 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar7 = *unaff_x24;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)(lVar1 + 0x18)) {
		//                 lVar7 = lVar7 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar1 + 0x48)) * 0x10 + 0x128;
		//                 goto code_r0x009f6a60;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           lVar7 = FUN_004ebb78(unaff_x24);
		// code_r0x009f6a60:
		//           uVar4 = *(undefined8 *)(lVar7 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar4,lVar1);
		//         pcVar9 = (code *)*puVar3;
		//       }
		//       uVar2 = (*pcVar9)(unaff_x24);
		//       goto code_r0x009f6bdc;
		//     }
		// code_r0x009f6bbc:
		//     uVar2 = (*pcVar9)(unaff_x24);
		//   } while( true );
		//   param_1 = FUN_0053647c(lVar1);
		//   in_x9 = *unaff_x24;
		//   in_x10 = (ulong)*(ushort *)(in_x9 + 0x11e);
		//   if (in_x10 != 0) goto code_r0x009f69dc;
		//   goto code_r0x009f6a04;
		// code_r0x009f69dc:
		//   in_x11 = 0;
		//   in_x12 = (int *)(*(long *)(in_x9 + 0xb0) + 8);
		//   goto code_r0x009f69e8;
		// }
	}

	// RVA: 0x9F6E1C
	public string get_surname() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Player$$get_surname @ 0x9F6E1C
		// // System_String_o* Player__get_surname (Player_o* __this, const MethodInfo* method);
		//
		// void FUN_009f6e1c(void)
		//
		// {
		//   FUN_00540b54();
		//   return;
		// }
	}

	// RVA: 0x9F6F3C
	public string numName(string separator = " ") {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Player$$numName @ 0x9F6F3C
		// // System_String_o* Player__numName (Player_o* __this, System_String_o* separator, const MethodInfo* method);
		//
		// void FUN_009f6f3c(void)
		//
		// {
		//   byte bVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long *unaff_x22;
		//   long *unaff_x23;
		//   undefined8 in_stack_00000018;
		//
		//   FUN_0051e99c();
		//   func_0x005fd748(&stack0x00000018);
		//   FUN_0051ea2c(0);
		//   lVar3 = *unaff_x22;
		//   bVar1 = *(byte *)(*unaff_x23 + 0x120);
		//   if ((*(byte *)(lVar3 + 0x120) < bVar1) ||
		//      (*(long *)(*(long *)(lVar3 + 200) + (ulong)bVar1 * 8 + -8) != *unaff_x23)) {
		//     FUN_005555dc(&stack0x00000018,*(undefined8 *)(lVar3 + 0x40));
		//     uVar2 = FUN_0051f818(in_stack_00000018);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000018);
		//     unaff_x22 = (long *)0x0;
		//   }
		//   func_0x009f9064(unaff_x22);
		//   return;
		// }
	}

	// RVA: 0x9F6FDC
	public string numShortName(string separator = " ") {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Player$$numShortName @ 0x9F6FDC
		// // System_String_o* Player__numShortName (Player_o* __this, System_String_o* separator, const MethodInfo* method);
		//
		// void FUN_009f6fdc(undefined8 param_1)
		//
		// {
		//   func_0x005fd748(&stack0x00000018);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume(param_1);
		// }
	}

	// RVA: 0x9F7074
	public string numSurname(string separator = " ") {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Player$$numSurname @ 0x9F7074
		// // System_String_o* Player__numSurname (Player_o* __this, System_String_o* separator, const MethodInfo* method);
		//
		// void FUN_009f7074(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   undefined8 in_stack_00000018;
		//
		//   plVar3 = (long *)FUN_008912a8(&stack0x00000008,0);
		//   puVar2 = PTR_DAT_014355f8;
		//   if (plVar3 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   else {
		//     lVar5 = *plVar3;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_014355f8 + 0x120);
		//     if ((*(byte *)(lVar5 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar5 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_014355f8)) {
		//       FUN_005555dc(&stack0x00000018,*(undefined8 *)(lVar5 + 0x40));
		//       uVar4 = FUN_0051f818(in_stack_00000018);
		//       FUN_0051e99c(uVar4,0,0);
		//       func_0x005fd748(&stack0x00000018);
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = *plVar3;
		//     bVar1 = *(byte *)(*(long *)puVar2 + 0x120);
		//     if ((*(byte *)(lVar5 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar5 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)puVar2)) {
		//       FUN_005555dc(&stack0x00000018,*(undefined8 *)(lVar5 + 0x40));
		//       uVar4 = FUN_0051f818(in_stack_00000018);
		//       FUN_0051e99c(uVar4,0,0);
		//       func_0x005fd748(&stack0x00000018);
		//       plVar3 = (long *)0x0;
		//     }
		//   }
		//   func_0x009f933c(plVar3);
		//   return;
		// }
	}

	// RVA: 0x9F710C
	public Color GetSkinColor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Player$$GetSkinColor @ 0x9F710C
		// // UnityEngine_Color_o Player__GetSkinColor (Player_o* __this, const MethodInfo* method);
		//
		// void FUN_009f710c(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined8 uVar1;
		//   long in_x9;
		//   undefined8 unaff_x22;
		//   undefined8 in_stack_00000018;
		//
		//   if (*(long *)(in_x9 + -8) != param_3) {
		//     FUN_005555dc(&stack0x00000018,*(undefined8 *)(param_1 + 0x40));
		//     uVar1 = FUN_0051f818(in_stack_00000018);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000018);
		//     unaff_x22 = 0;
		//   }
		//   func_0x009f933c(unaff_x22);
		//   return;
		// }
	}

	// RVA: 0x9F7224
	public Color GetHeadColor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Player$$GetHeadColor @ 0x9F7224
		// // UnityEngine_Color_o Player__GetHeadColor (Player_o* __this, const MethodInfo* method);
		//
		// void FUN_009f7224(void)
		//
		// {
		//   byte bVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   lVar3 = *unaff_x21;
		//   bVar1 = *(byte *)(*unaff_x22 + 0x120);
		//   if ((*(byte *)(lVar3 + 0x120) < bVar1) ||
		//      (*(long *)(*(long *)(lVar3 + 200) + (ulong)bVar1 * 8 + -8) != *unaff_x22)) {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar3 + 0x40));
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *unaff_x21;
		//   bVar1 = *(byte *)(*unaff_x22 + 0x120);
		//   if ((*(byte *)(lVar3 + 0x120) < bVar1) ||
		//      (*(long *)(*(long *)(lVar3 + 200) + (ulong)bVar1 * 8 + -8) != *unaff_x22)) {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar3 + 0x40));
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//     unaff_x21 = (long *)0x0;
		//   }
		//   func_0x009f9708(unaff_x21);
		//   return;
		// }
	}

	// RVA: 0x9F72A4
	public Color GetHairColor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Player$$GetHairColor @ 0x9F72A4
		// // UnityEngine_Color_o Player__GetHairColor (Player_o* __this, const MethodInfo* method);
		//
		// void FUN_009f72a4(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined8 uVar1;
		//   long in_x9;
		//   undefined8 unaff_x21;
		//   undefined8 in_stack_00000008;
		//
		//   if (in_x9 != param_3) {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(param_1 + 0x40));
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//     unaff_x21 = 0;
		//   }
		//   func_0x009f9708(unaff_x21);
		//   return;
		// }
	}

	// RVA: 0x9F734C
	public Color GetPosColor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Player$$GetPosColor @ 0x9F734C
		// // UnityEngine_Color_o Player__GetPosColor (Player_o* __this, const MethodInfo* method);
		//
		// void FUN_009f734c(undefined8 param_1)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined4 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//
		//   if ((bRam00000000014f0dfc & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145e018);
		//     bRam00000000014f0dfc = 1;
		//   }
		//   uVar3 = FUN_0093f284(param_1,0);
		//   in_stack_00000010 = FUN_0089158c(uVar3,0);
		//   plVar4 = (long *)FUN_008912a8(&stack0x00000010,0);
		//   puVar2 = PTR_DAT_014355f8;
		//   if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   else {
		//     lVar5 = *plVar4;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_014355f8 + 0x120);
		//     if ((*(byte *)(lVar5 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar5 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_014355f8)) {
		//       FUN_005555dc(&stack0x00000018,*(undefined8 *)(lVar5 + 0x40));
		//       uVar3 = FUN_0051f818(in_stack_00000018);
		//       FUN_0051e99c(uVar3,0,0);
		//       func_0x005fd748(&stack0x00000018);
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = *plVar4;
		//     bVar1 = *(byte *)(*(long *)puVar2 + 0x120);
		//     if ((*(byte *)(lVar5 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar5 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)puVar2)) {
		//       FUN_005555dc(&stack0x00000018,*(undefined8 *)(lVar5 + 0x40));
		//       uVar3 = FUN_0051f818(in_stack_00000018);
		//       FUN_0051e99c(uVar3,0,0);
		//       func_0x005fd748(&stack0x00000018);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   func_0x009f9860(plVar4);
		//   return;
		// }
	}

	// RVA: 0x9F73F0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Player$$.ctor @ 0x9F73F0
		// // void Player___ctor (Player_o* __this, const MethodInfo* method);
		//
		// void FUN_009f73f0(undefined8 param_1)
		//
		// {
		//   byte bVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000018;
		//
		//   FUN_0051e99c(param_1,0,0);
		//   func_0x005fd748(&stack0x00000018);
		//   FUN_0051ea2c(0);
		//   lVar3 = *unaff_x21;
		//   bVar1 = *(byte *)(*unaff_x22 + 0x120);
		//   if ((*(byte *)(lVar3 + 0x120) < bVar1) ||
		//      (*(long *)(*(long *)(lVar3 + 200) + (ulong)bVar1 * 8 + -8) != *unaff_x22)) {
		//     FUN_005555dc(&stack0x00000018,*(undefined8 *)(lVar3 + 0x40));
		//     uVar2 = FUN_0051f818(in_stack_00000018);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000018);
		//     unaff_x21 = (long *)0x0;
		//   }
		//   func_0x009f9860(unaff_x21);
		//   return;
		// }
	}
}
