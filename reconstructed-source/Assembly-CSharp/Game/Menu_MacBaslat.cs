// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3937 | Namespace: (global) | Type: Menu_MacBaslat
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_MacBaslat : BaseGUIMenu
{
	// Fields
	public static Menu_MacBaslat current; // 0x0
	public GameObject playerObj; // 0x50
	public BitModelViewer model1; // 0x58
	public BitModelViewer model2; // 0x60
	public RuntimeAnimatorController pAC; // 0x68
	private BasePlayerController _player1; // 0x70
	private BasePlayerController _player2; // 0x78

	// Methods

	// RVA: 0x540534
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacBaslat$$OnAwake @ 0x540534
		// // void Menu_MacBaslat__OnAwake (Menu_MacBaslat_o* __this, const MethodInfo* method);
		//
		// void FUN_00540534(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x540590
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacBaslat$$OnStart @ 0x540590
		// // void Menu_MacBaslat__OnStart (Menu_MacBaslat_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x005331e8) */
		//
		// long FUN_00540590(void)
		//
		// {
		//   undefined4 uVar1;
		//   undefined *puVar2;
		//   long lVar3;
		//   int *piVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   undefined8 uVar7;
		//   int iVar8;
		//   undefined8 *puVar9;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//
		//   piVar4 = (int *)FUN_0050ac9c();
		//   puVar2 = PTR_DAT_0142f580;
		//   if (piVar4 != (int *)0x0) {
		//     lVar5 = FUN_0053319c(*(undefined8 *)(PTR_DAT_0142f580 + 0x1b8),(long)*piVar4);
		//     if (0 < *piVar4) {
		//       iVar8 = 0;
		//       uVar1 = *(undefined4 *)PTR_DAT_0142d738;
		//       do {
		//         puVar9 = *(undefined8 **)(*(long *)(piVar4 + 2) + (long)iVar8 * 8);
		//         if (lRam00000000014ca9e8 == 0) {
		//           lRam00000000014ca9e8 = FUN_004e9078(*(undefined8 *)(puVar2 + 0x1b8),".ctor",4);
		//         }
		//         uVar6 = FUN_004e9080(*puVar9,".ctor",uVar1,6);
		//         uVar7 = FUN_0052c8f8(*(undefined8 *)(puVar2 + 0x1b8));
		//         in_stack_00000010 = FUN_005093e8(uVar6,0);
		//         in_stack_00000018 = FUN_00508c90(*(undefined8 *)(*(long *)*puVar9 + 0x10));
		//         FUN_0050106c(lRam00000000014ca9e8,uVar7,&stack0x00000010,0);
		//         puVar9 = (undefined8 *)FUN_00533298(lVar5,8,(long)iVar8);
		//         *puVar9 = uVar7;
		//         iVar8 = iVar8 + 1;
		//       } while (iVar8 < *piVar4);
		//     }
		//     return lVar5;
		//   }
		//   lVar5 = FUN_004e8934(*(undefined8 *)(PTR_DAT_0142f580 + 0x1b8),1);
		//   FUN_004e8b3c();
		//   il2cpp_array_element_size(lVar5);
		//   if ((*(byte *)(lVar5 + 0x126) >> 5 & 1) == 0) {
		//     lVar3 = FUN_0052c7fc(0x20,lVar5);
		//     *(undefined8 *)(lVar3 + 0x10) = 0;
		//     memset((undefined8 *)(lVar3 + 0x10),0,0x10);
		//   }
		//   else if (*(long *)(lVar5 + 8) == 0) {
		//     lVar3 = FUN_0052c7c4(0x20,lVar5);
		//   }
		//   else {
		//     lVar3 = FUN_0052c834(0x20,lVar5);
		//   }
		//   *(undefined8 *)(lVar3 + 0x18) = 0;
		//   if ((char)*PTR_DAT_01456ad8 < '\0') {
		//     FUN_0053cb08(lVar3,lVar5);
		//   }
		//   return lVar3;
		// }
	}

	// RVA: 0x53B578
	public static void StartMatch(NotifyEvent callBack) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacBaslat$$StartMatch @ 0x53B578
		// // void Menu_MacBaslat__StartMatch (NotifyEvent_o* callBack, const MethodInfo* method);
		//
		// void FUN_0053b578(long param_1)
		//
		// {
		//   undefined4 *puVar1;
		//   long lVar2;
		//   long lVar3;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   undefined4 *unaff_x21;
		//   long unaff_x22;
		//   long *unaff_x23;
		//
		//   *(long *)(unaff_x20 + 8) = param_1 + -1;
		//   puVar1 = (undefined4 *)(*unaff_x23 + unaff_x22 * 0x18);
		//   *puVar1 = *unaff_x21;
		//   *(undefined8 *)(puVar1 + 2) = *(undefined8 *)(unaff_x21 + 2);
		//   *(undefined8 *)(puVar1 + 4) = *(undefined8 *)(unaff_x21 + 4);
		//   lVar2 = *unaff_x23;
		//   lVar3 = *(long *)(unaff_x20 + 0x50);
		//   *unaff_x19 = unaff_x20;
		//   unaff_x19[1] = lVar2 + unaff_x22 * 0x18;
		//   *(undefined1 *)(unaff_x19 + 3) = 1;
		//   unaff_x19[2] = lVar2 + lVar3 * 0x18;
		//   return;
		// }
	}

	// RVA: 0x54059C
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacBaslat$$OnShow @ 0x54059C
		// // void Menu_MacBaslat__OnShow (Menu_MacBaslat_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x005331e8) */
		//
		// long FUN_0054059c(int *param_1)
		//
		// {
		//   undefined4 uVar1;
		//   undefined *puVar2;
		//   long lVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   undefined8 uVar6;
		//   int iVar7;
		//   undefined8 *puVar8;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//
		//   puVar2 = PTR_DAT_0142f580;
		//   if (param_1 != (int *)0x0) {
		//     lVar4 = FUN_0053319c(*(undefined8 *)(PTR_DAT_0142f580 + 0x1b8),(long)*param_1);
		//     if (0 < *param_1) {
		//       iVar7 = 0;
		//       uVar1 = *(undefined4 *)PTR_DAT_0142d738;
		//       do {
		//         puVar8 = *(undefined8 **)(*(long *)(param_1 + 2) + (long)iVar7 * 8);
		//         if (lRam00000000014ca9e8 == 0) {
		//           lRam00000000014ca9e8 = FUN_004e9078(*(undefined8 *)(puVar2 + 0x1b8),".ctor",4);
		//         }
		//         uVar5 = FUN_004e9080(*puVar8,".ctor",uVar1,6);
		//         uVar6 = FUN_0052c8f8(*(undefined8 *)(puVar2 + 0x1b8));
		//         in_stack_00000010 = FUN_005093e8(uVar5,0);
		//         in_stack_00000018 = FUN_00508c90(*(undefined8 *)(*(long *)*puVar8 + 0x10));
		//         FUN_0050106c(lRam00000000014ca9e8,uVar6,&stack0x00000010,0);
		//         puVar8 = (undefined8 *)FUN_00533298(lVar4,8,(long)iVar7);
		//         *puVar8 = uVar6;
		//         iVar7 = iVar7 + 1;
		//       } while (iVar7 < *param_1);
		//     }
		//     return lVar4;
		//   }
		//   lVar4 = FUN_004e8934(*(undefined8 *)(PTR_DAT_0142f580 + 0x1b8),1);
		//   FUN_004e8b3c();
		//   il2cpp_array_element_size(lVar4);
		//   if ((*(byte *)(lVar4 + 0x126) >> 5 & 1) == 0) {
		//     lVar3 = FUN_0052c7fc(0x20,lVar4);
		//     *(undefined8 *)(lVar3 + 0x10) = 0;
		//     memset((undefined8 *)(lVar3 + 0x10),0,0x10);
		//   }
		//   else if (*(long *)(lVar4 + 8) == 0) {
		//     lVar3 = FUN_0052c7c4(0x20,lVar4);
		//   }
		//   else {
		//     lVar3 = FUN_0052c834(0x20,lVar4);
		//   }
		//   *(undefined8 *)(lVar3 + 0x18) = 0;
		//   if ((char)*PTR_DAT_01456ad8 < '\0') {
		//     FUN_0053cb08(lVar3,lVar4);
		//   }
		//   return lVar3;
		// }
	}

	// RVA: 0x540A14
	private void SelectUniforms() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacBaslat$$SelectUniforms @ 0x540A14
		// // void Menu_MacBaslat__SelectUniforms (Menu_MacBaslat_o* __this, const MethodInfo* method);
		//
		// void FUN_00540a14(void)
		//
		// {
		//   ushort uVar1;
		//   char cVar2;
		//   char cVar3;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long unaff_x22;
		//
		//   il2cpp_gc_wbarrier_set_field();
		//   uVar1 = *(ushort *)(unaff_x21 + 10);
		//   cVar2 = *(char *)(unaff_x21 + 0x1a);
		//   cVar3 = *(char *)(unaff_x21 + 0x1b);
		//   *(int *)(unaff_x19 + 0xbc) = (int)*(char *)(unaff_x21 + 0x1c);
		//   *(int *)(unaff_x19 + 0xc0) = (int)cVar3;
		//   *(int *)(unaff_x19 + 0xc4) = (int)cVar2;
		//   il2cpp_string_new(unaff_x22 + (ulong)uVar1);
		//   il2cpp_gc_wbarrier_set_field();
		//   il2cpp_string_new(unaff_x22 + (ulong)*(ushort *)(unaff_x21 + 0xe));
		//   il2cpp_gc_wbarrier_set_field();
		//   il2cpp_string_new(unaff_x22 + (ulong)*(ushort *)(unaff_x21 + 0x12));
		//   il2cpp_gc_wbarrier_set_field();
		//   il2cpp_string_new(unaff_x22 + (ulong)*(ushort *)(unaff_x21 + 0x16));
		//   (*(code *)PTR_il2cpp_gc_wbarrier_set_field_01461a88)();
		//   return;
		// }
	}

	// RVA: 0x540AFC
	private void CreateModelPlayer(DataTeam team) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacBaslat$$CreateModelPlayer @ 0x540AFC
		// // void Menu_MacBaslat__CreateModelPlayer (Menu_MacBaslat_o* __this, DataTeam_o* team, const MethodInfo* method);
		//
		// undefined8 FUN_00540afc(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   undefined4 *puVar3;
		//   long unaff_x19;
		//   ulong uVar4;
		//   uint unaff_w22;
		//
		//   uVar2 = il2cpp_array_class_get();
		//   uVar2 = il2cpp_array_new_specific(uVar2,(long)(int)unaff_w22);
		//   if (0 < (int)unaff_w22) {
		//     uVar4 = 0;
		//     do {
		//       puVar3 = (undefined4 *)FUN_00533298(uVar2,4,uVar4);
		//       lVar1 = uVar4 * 4;
		//       uVar4 = uVar4 + 1;
		//       *puVar3 = *(undefined4 *)(unaff_x19 + lVar1);
		//     } while (unaff_w22 != uVar4);
		//   }
		//   return uVar2;
		// }
	}

	// RVA: 0x540FB4
	private void LateUpdate() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacBaslat$$LateUpdate @ 0x540FB4
		// // void Menu_MacBaslat__LateUpdate (Menu_MacBaslat_o* __this, const MethodInfo* method);
		//
		// void FUN_00540fb4(long *param_1,long param_2,long param_3)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   long lVar3;
		//
		//   lVar3 = param_3 - param_2 >> 3;
		//   param_1[1] = 0;
		//   param_1[2] = 0;
		//   *param_1 = 0;
		//   lVar2 = FUN_00541024(param_1,lVar3);
		//   lVar1 = lVar2 + lVar3 * 8;
		//   *param_1 = lVar2;
		//   param_1[2] = lVar1;
		//   if (lVar3 != 0) {
		//     memmove(lVar2,param_2,param_3 - param_2);
		//   }
		//   param_1[1] = lVar1;
		//   return;
		// }
	}

	// RVA: 0x5410D4
	private void DoStartGame() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacBaslat$$DoStartGame @ 0x5410D4
		// // void Menu_MacBaslat__DoStartGame (Menu_MacBaslat_o* __this, const MethodInfo* method);
		//
		// bool FUN_005410d4(void)
		//
		// {
		//   int iVar1;
		//
		//   iVar1 = strcmp();
		//   return iVar1 == 0;
		// }
	}

	// RVA: 0x541194
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacBaslat$$.ctor @ 0x541194
		// // void Menu_MacBaslat___ctor (Menu_MacBaslat_o* __this, const MethodInfo* method);
		//
		// bool FUN_00541194(uint param_1)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   ulong uVar4;
		//   ushort *puVar5;
		//   uint unaff_w19;
		//   int unaff_w20;
		//   long unaff_x21;
		//   uint unaff_w22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   ulong unaff_x25;
		//   char *in_stack_00000008;
		//   char *in_stack_00000018;
		//   uint uVar3;
		//
		// code_r0x00541194:
		//   uVar4 = 0;
		//   uVar3 = param_1;
		//   do {
		//     uVar2 = (ushort)uVar3;
		//     uVar1 = unaff_w19 & 0xffff;
		//     if ((unaff_w19 >> 4 & 0xfff) < 0x24d) {
		//       puVar5 = (ushort *)(unaff_x21 + (ulong)uVar1 * 2);
		// code_r0x005411c0:
		//       unaff_w19 = (uint)*puVar5;
		//     }
		//     else if (unaff_w22 <= uVar1) {
		//       puVar5 = (ushort *)(unaff_x23 + (ulong)uVar1 * 2 + unaff_x24);
		//       goto code_r0x005411c0;
		//     }
		//     uVar1 = uVar3 & 0xffff;
		//     if ((uVar3 >> 4 & 0xfff) < 0x24d) {
		//       puVar5 = (ushort *)(unaff_x21 + (ulong)uVar1 * 2);
		// code_r0x005411ec:
		//       uVar2 = *puVar5;
		//     }
		//     else if (unaff_w22 <= uVar1) {
		//       puVar5 = (ushort *)(unaff_x23 + (ulong)uVar1 * 2 + unaff_x24);
		//       goto code_r0x005411ec;
		//     }
		//     if ((unaff_w19 & 0xffff) != (uint)uVar2) {
		//       return false;
		//     }
		//     if (((uint)(unaff_x25 >> 4) & 0xfffffff) < 0x24d) {
		//       puVar5 = (ushort *)(unaff_x21 + unaff_x25 * 2);
		// code_r0x00541220:
		//       unaff_x25 = (ulong)*puVar5;
		//     }
		//     else if (unaff_w22 <= (uint)unaff_x25) {
		//       puVar5 = (ushort *)(unaff_x23 + unaff_x25 * 2 + unaff_x24);
		//       goto code_r0x00541220;
		//     }
		//     if ((uint)(uVar4 >> 4) < 0x24d) {
		//       puVar5 = (ushort *)(unaff_x21 + uVar4 * 2);
		// code_r0x00541248:
		//       uVar4 = (ulong)*puVar5;
		//     }
		//     else if (unaff_w22 <= (uint)uVar4) {
		//       puVar5 = (ushort *)(unaff_x23 + uVar4 * 2 + unaff_x24);
		//       goto code_r0x00541248;
		//     }
		//     if ((int)unaff_x25 != (int)uVar4) {
		//       return false;
		//     }
		//     if ((*in_stack_00000018 == '\0') || (*in_stack_00000008 == '\0')) {
		//       return *in_stack_00000018 == '\0' && *in_stack_00000008 == '\0';
		//     }
		//     unaff_w19 = FUN_0053dbec(&stack0x00000018);
		//     if (unaff_w19 < 0x10000) {
		//       unaff_x25 = 0;
		//     }
		//     else {
		//       unaff_x25 = (ulong)(unaff_w19 & 0x3ff | 0xdc00);
		//       unaff_w19 = unaff_w20 + (unaff_w19 >> 10);
		//     }
		//     param_1 = FUN_0053dbec(&stack0x00000008);
		//     if (param_1 < 0x10000) goto code_r0x00541194;
		//     uVar3 = unaff_w20 + (param_1 >> 10);
		//     uVar4 = (ulong)(param_1 & 0x3ff | 0xdc00);
		//   } while( true );
		// }
	}
}
