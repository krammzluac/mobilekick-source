// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3877 | Namespace: (global) | Type: StadiumController
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class StadiumController : MonoBehaviour
{
	// Fields
	public static StadiumController current; // 0x0
	public Text fps; // 0x18
	public Terrain terrain; // 0x20
	public GameObject confettiObj; // 0x28
	public AudioClip clipBackground; // 0x30
	public AudioClip clipEnd; // 0x38
	private float _deltaTime; // 0x40
	private GameObject _conf1; // 0x48
	private GameObject _conf2; // 0x50

	// Methods

	// RVA: 0xA0681C
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] StadiumController$$Awake @ 0xA0681C
		// // void StadiumController__Awake (StadiumController_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_00a0681c(long param_1)
		//
		// {
		//   bool in_CY;
		//   long *plVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   undefined4 *puVar4;
		//   undefined8 extraout_x1;
		//   long in_x9;
		//   long in_x10;
		//   undefined8 unaff_x19;
		//   undefined8 unaff_x29;
		//   undefined *puVar5;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined *in_stack_00000018;
		//
		//   if ((((in_CY) && (*(long *)(*(long *)(param_1 + 200) + in_x10 * 8 + -8) == in_x9)) &&
		//       (plVar1 = (long *)(**(code **)(param_1 + 0x228))(), plVar1 != (long *)0x0)) &&
		//      (*plVar1 == *(long *)PTR_DAT_014308e0)) {
		//     register0x00000008 = (BADSPACEBASE *)&stack0x00000020;
		//     uVar2 = in_stack_00000008;
		//     unaff_x29 = in_stack_00000010;
		//     puVar5 = in_stack_00000018;
		//   }
		//   else {
		//     uVar2 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//     func_0x009e2b00(uVar2,*(undefined8 *)PTR_DAT_014214a0,*(undefined8 *)PTR_DAT_01432a80,0);
		//     FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_0142b120);
		//     puVar5 = &DAT_00a068ec;
		//     FUN_00557724();
		//     unaff_x19 = extraout_x1;
		//   }
		//   *(undefined8 *)((long)register0x00000008 + -0x20) = uVar2;
		//   *(undefined8 *)((long)register0x00000008 + -0x10) = unaff_x29;
		//   *(undefined **)((long)register0x00000008 + -8) = puVar5;
		//   lVar3 = FUN_00540c0c(unaff_x19,0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   puVar4 = (undefined4 *)FUN_0052cdd0(lVar3);
		//   return *puVar4;
		// }
	}

	// RVA: 0xA06870
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] StadiumController$$Start @ 0xA06870
		// // void StadiumController__Start (StadiumController_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_00a06870(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   undefined4 *puVar3;
		//   undefined8 extraout_x1;
		//
		//   uVar1 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//   func_0x009e2b00(uVar1,*(undefined8 *)PTR_DAT_014214a0,*(undefined8 *)PTR_DAT_01432a80,0);
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_0142b120);
		//   FUN_00557724();
		//   lVar2 = FUN_00540c0c(extraout_x1,0);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   puVar3 = (undefined4 *)FUN_0052cdd0(lVar2);
		//   return *puVar3;
		// }
	}

	// RVA: 0xA06944
	private void Update() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] StadiumController$$Update @ 0xA06944
		// // void StadiumController__Update (StadiumController_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x00540c58) */
		// /* WARNING: Removing unreachable block (ram,0x00540c7c) */
		// /* WARNING: Removing unreachable block (ram,0x00540c88) */
		// /* WARNING: Removing unreachable block (ram,0x00540c98) */
		// /* WARNING: Removing unreachable block (ram,0x00540cb8) */
		// /* WARNING: Removing unreachable block (ram,0x00540ca8) */
		// /* WARNING: Removing unreachable block (ram,0x00540cd4) */
		// /* WARNING: Removing unreachable block (ram,0x00540cdc) */
		//
		// undefined8 FUN_00a06944(void)
		//
		// {
		//   byte bVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   undefined8 unaff_x21;
		//   undefined8 unaff_x22;
		//   undefined8 unaff_x23;
		//   undefined8 unaff_x24;
		//   undefined8 unaff_x25;
		//   undefined8 unaff_x26;
		//   undefined8 unaff_x27;
		//   undefined8 unaff_x29;
		//   undefined *puVar5;
		//   long in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined *in_stack_00000018;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_0142fdb8);
		//   *(undefined1 *)(unaff_x20 + 0xe91) = 1;
		//   if (unaff_x19 == (long *)0x0) {
		//     uVar2 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01456220);
		//     func_0x009dcac8(uVar2,*(undefined8 *)PTR_DAT_01432a80,0);
		//   }
		//   else {
		//     lVar4 = *unaff_x19;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_01425458 + 0x120);
		//     if ((((bVar1 <= *(byte *)(lVar4 + 0x120)) &&
		//          (*(long *)(*(long *)(lVar4 + 200) + (ulong)bVar1 * 8 + -8) == *(long *)PTR_DAT_01425458))
		//         && (plVar3 = (long *)(**(code **)(lVar4 + 0x228))(), plVar3 != (long *)0x0)) &&
		//        (*plVar3 == *(long *)PTR_DAT_014342f8)) {
		//       register0x00000008 = (BADSPACEBASE *)&stack0x00000020;
		//       uVar2 = in_stack_00000008;
		//       unaff_x20 = in_stack_00000000;
		//       unaff_x29 = in_stack_00000010;
		//       puVar5 = in_stack_00000018;
		//       goto FUN_00540c0c;
		//     }
		//     uVar2 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//     func_0x009e2b00(uVar2,*(undefined8 *)PTR_DAT_014214a0,*(undefined8 *)PTR_DAT_01432a80,0);
		//   }
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_0144eba0);
		//   puVar5 = &DAT_00a06a50;
		//   FUN_00557724();
		// FUN_00540c0c:
		//   *(undefined8 *)((long)register0x00000008 + -0x60) = unaff_x27;
		//   *(undefined8 *)((long)register0x00000008 + -0x50) = unaff_x26;
		//   *(undefined8 *)((long)register0x00000008 + -0x48) = unaff_x25;
		//   *(undefined8 *)((long)register0x00000008 + -0x40) = unaff_x24;
		//   *(undefined8 *)((long)register0x00000008 + -0x38) = unaff_x23;
		//   *(undefined8 *)((long)register0x00000008 + -0x30) = unaff_x22;
		//   *(undefined8 *)((long)register0x00000008 + -0x28) = unaff_x21;
		//   *(long *)((long)register0x00000008 + -0x20) = unaff_x20;
		//   *(undefined8 *)((long)register0x00000008 + -0x18) = uVar2;
		//   *(undefined8 *)((long)register0x00000008 + -0x10) = unaff_x29;
		//   *(undefined **)((long)register0x00000008 + -8) = puVar5;
		//   uVar2 = FUN_005071b4();
		//   if (*(long *)((long)register0x00000008 + -0x68) != 0) {
		//     il2cpp_raise_exception(*(long *)((long)register0x00000008 + -0x68));
		//   }
		//   return uVar2;
		// }
	}

	// RVA: 0xA06990
	private void ShowFps() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] StadiumController$$ShowFps @ 0xA06990
		// // void StadiumController__ShowFps (StadiumController_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x00540c58) */
		// /* WARNING: Removing unreachable block (ram,0x00540c7c) */
		// /* WARNING: Removing unreachable block (ram,0x00540c88) */
		// /* WARNING: Removing unreachable block (ram,0x00540c98) */
		// /* WARNING: Removing unreachable block (ram,0x00540cb8) */
		// /* WARNING: Removing unreachable block (ram,0x00540ca8) */
		// /* WARNING: Removing unreachable block (ram,0x00540cd4) */
		// /* WARNING: Removing unreachable block (ram,0x00540cdc) */
		//
		// undefined8 FUN_00a06990(long param_1)
		//
		// {
		//   bool in_ZR;
		//   undefined8 uVar1;
		//   long *plVar2;
		//   undefined8 unaff_x20;
		//   undefined8 unaff_x21;
		//   undefined8 unaff_x22;
		//   undefined8 unaff_x23;
		//   undefined8 unaff_x24;
		//   undefined8 unaff_x25;
		//   undefined8 unaff_x26;
		//   undefined8 unaff_x27;
		//   undefined8 unaff_x29;
		//   undefined *puVar3;
		//   undefined8 in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined *in_stack_00000018;
		//
		//   if (((in_ZR) && (plVar2 = (long *)(**(code **)(param_1 + 0x228))(), plVar2 != (long *)0x0)) &&
		//      (*plVar2 == *(long *)PTR_DAT_014342f8)) {
		//     register0x00000008 = (BADSPACEBASE *)&stack0x00000020;
		//     uVar1 = in_stack_00000008;
		//     unaff_x20 = in_stack_00000000;
		//     unaff_x29 = in_stack_00000010;
		//     puVar3 = in_stack_00000018;
		//   }
		//   else {
		//     uVar1 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//     func_0x009e2b00(uVar1,*(undefined8 *)PTR_DAT_014214a0,*(undefined8 *)PTR_DAT_01432a80,0);
		//     FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_0144eba0);
		//     puVar3 = &DAT_00a06a50;
		//     FUN_00557724();
		//   }
		//   *(undefined8 *)((long)register0x00000008 + -0x60) = unaff_x27;
		//   *(undefined8 *)((long)register0x00000008 + -0x50) = unaff_x26;
		//   *(undefined8 *)((long)register0x00000008 + -0x48) = unaff_x25;
		//   *(undefined8 *)((long)register0x00000008 + -0x40) = unaff_x24;
		//   *(undefined8 *)((long)register0x00000008 + -0x38) = unaff_x23;
		//   *(undefined8 *)((long)register0x00000008 + -0x30) = unaff_x22;
		//   *(undefined8 *)((long)register0x00000008 + -0x28) = unaff_x21;
		//   *(undefined8 *)((long)register0x00000008 + -0x20) = unaff_x20;
		//   *(undefined8 *)((long)register0x00000008 + -0x18) = uVar1;
		//   *(undefined8 *)((long)register0x00000008 + -0x10) = unaff_x29;
		//   *(undefined **)((long)register0x00000008 + -8) = puVar3;
		//   uVar1 = FUN_005071b4();
		//   if (*(long *)((long)register0x00000008 + -0x68) != 0) {
		//     il2cpp_raise_exception(*(long *)((long)register0x00000008 + -0x68));
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0xA06A9C
	public void SetGrassTexture(int skinId1, int skinId2) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] StadiumController$$SetGrassTexture @ 0xA06A9C
		// // void StadiumController__SetGrassTexture (StadiumController_o* __this, int32_t skinId1, int32_t skinId2, const MethodInfo* method);
		//
		// undefined8 FUN_00a06a9c(undefined8 param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long *plVar3;
		//
		//   FUN_00940b60(param_1,0);
		//   FUN_0051e99c(param_1,0,*(undefined8 *)PTR_DAT_01456318);
		//   FUN_00557724();
		//   if ((bRam00000000014f0e93 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145c038);
		//     bRam00000000014f0e93 = 1;
		//   }
		//   uVar1 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//   FUN_00940b60(uVar1,0);
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_0142dc90);
		//   lVar2 = FUN_00557724();
		//   if ((*(char *)(lVar2 + 0x35) == '\0') && (*(int *)(lVar2 + 0x30) == 0)) {
		//     plVar3 = *(long **)(lVar2 + 0x28);
		//     if (plVar3 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//                     /* WARNING: Could not recover jumptable at 0x00a06b74. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     uVar1 = (**(code **)(*plVar3 + 0x198))(plVar3,*(undefined8 *)(*plVar3 + 0x1a0));
		//     return uVar1;
		//   }
		//   return 0;
		// }
	}

	// RVA: 0xA06CF8
	public void SetAdvPanelTexture(int panelId, string textureFile) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] StadiumController$$SetAdvPanelTexture @ 0xA06CF8
		// // void StadiumController__SetAdvPanelTexture (StadiumController_o* __this, int32_t panelId, System_String_o* textureFile, const MethodInfo* method);
		//
		// ulong FUN_00a06cf8(ulong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                   ulong param_5)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   undefined8 *puVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   long *plVar9;
		//   ulong uVar10;
		//   long lVar11;
		//   long lVar12;
		//   int *piVar13;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long lVar14;
		//   long lVar15;
		//   long lVar16;
		//   undefined1 auVar17 [16];
		//
		//   uVar10 = *param_1;
		//   FUN_0051e99c(param_2,0,uVar10);
		//   auVar17 = FUN_00557724();
		//   plVar9 = auVar17._8_8_;
		//   lVar11 = auVar17._0_8_;
		//   lVar14 = *(long *)(lVar11 + 0x68);
		//   param_5 = param_5 & 0xffffffff;
		//   uVar10 = uVar10 & 0xffffffff;
		//   if (lVar14 == 0) {
		//     plVar1 = *(long **)(lVar11 + 0x20);
		//     puVar6 = *(undefined8 **)(lVar11 + 0x28);
		//     UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar11 + 0x10);
		//     if (*(short *)(puVar6 + 9) == -1) {
		//       FUN_005011d8(puVar6);
		//     }
		//     uVar7 = FUN_00536414(puVar6);
		//     if ((uVar7 & 1) == 0) {
		//       if (*(char *)((long)puVar6 + 0x4a) == '\x03') goto code_r0x00a07300;
		// code_r0x00a07208:
		//                     /* WARNING: Could not recover jumptable at 0x00a07224. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       uVar10 = (*UNRECOVERED_JUMPTABLE_00)(plVar1,plVar9,uVar10,param_5,puVar6);
		//       return uVar10;
		//     }
		//     if (*(char *)((long)puVar6 + 0x4a) == '\x03') {
		//       if (((*(short *)(puVar6 + 9) == -1) ||
		//           ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//          (*(long *)(lVar11 + 0x18) == 0)) goto code_r0x00a07208;
		//       if (plVar1 == (long *)0x0) goto code_r0x00a07300;
		//       if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//         uVar7 = FUN_00536400(puVar6);
		//         FUN_0053647c(puVar6);
		//         uVar8 = FUN_004e9ad8();
		//         if ((uVar7 & 1) == 0) {
		//           uVar2 = *(ushort *)(puVar6 + 9);
		//           if ((uVar8 & 1) == 0) {
		//             lVar11 = *plVar1 + (ulong)uVar2 * 0x10;
		//             UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar11 + 0x128);
		//             puVar6 = *(undefined8 **)(lVar11 + 0x130);
		//           }
		//           else {
		//             lVar11 = FUN_0053647c(puVar6);
		//             lVar14 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar14 + 0x11e) != 0) {
		//               uVar7 = 0;
		//               piVar13 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar13 + -2) == lVar11) {
		//                   puVar6 = (undefined8 *)(lVar14 + (ulong)(*piVar13 + (uint)uVar2) * 0x10 + 0x128);
		//                   goto code_r0x00a074c8;
		//                 }
		//                 uVar7 = uVar7 + 1;
		//                 piVar13 = piVar13 + 4;
		//               } while (uVar7 < *(ushort *)(lVar14 + 0x11e));
		//             }
		//             puVar6 = (undefined8 *)FUN_004ebb78(plVar1,lVar11,(ulong)uVar2);
		// code_r0x00a074c8:
		//             UNRECOVERED_JUMPTABLE_00 = (code *)*puVar6;
		//             puVar6 = (undefined8 *)puVar6[1];
		//           }
		//         }
		//         else {
		//           if ((uVar8 & 1) == 0) {
		//             uVar5 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(puVar6 + 9) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar11 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//               uVar7 = 0;
		//               piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar13 + -2) == puVar6[3]) {
		//                   lVar11 = lVar11 + (ulong)(*piVar13 + (uint)*(ushort *)(puVar6 + 9)) * 0x10 + 0x128
		//                   ;
		//                   goto code_r0x00a0748c;
		//                 }
		//                 uVar7 = uVar7 + 1;
		//                 piVar13 = piVar13 + 4;
		//               } while (uVar7 < *(ushort *)(lVar11 + 0x11e));
		//             }
		//             lVar11 = FUN_004ebb78(plVar1);
		// code_r0x00a0748c:
		//             uVar5 = *(undefined8 *)(lVar11 + 8);
		//           }
		//           puVar6 = (undefined8 *)FUN_00501104(uVar5,puVar6);
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar6;
		//         }
		//         goto code_r0x00a07208;
		//       }
		//     }
		//     else {
		//       if ((*(short *)(puVar6 + 9) == -1) ||
		//          (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//           (*(long *)(lVar11 + 0x18) == 0)))) {
		// code_r0x00a07300:
		//                     /* WARNING: Could not recover jumptable at 0x00a0731c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//         uVar10 = (*UNRECOVERED_JUMPTABLE_00)(plVar9,uVar10,param_5,puVar6);
		//         return uVar10;
		//       }
		//       if ((plVar1 == (long *)0x0) || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) {
		//         uVar7 = FUN_00536400(puVar6);
		//         FUN_0053647c(puVar6);
		//         uVar8 = FUN_004e9ad8();
		//         if ((uVar7 & 1) == 0) {
		//           uVar2 = *(ushort *)(puVar6 + 9);
		//           if ((uVar8 & 1) == 0) {
		//             lVar11 = *plVar9 + (ulong)uVar2 * 0x10;
		//             UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar11 + 0x128);
		//             puVar6 = *(undefined8 **)(lVar11 + 0x130);
		//           }
		//           else {
		//             lVar11 = FUN_0053647c(puVar6);
		//             lVar14 = *plVar9;
		//             if ((ulong)*(ushort *)(lVar14 + 0x11e) != 0) {
		//               uVar7 = 0;
		//               piVar13 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar13 + -2) == lVar11) {
		//                   puVar6 = (undefined8 *)(lVar14 + (ulong)(*piVar13 + (uint)uVar2) * 0x10 + 0x128);
		//                   goto code_r0x00a07468;
		//                 }
		//                 uVar7 = uVar7 + 1;
		//                 piVar13 = piVar13 + 4;
		//               } while (uVar7 < *(ushort *)(lVar14 + 0x11e));
		//             }
		//             puVar6 = (undefined8 *)FUN_004ebb78(plVar9,lVar11,(ulong)uVar2);
		// code_r0x00a07468:
		//             UNRECOVERED_JUMPTABLE_00 = (code *)*puVar6;
		//             puVar6 = (undefined8 *)puVar6[1];
		//           }
		//         }
		//         else {
		//           if ((uVar8 & 1) == 0) {
		//             uVar5 = *(undefined8 *)(*plVar9 + (ulong)*(ushort *)(puVar6 + 9) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar11 = *plVar9;
		//             if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//               uVar7 = 0;
		//               piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar13 + -2) == puVar6[3]) {
		//                   lVar11 = lVar11 + (ulong)(*piVar13 + (uint)*(ushort *)(puVar6 + 9)) * 0x10 + 0x128
		//                   ;
		//                   goto code_r0x00a07430;
		//                 }
		//                 uVar7 = uVar7 + 1;
		//                 piVar13 = piVar13 + 4;
		//               } while (uVar7 < *(ushort *)(lVar11 + 0x11e));
		//             }
		//             lVar11 = FUN_004ebb78(plVar9);
		// code_r0x00a07430:
		//             uVar5 = *(undefined8 *)(lVar11 + 8);
		//           }
		//           puVar6 = (undefined8 *)FUN_00501104(uVar5,puVar6);
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar6;
		//         }
		//         goto code_r0x00a07300;
		//       }
		//     }
		//   }
		//   else {
		//     lVar15 = *(long *)(lVar14 + 0x18);
		//     if (lVar15 != 0) {
		//       uVar3 = 0;
		//       lVar16 = 0;
		//       do {
		//         lVar12 = *(long *)(lVar14 + lVar16 * 8 + 0x20);
		//         plVar1 = *(long **)(lVar12 + 0x20);
		//         lVar4 = *(long *)(lVar12 + 0x28);
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar12 + 0x10);
		//         if (*(short *)(lVar4 + 0x48) == -1) {
		//           FUN_005011d8(lVar4);
		//         }
		//         uVar7 = FUN_00536414(lVar4);
		//         if ((uVar7 & 1) == 0) {
		//           if (*(char *)(lVar4 + 0x4a) != '\x03') {
		// code_r0x00a07104:
		//             uVar3 = (*UNRECOVERED_JUMPTABLE_00)(plVar1,plVar9,uVar10,param_5,lVar4);
		//             goto code_r0x00a071d8;
		//           }
		// code_r0x00a071c0:
		//           uVar3 = (*UNRECOVERED_JUMPTABLE_00)(plVar9,uVar10,param_5,lVar4);
		//         }
		//         else if (*(char *)(lVar4 + 0x4a) == '\x03') {
		//           if (((*(short *)(lVar4 + 0x48) == -1) ||
		//               ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//              (*(long *)(lVar11 + 0x18) == 0)) goto code_r0x00a07104;
		//           if (plVar1 == (long *)0x0) goto code_r0x00a071c0;
		//           if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//             uVar7 = FUN_00536400(lVar4);
		//             FUN_0053647c(lVar4);
		//             uVar8 = FUN_004e9ad8();
		//             if ((uVar7 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar4 + 0x48);
		//               if ((uVar8 & 1) != 0) {
		//                 lVar4 = FUN_0053647c(lVar4);
		//                 lVar12 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar12 + 0x11e) != 0) {
		//                   uVar7 = 0;
		//                   piVar13 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar13 + -2) == lVar4) {
		//                       puVar6 = (undefined8 *)
		//                                (lVar12 + (ulong)(*piVar13 + (uint)uVar2) * 0x10 + 0x128);
		//                       goto code_r0x00a07000;
		//                     }
		//                     uVar7 = uVar7 + 1;
		//                     piVar13 = piVar13 + 4;
		//                   } while (uVar7 < *(ushort *)(lVar12 + 0x11e));
		//                 }
		//                 puVar6 = (undefined8 *)FUN_004ebb78(plVar1,lVar4,(ulong)uVar2);
		// code_r0x00a07000:
		//                 uVar3 = (*(code *)*puVar6)(plVar1,plVar9,uVar10,param_5,puVar6[1]);
		//                 goto code_r0x00a071d8;
		//               }
		//               lVar4 = *plVar1 + (ulong)uVar2 * 0x10;
		//               UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar4 + 0x128);
		//               puVar6 = *(undefined8 **)(lVar4 + 0x130);
		//             }
		//             else {
		//               if ((uVar8 & 1) == 0) {
		//                 uVar5 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar4 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar12 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar12 + 0x11e) != 0) {
		//                   uVar7 = 0;
		//                   piVar13 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar13 + -2) == *(long *)(lVar4 + 0x18)) {
		//                       lVar12 = lVar12 + (ulong)(*piVar13 + (uint)*(ushort *)(lVar4 + 0x48)) * 0x10 +
		//                                0x128;
		//                       goto code_r0x00a06fc0;
		//                     }
		//                     uVar7 = uVar7 + 1;
		//                     piVar13 = piVar13 + 4;
		//                   } while (uVar7 < *(ushort *)(lVar12 + 0x11e));
		//                 }
		//                 lVar12 = FUN_004ebb78(plVar1);
		// code_r0x00a06fc0:
		//                 uVar5 = *(undefined8 *)(lVar12 + 8);
		//               }
		//               puVar6 = (undefined8 *)FUN_00501104(uVar5,lVar4);
		//               UNRECOVERED_JUMPTABLE_00 = (code *)*puVar6;
		//             }
		//             uVar3 = (*UNRECOVERED_JUMPTABLE_00)(plVar1,plVar9,uVar10,param_5,puVar6);
		//           }
		//         }
		//         else {
		//           if ((*(short *)(lVar4 + 0x48) == -1) ||
		//              (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//               (*(long *)(lVar11 + 0x18) == 0)))) goto code_r0x00a071c0;
		//           if ((plVar1 == (long *)0x0) || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) {
		//             uVar7 = FUN_00536400(lVar4);
		//             FUN_0053647c(lVar4);
		//             uVar8 = FUN_004e9ad8();
		//             if ((uVar7 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar4 + 0x48);
		//               if ((uVar8 & 1) != 0) {
		//                 lVar4 = FUN_0053647c(lVar4);
		//                 lVar12 = *plVar9;
		//                 if ((ulong)*(ushort *)(lVar12 + 0x11e) != 0) {
		//                   uVar7 = 0;
		//                   piVar13 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar13 + -2) == lVar4) {
		//                       puVar6 = (undefined8 *)
		//                                (lVar12 + (ulong)(*piVar13 + (uint)uVar2) * 0x10 + 0x128);
		//                       goto code_r0x00a06f98;
		//                     }
		//                     uVar7 = uVar7 + 1;
		//                     piVar13 = piVar13 + 4;
		//                   } while (uVar7 < *(ushort *)(lVar12 + 0x11e));
		//                 }
		//                 puVar6 = (undefined8 *)FUN_004ebb78(plVar9,lVar4,(ulong)uVar2);
		// code_r0x00a06f98:
		//                 uVar3 = (*(code *)*puVar6)(plVar9,uVar10,param_5,puVar6[1]);
		//                 goto code_r0x00a071d8;
		//               }
		//               lVar4 = *plVar9 + (ulong)uVar2 * 0x10;
		//               UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar4 + 0x128);
		//               puVar6 = *(undefined8 **)(lVar4 + 0x130);
		//             }
		//             else {
		//               if ((uVar8 & 1) == 0) {
		//                 uVar5 = *(undefined8 *)(*plVar9 + (ulong)*(ushort *)(lVar4 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar12 = *plVar9;
		//                 if ((ulong)*(ushort *)(lVar12 + 0x11e) != 0) {
		//                   uVar7 = 0;
		//                   piVar13 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar13 + -2) == *(long *)(lVar4 + 0x18)) {
		//                       lVar12 = lVar12 + (ulong)(*piVar13 + (uint)*(ushort *)(lVar4 + 0x48)) * 0x10 +
		//                                0x128;
		//                       goto code_r0x00a06f5c;
		//                     }
		//                     uVar7 = uVar7 + 1;
		//                     piVar13 = piVar13 + 4;
		//                   } while (uVar7 < *(ushort *)(lVar12 + 0x11e));
		//                 }
		//                 lVar12 = FUN_004ebb78(plVar9);
		// code_r0x00a06f5c:
		//                 uVar5 = *(undefined8 *)(lVar12 + 8);
		//               }
		//               puVar6 = (undefined8 *)FUN_00501104(uVar5,lVar4);
		//               UNRECOVERED_JUMPTABLE_00 = (code *)*puVar6;
		//             }
		//             uVar3 = (*UNRECOVERED_JUMPTABLE_00)(plVar9,uVar10,param_5,puVar6);
		//           }
		//         }
		// code_r0x00a071d8:
		//         lVar16 = lVar16 + 1;
		//       } while (lVar16 != lVar15);
		//       goto code_r0x00a072c8;
		//     }
		//   }
		//   uVar3 = 0;
		// code_r0x00a072c8:
		//   return (ulong)uVar3;
		// }
	}

	// RVA: 0xA06E34
	public void StartConfetti() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] StadiumController$$StartConfetti @ 0xA06E34
		// // void StadiumController__StartConfetti (StadiumController_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_00a06e34(ulong param_1)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   undefined4 uVar3;
		//   long lVar4;
		//   undefined8 *puVar5;
		//   undefined8 uVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   ulong uVar9;
		//   int *piVar10;
		//   long *unaff_x21;
		//   code *pcVar11;
		//   long unaff_x23;
		//   uint unaff_w24;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000008;
		//
		//   do {
		//     if ((param_1 & 1) == 0) {
		//       pcVar11 = *(code **)(*unaff_x21 + (ulong)unaff_w24 * 0x10 + 0x128);
		//       goto code_r0x00a06f80;
		//     }
		//     lVar4 = FUN_0053647c(unaff_x23);
		//     lVar8 = *unaff_x21;
		//     if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//       uVar9 = 0;
		//       piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar10 + -2) == lVar4) {
		//           puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar10 + unaff_w24) * 0x10 + 0x128);
		//           goto code_r0x00a06f98;
		//         }
		//         uVar9 = uVar9 + 1;
		//         piVar10 = piVar10 + 4;
		//       } while (uVar9 < *(ushort *)(lVar8 + 0x11e));
		//     }
		//     puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a06f98:
		//     uVar3 = (*(code *)*puVar5)();
		// code_r0x00a071d8:
		//     while( true ) {
		//       unaff_x28 = unaff_x28 + 1;
		//       if (unaff_x28 == unaff_x27) {
		//         return uVar3;
		//       }
		//       lVar4 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//       plVar1 = *(long **)(lVar4 + 0x20);
		//       unaff_x23 = *(long *)(lVar4 + 0x28);
		//       pcVar11 = *(code **)(lVar4 + 0x10);
		//       if (*(short *)(unaff_x23 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x23);
		//       }
		//       uVar9 = FUN_00536414(unaff_x23);
		//       if ((uVar9 & 1) != 0) break;
		//       if (*(char *)(unaff_x23 + 0x4a) == '\x03') goto code_r0x00a071c0;
		// code_r0x00a07104:
		//       uVar3 = (*pcVar11)(plVar1);
		//     }
		//     if (*(char *)(unaff_x23 + 0x4a) == '\x03') {
		//       if ((*(short *)(unaff_x23 + 0x48) == -1) ||
		//          (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//           (*(long *)(in_stack_00000008 + 0x18) == 0)))) goto code_r0x00a07104;
		//       if (plVar1 != (long *)0x0) {
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//           uVar9 = FUN_00536400(unaff_x23);
		//           FUN_0053647c(unaff_x23);
		//           uVar7 = FUN_004e9ad8();
		//           if ((uVar9 & 1) == 0) {
		//             uVar2 = *(ushort *)(unaff_x23 + 0x48);
		//             if ((uVar7 & 1) != 0) {
		//               lVar4 = FUN_0053647c(unaff_x23);
		//               lVar8 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                 uVar9 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == lVar4) {
		//                     puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//                     goto code_r0x00a07000;
		//                   }
		//                   uVar9 = uVar9 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar9 < *(ushort *)(lVar8 + 0x11e));
		//               }
		//               puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar4,(ulong)uVar2);
		// code_r0x00a07000:
		//               uVar3 = (*(code *)*puVar5)(plVar1);
		//               goto code_r0x00a071d8;
		//             }
		//             pcVar11 = *(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar7 & 1) == 0) {
		//               uVar6 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130)
		//               ;
		//             }
		//             else {
		//               lVar4 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//                 uVar9 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//                     lVar4 = lVar4 + (ulong)(*piVar10 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto code_r0x00a06fc0;
		//                   }
		//                   uVar9 = uVar9 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar9 < *(ushort *)(lVar4 + 0x11e));
		//               }
		//               lVar4 = FUN_004ebb78(plVar1);
		// code_r0x00a06fc0:
		//               uVar6 = *(undefined8 *)(lVar4 + 8);
		//             }
		//             puVar5 = (undefined8 *)FUN_00501104(uVar6,unaff_x23);
		//             pcVar11 = (code *)*puVar5;
		//           }
		//           uVar3 = (*pcVar11)(plVar1);
		//         }
		//         goto code_r0x00a071d8;
		//       }
		// code_r0x00a071c0:
		//       uVar3 = (*pcVar11)();
		//       goto code_r0x00a071d8;
		//     }
		//     if (((*(short *)(unaff_x23 + 0x48) == -1) ||
		//         ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//        (*(long *)(in_stack_00000008 + 0x18) == 0)) goto code_r0x00a071c0;
		//     if ((plVar1 != (long *)0x0) && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) goto code_r0x00a071d8;
		//     uVar9 = FUN_00536400(unaff_x23);
		//     FUN_0053647c(unaff_x23);
		//     param_1 = FUN_004e9ad8();
		//     if ((uVar9 & 1) != 0) {
		//       if ((param_1 & 1) == 0) {
		//         uVar6 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar4 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//           uVar9 = 0;
		//           piVar10 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar10 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//               lVar4 = lVar4 + (ulong)(*piVar10 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 + 0x128
		//               ;
		//               goto code_r0x00a06f5c;
		//             }
		//             uVar9 = uVar9 + 1;
		//             piVar10 = piVar10 + 4;
		//           } while (uVar9 < *(ushort *)(lVar4 + 0x11e));
		//         }
		//         lVar4 = FUN_004ebb78();
		// code_r0x00a06f5c:
		//         uVar6 = *(undefined8 *)(lVar4 + 8);
		//       }
		//       puVar5 = (undefined8 *)FUN_00501104(uVar6,unaff_x23);
		//       pcVar11 = (code *)*puVar5;
		// code_r0x00a06f80:
		//       uVar3 = (*pcVar11)();
		//       goto code_r0x00a071d8;
		//     }
		//     unaff_w24 = (uint)*(ushort *)(unaff_x23 + 0x48);
		//   } while( true );
		// }
	}

	// RVA: 0xA06FB8
	public void DestroyConfetti() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] StadiumController$$DestroyConfetti @ 0xA06FB8
		// // void StadiumController__DestroyConfetti (StadiumController_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_00a06fb8(long param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined4 uVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   uint in_w9;
		//   long lVar8;
		//   code *pcVar9;
		//   int *piVar10;
		//   long *unaff_x21;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000008;
		//
		// code_r0x00a06fb8:
		//   lVar7 = param_1 + (ulong)in_w9 * 0x10 + 0x128;
		// code_r0x00a06fc0:
		//   uVar3 = *(undefined8 *)(lVar7 + 8);
		// code_r0x00a06fc4:
		//   puVar4 = (undefined8 *)FUN_00501104(uVar3,unaff_x23);
		//   pcVar9 = (code *)*puVar4;
		//   do {
		//     uVar2 = (*pcVar9)(unaff_x24);
		// code_r0x00a071d8:
		//     while( true ) {
		//       unaff_x28 = unaff_x28 + 1;
		//       if (unaff_x28 == unaff_x27) {
		//         return uVar2;
		//       }
		//       lVar7 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//       unaff_x24 = *(long **)(lVar7 + 0x20);
		//       unaff_x23 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(unaff_x23 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x23);
		//       }
		//       uVar5 = FUN_00536414(unaff_x23);
		//       if ((uVar5 & 1) != 0) break;
		//       if (*(char *)(unaff_x23 + 0x4a) == '\x03') goto code_r0x00a071c0;
		// code_r0x00a07104:
		//       uVar2 = (*pcVar9)(unaff_x24);
		//     }
		//     if (*(char *)(unaff_x23 + 0x4a) != '\x03') {
		//       if (((*(short *)(unaff_x23 + 0x48) != -1) &&
		//           ((unaff_x24 == (long *)0x0 || ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0)))) &&
		//          (*(long *)(in_stack_00000008 + 0x18) != 0)) {
		//         if ((unaff_x24 == (long *)0x0) || ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0)) {
		//           uVar5 = FUN_00536400(unaff_x23);
		//           FUN_0053647c(unaff_x23);
		//           uVar6 = FUN_004e9ad8();
		//           if ((uVar5 & 1) == 0) {
		//             uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//             if ((uVar6 & 1) != 0) {
		//               lVar7 = FUN_0053647c(unaff_x23);
		//               lVar8 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                 uVar5 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == lVar7) {
		//                     puVar4 = (undefined8 *)(lVar8 + (ulong)(*piVar10 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto code_r0x00a06f98;
		//                   }
		//                   uVar5 = uVar5 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar5 < *(ushort *)(lVar8 + 0x11e));
		//               }
		//               puVar4 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a06f98:
		//               uVar2 = (*(code *)*puVar4)();
		//               goto code_r0x00a071d8;
		//             }
		//             pcVar9 = *(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar6 & 1) == 0) {
		//               uVar3 = *(undefined8 *)
		//                        (*unaff_x21 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar7 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar5 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//                     lVar7 = lVar7 + (ulong)(*piVar10 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto code_r0x00a06f5c;
		//                   }
		//                   uVar5 = uVar5 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               lVar7 = FUN_004ebb78();
		// code_r0x00a06f5c:
		//               uVar3 = *(undefined8 *)(lVar7 + 8);
		//             }
		//             puVar4 = (undefined8 *)FUN_00501104(uVar3,unaff_x23);
		//             pcVar9 = (code *)*puVar4;
		//           }
		//           uVar2 = (*pcVar9)();
		//         }
		//         goto code_r0x00a071d8;
		//       }
		// code_r0x00a071c0:
		//       uVar2 = (*pcVar9)();
		//       goto code_r0x00a071d8;
		//     }
		//     if ((*(short *)(unaff_x23 + 0x48) == -1) ||
		//        (((unaff_x24 != (long *)0x0 && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)) ||
		//         (*(long *)(in_stack_00000008 + 0x18) == 0)))) goto code_r0x00a07104;
		//     if (unaff_x24 == (long *)0x0) goto code_r0x00a071c0;
		//     if ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0) goto code_r0x00a071d8;
		//     uVar5 = FUN_00536400(unaff_x23);
		//     FUN_0053647c(unaff_x23);
		//     uVar6 = FUN_004e9ad8();
		//     if ((uVar5 & 1) != 0) {
		//       if ((uVar6 & 1) == 0) {
		//         uVar3 = *(undefined8 *)(*unaff_x24 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//         goto code_r0x00a06fc4;
		//       }
		//       param_1 = *unaff_x24;
		//       if ((ulong)*(ushort *)(param_1 + 0x11e) == 0) goto code_r0x00a070f0;
		//       uVar5 = 0;
		//       piVar10 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//       break;
		//     }
		//     uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//     if ((uVar6 & 1) != 0) {
		//       lVar7 = FUN_0053647c(unaff_x23);
		//       lVar8 = *unaff_x24;
		//       if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar10 + -2) == lVar7) {
		//             puVar4 = (undefined8 *)(lVar8 + (ulong)(*piVar10 + (uint)uVar1) * 0x10 + 0x128);
		//             goto code_r0x00a07000;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar10 = piVar10 + 4;
		//         } while (uVar5 < *(ushort *)(lVar8 + 0x11e));
		//       }
		//       puVar4 = (undefined8 *)FUN_004ebb78(unaff_x24,lVar7,(ulong)uVar1);
		// code_r0x00a07000:
		//       uVar2 = (*(code *)*puVar4)(unaff_x24);
		//       goto code_r0x00a071d8;
		//     }
		//     pcVar9 = *(code **)(*unaff_x24 + (ulong)uVar1 * 0x10 + 0x128);
		//   } while( true );
		//   while( true ) {
		//     uVar5 = uVar5 + 1;
		//     piVar10 = piVar10 + 4;
		//     if (*(ushort *)(param_1 + 0x11e) <= uVar5) break;
		//     if (*(long *)(piVar10 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//       in_w9 = *piVar10 + (uint)*(ushort *)(unaff_x23 + 0x48);
		//       goto code_r0x00a06fb8;
		//     }
		//   }
		// code_r0x00a070f0:
		//   lVar7 = FUN_004ebb78(unaff_x24);
		//   goto code_r0x00a06fc0;
		// }
	}

	// RVA: 0xA070C0
	public void PlayBGSound() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] StadiumController$$PlayBGSound @ 0xA070C0
		// // void StadiumController__PlayBGSound (StadiumController_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_00a070c0(long param_1,undefined8 param_2,long param_3,uint param_4)
		//
		// {
		//   ushort uVar1;
		//   undefined4 uVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   code *pcVar8;
		//   ulong uVar9;
		//   int *piVar10;
		//   long *unaff_x21;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000008;
		//
		// code_r0x00a070c0:
		//   if ((ulong)*(ushort *)(param_1 + 0x11e) != 0) {
		//     uVar9 = 0;
		//     piVar10 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar10 + -2) == param_3) {
		//         lVar6 = param_1 + (ulong)(*piVar10 + param_4) * 0x10 + 0x128;
		//         goto code_r0x00a06fc0;
		//       }
		//       uVar9 = uVar9 + 1;
		//       piVar10 = piVar10 + 4;
		//     } while (uVar9 < *(ushort *)(param_1 + 0x11e));
		//   }
		//   lVar6 = FUN_004ebb78(unaff_x24);
		// code_r0x00a06fc0:
		//   uVar3 = *(undefined8 *)(lVar6 + 8);
		// code_r0x00a06fc4:
		//   puVar4 = (undefined8 *)FUN_00501104(uVar3,unaff_x23);
		//   pcVar8 = (code *)*puVar4;
		//   do {
		//     uVar2 = (*pcVar8)(unaff_x24);
		// code_r0x00a071d8:
		//     while( true ) {
		//       unaff_x28 = unaff_x28 + 1;
		//       if (unaff_x28 == unaff_x27) {
		//         return uVar2;
		//       }
		//       lVar6 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//       unaff_x24 = *(long **)(lVar6 + 0x20);
		//       unaff_x23 = *(long *)(lVar6 + 0x28);
		//       pcVar8 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(unaff_x23 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x23);
		//       }
		//       uVar9 = FUN_00536414(unaff_x23);
		//       if ((uVar9 & 1) != 0) break;
		//       if (*(char *)(unaff_x23 + 0x4a) == '\x03') goto code_r0x00a071c0;
		// code_r0x00a07104:
		//       uVar2 = (*pcVar8)(unaff_x24);
		//     }
		//     if (*(char *)(unaff_x23 + 0x4a) != '\x03') {
		//       if (((*(short *)(unaff_x23 + 0x48) != -1) &&
		//           ((unaff_x24 == (long *)0x0 || ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0)))) &&
		//          (*(long *)(in_stack_00000008 + 0x18) != 0)) {
		//         if ((unaff_x24 == (long *)0x0) || ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0)) {
		//           uVar9 = FUN_00536400(unaff_x23);
		//           FUN_0053647c(unaff_x23);
		//           uVar5 = FUN_004e9ad8();
		//           if ((uVar9 & 1) == 0) {
		//             uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//             if ((uVar5 & 1) != 0) {
		//               lVar6 = FUN_0053647c(unaff_x23);
		//               lVar7 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar9 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == lVar6) {
		//                     puVar4 = (undefined8 *)(lVar7 + (ulong)(*piVar10 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto code_r0x00a06f98;
		//                   }
		//                   uVar9 = uVar9 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar9 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               puVar4 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a06f98:
		//               uVar2 = (*(code *)*puVar4)();
		//               goto code_r0x00a071d8;
		//             }
		//             pcVar8 = *(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar5 & 1) == 0) {
		//               uVar3 = *(undefined8 *)
		//                        (*unaff_x21 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar6 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//                 uVar9 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//                     lVar6 = lVar6 + (ulong)(*piVar10 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto code_r0x00a06f5c;
		//                   }
		//                   uVar9 = uVar9 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar9 < *(ushort *)(lVar6 + 0x11e));
		//               }
		//               lVar6 = FUN_004ebb78();
		// code_r0x00a06f5c:
		//               uVar3 = *(undefined8 *)(lVar6 + 8);
		//             }
		//             puVar4 = (undefined8 *)FUN_00501104(uVar3,unaff_x23);
		//             pcVar8 = (code *)*puVar4;
		//           }
		//           uVar2 = (*pcVar8)();
		//         }
		//         goto code_r0x00a071d8;
		//       }
		// code_r0x00a071c0:
		//       uVar2 = (*pcVar8)();
		//       goto code_r0x00a071d8;
		//     }
		//     if ((*(short *)(unaff_x23 + 0x48) == -1) ||
		//        (((unaff_x24 != (long *)0x0 && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)) ||
		//         (*(long *)(in_stack_00000008 + 0x18) == 0)))) goto code_r0x00a07104;
		//     if (unaff_x24 == (long *)0x0) goto code_r0x00a071c0;
		//     if ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0) goto code_r0x00a071d8;
		//     uVar9 = FUN_00536400(unaff_x23);
		//     FUN_0053647c(unaff_x23);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar9 & 1) != 0) {
		//       if ((uVar5 & 1) == 0) {
		//         uVar3 = *(undefined8 *)(*unaff_x24 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//         goto code_r0x00a06fc4;
		//       }
		//       param_1 = *unaff_x24;
		//       param_3 = *(long *)(unaff_x23 + 0x18);
		//       param_4 = (uint)*(ushort *)(unaff_x23 + 0x48);
		//       goto code_r0x00a070c0;
		//     }
		//     uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//     if ((uVar5 & 1) != 0) {
		//       lVar6 = FUN_0053647c(unaff_x23);
		//       lVar7 = *unaff_x24;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//         uVar9 = 0;
		//         piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar10 + -2) == lVar6) {
		//             puVar4 = (undefined8 *)(lVar7 + (ulong)(*piVar10 + (uint)uVar1) * 0x10 + 0x128);
		//             goto code_r0x00a07000;
		//           }
		//           uVar9 = uVar9 + 1;
		//           piVar10 = piVar10 + 4;
		//         } while (uVar9 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       puVar4 = (undefined8 *)FUN_004ebb78(unaff_x24,lVar6,(ulong)uVar1);
		// code_r0x00a07000:
		//       uVar2 = (*(code *)*puVar4)(unaff_x24);
		//       goto code_r0x00a071d8;
		//     }
		//     pcVar8 = *(code **)(*unaff_x24 + (ulong)uVar1 * 0x10 + 0x128);
		//   } while( true );
		// }
	}

	// RVA: 0xA07184
	public void PlayEndSound() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] StadiumController$$PlayEndSound @ 0xA07184
		// // void StadiumController__PlayEndSound (StadiumController_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_00a07184(long param_1,undefined8 param_2,long param_3,uint param_4)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   undefined4 uVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long lVar8;
		//   code *pcVar9;
		//   ulong uVar10;
		//   int *piVar11;
		//   long *unaff_x21;
		//   long unaff_x23;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000008;
		//
		// code_r0x00a07184:
		//   if ((ulong)*(ushort *)(param_1 + 0x11e) != 0) {
		//     uVar10 = 0;
		//     piVar11 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar11 + -2) == param_3) {
		//         lVar7 = param_1 + (ulong)(*piVar11 + param_4) * 0x10 + 0x128;
		//         goto code_r0x00a06f5c;
		//       }
		//       uVar10 = uVar10 + 1;
		//       piVar11 = piVar11 + 4;
		//     } while (uVar10 < *(ushort *)(param_1 + 0x11e));
		//   }
		//   lVar7 = FUN_004ebb78();
		// code_r0x00a06f5c:
		//   uVar4 = *(undefined8 *)(lVar7 + 8);
		// code_r0x00a06f60:
		//   puVar5 = (undefined8 *)FUN_00501104(uVar4,unaff_x23);
		//   pcVar9 = (code *)*puVar5;
		//   do {
		//     uVar3 = (*pcVar9)();
		// code_r0x00a071d8:
		//     while( true ) {
		//       unaff_x28 = unaff_x28 + 1;
		//       if (unaff_x28 == unaff_x27) {
		//         return uVar3;
		//       }
		//       lVar7 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//       plVar1 = *(long **)(lVar7 + 0x20);
		//       unaff_x23 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(unaff_x23 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x23);
		//       }
		//       uVar10 = FUN_00536414(unaff_x23);
		//       if ((uVar10 & 1) != 0) break;
		//       if (*(char *)(unaff_x23 + 0x4a) == '\x03') goto code_r0x00a071c0;
		// code_r0x00a07104:
		//       uVar3 = (*pcVar9)(plVar1);
		//     }
		//     if (*(char *)(unaff_x23 + 0x4a) == '\x03') {
		//       if ((*(short *)(unaff_x23 + 0x48) == -1) ||
		//          (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//           (*(long *)(in_stack_00000008 + 0x18) == 0)))) goto code_r0x00a07104;
		//       if (plVar1 != (long *)0x0) {
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//           uVar10 = FUN_00536400(unaff_x23);
		//           FUN_0053647c(unaff_x23);
		//           uVar6 = FUN_004e9ad8();
		//           if ((uVar10 & 1) == 0) {
		//             uVar2 = *(ushort *)(unaff_x23 + 0x48);
		//             if ((uVar6 & 1) != 0) {
		//               lVar7 = FUN_0053647c(unaff_x23);
		//               lVar8 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                 uVar10 = 0;
		//                 piVar11 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar11 + -2) == lVar7) {
		//                     puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar11 + (uint)uVar2) * 0x10 + 0x128);
		//                     goto code_r0x00a07000;
		//                   }
		//                   uVar10 = uVar10 + 1;
		//                   piVar11 = piVar11 + 4;
		//                 } while (uVar10 < *(ushort *)(lVar8 + 0x11e));
		//               }
		//               puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar7,(ulong)uVar2);
		// code_r0x00a07000:
		//               uVar3 = (*(code *)*puVar5)(plVar1);
		//               goto code_r0x00a071d8;
		//             }
		//             pcVar9 = *(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar6 & 1) == 0) {
		//               uVar4 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130)
		//               ;
		//             }
		//             else {
		//               lVar7 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar10 = 0;
		//                 piVar11 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar11 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//                     lVar7 = lVar7 + (ulong)(*piVar11 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto code_r0x00a06fc0;
		//                   }
		//                   uVar10 = uVar10 + 1;
		//                   piVar11 = piVar11 + 4;
		//                 } while (uVar10 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               lVar7 = FUN_004ebb78(plVar1);
		// code_r0x00a06fc0:
		//               uVar4 = *(undefined8 *)(lVar7 + 8);
		//             }
		//             puVar5 = (undefined8 *)FUN_00501104(uVar4,unaff_x23);
		//             pcVar9 = (code *)*puVar5;
		//           }
		//           uVar3 = (*pcVar9)(plVar1);
		//         }
		//         goto code_r0x00a071d8;
		//       }
		// code_r0x00a071c0:
		//       uVar3 = (*pcVar9)();
		//       goto code_r0x00a071d8;
		//     }
		//     if (((*(short *)(unaff_x23 + 0x48) == -1) ||
		//         ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//        (*(long *)(in_stack_00000008 + 0x18) == 0)) goto code_r0x00a071c0;
		//     if ((plVar1 != (long *)0x0) && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) goto code_r0x00a071d8;
		//     uVar10 = FUN_00536400(unaff_x23);
		//     FUN_0053647c(unaff_x23);
		//     uVar6 = FUN_004e9ad8();
		//     if ((uVar10 & 1) != 0) {
		//       if ((uVar6 & 1) == 0) {
		//         uVar4 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//         goto code_r0x00a06f60;
		//       }
		//       param_1 = *unaff_x21;
		//       param_3 = *(long *)(unaff_x23 + 0x18);
		//       param_4 = (uint)*(ushort *)(unaff_x23 + 0x48);
		//       goto code_r0x00a07184;
		//     }
		//     uVar2 = *(ushort *)(unaff_x23 + 0x48);
		//     if ((uVar6 & 1) != 0) {
		//       lVar7 = FUN_0053647c(unaff_x23);
		//       lVar8 = *unaff_x21;
		//       if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//         uVar10 = 0;
		//         piVar11 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar11 + -2) == lVar7) {
		//             puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar11 + (uint)uVar2) * 0x10 + 0x128);
		//             goto code_r0x00a06f98;
		//           }
		//           uVar10 = uVar10 + 1;
		//           piVar11 = piVar11 + 4;
		//         } while (uVar10 < *(ushort *)(lVar8 + 0x11e));
		//       }
		//       puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a06f98:
		//       uVar3 = (*(code *)*puVar5)();
		//       goto code_r0x00a071d8;
		//     }
		//     pcVar9 = *(code **)(*unaff_x21 + (ulong)uVar2 * 0x10 + 0x128);
		//   } while( true );
		// }
	}

	// RVA: 0xA07248
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] StadiumController$$.ctor @ 0xA07248
		// // void StadiumController___ctor (StadiumController_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00a07248(long param_1)
		//
		// {
		//   ushort uVar1;
		//   ulong uVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long *unaff_x21;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//   if (param_1 != 0) {
		//     if ((unaff_x24 != (long *)0x0) && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)) {
		//       return 0;
		//     }
		//     uVar2 = FUN_00536400();
		//     FUN_0053647c();
		//     uVar3 = FUN_004e9ad8();
		//     if ((uVar2 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//       if ((uVar3 & 1) == 0) {
		//         UNRECOVERED_JUMPTABLE = *(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128);
		//       }
		//       else {
		//         lVar6 = FUN_0053647c();
		//         lVar7 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar2 = 0;
		//           piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar6) {
		//               puVar5 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x00a07468;
		//             }
		//             uVar2 = uVar2 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar2 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a07468:
		//         UNRECOVERED_JUMPTABLE = (code *)*puVar5;
		//       }
		//     }
		//     else {
		//       if ((uVar3 & 1) == 0) {
		//         uVar4 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar6 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar2 = 0;
		//           piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//               lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 + 0x128;
		//               goto code_r0x00a07430;
		//             }
		//             uVar2 = uVar2 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar2 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78();
		// code_r0x00a07430:
		//         uVar4 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar5 = (undefined8 *)FUN_00501104(uVar4);
		//       UNRECOVERED_JUMPTABLE = (code *)*puVar5;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00a0731c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   uVar4 = (*UNRECOVERED_JUMPTABLE)();
		//   return uVar4;
		// }
	}
}
