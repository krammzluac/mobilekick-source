// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3836 | Namespace: (global) | Type: FadeController
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class FadeController : MonoBehaviour
{
	// Fields
	private List<Renderer> _renderers; // 0x18
	private bool _active; // 0x20
	private float _alpha; // 0x24
	private float _speed; // 0x28
	private RenderMode _mode; // 0x2C

	// Methods

	// RVA: 0x729420
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] FadeController$$Awake @ 0x729420
		// // void FadeController__Awake (FadeController_o* __this, const MethodInfo* method);
		//
		// void FUN_00729420(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long lVar3;
		//
		//   FUN_0072c098();
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014495c8,0x1e);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01433510,0x1f);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0144a0d0,0x22);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0143d720,0x23);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014402b0,0x1a);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01426e40,0x1b);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0141eec8,0x16);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01422a78,0x17);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01435478,0x2c);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142fa70,0x29);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142c068,0x2a);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0144e068,0x2b);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014552a8,0x24);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014518c0,0x25);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0141f238,0);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01424500,1);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01445260,4);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142b410,5);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0143d288,0x27);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01439950,0x26);
		//   uVar1 = *(undefined8 *)PTR_DAT_0142a3f8;
		//   if ((bRam00000000014c90dd & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01423be0,0x28);
		//     bRam00000000014c90dd = 1;
		//   }
		//   lVar3 = **(long **)(*(long *)PTR_DAT_0145f218 + 0xb8);
		//   uVar1 = FUN_0070ede0(uVar1);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = *(long *)PTR_DAT_01444f38;
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0,uVar1,0x28);
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00da9eec. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)**(undefined8 **)(*(long *)(*(long *)(lVar2 + 0x18) + 0xc0) + 0x90))(lVar3,uVar1,0x28,1)
		//   ;
		//   return;
		// }
	}

	// RVA: 0x71A9E0
	public void Fade(RenderMode mode, float speed) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] FadeController$$Fade @ 0x71A9E0
		// // void FadeController__Fade (FadeController_o* __this, int32_t mode, float speed, const MethodInfo* method);
		//
		// void FUN_0071a9e0(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x729740
	private void Update() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] FadeController$$Update @ 0x729740
		// // void FadeController__Update (FadeController_o* __this, const MethodInfo* method);
		//
		// void FUN_00729740(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long lVar3;
		//
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01445260,0x2c);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014248b8,0x29);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014571c8,0x2a);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0144e218,0x2b);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014476b0,0x29);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01444ac8,0x2a);
		//   uVar1 = *(undefined8 *)PTR_DAT_0144bc58;
		//   if ((bRam00000000014c90dd & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01423be0,0x2b);
		//     bRam00000000014c90dd = 1;
		//   }
		//   lVar3 = **(long **)(*(long *)PTR_DAT_0145f218 + 0xb8);
		//   uVar1 = FUN_0070ede0(uVar1);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = *(long *)PTR_DAT_01444f38;
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0,uVar1,0x2b);
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00da9eec. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)**(undefined8 **)(*(long *)(*(long *)(lVar2 + 0x18) + 0xc0) + 0x90))(lVar3,uVar1,0x2b,1)
		//   ;
		//   return;
		// }
	}

	// RVA: 0x72964C
	private void SetAlpha(Renderer r, float value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] FadeController$$SetAlpha @ 0x72964C
		// // void FadeController__SetAlpha (FadeController_o* __this, UnityEngine_Renderer_o* r, float value, const MethodInfo* method);
		//
		// void FUN_0072964c(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long lVar3;
		//
		//   FUN_0072c098();
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0145f670,0x10);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0143d1d8,0xf);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0144cf18,0xe);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01443d98,0x20);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014410f0,0x21);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0141fef8,0x22);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014535d8,0x23);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0145f2e8,0x1c);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01425580,0x1d);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01434e50,0x27);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01424be8,0x26);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142a3f8,0x28);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01445260,0x2c);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014248b8,0x29);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014571c8,0x2a);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0144e218,0x2b);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014476b0,0x29);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01444ac8,0x2a);
		//   uVar1 = *(undefined8 *)PTR_DAT_0144bc58;
		//   if ((bRam00000000014c90dd & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01423be0,0x2b);
		//     bRam00000000014c90dd = 1;
		//   }
		//   lVar3 = **(long **)(*(long *)PTR_DAT_0145f218 + 0xb8);
		//   uVar1 = FUN_0070ede0(uVar1);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = *(long *)PTR_DAT_01444f38;
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0,uVar1,0x2b);
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00da9eec. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)**(undefined8 **)(*(long *)(*(long *)(lVar2 + 0x18) + 0xc0) + 0x90))(lVar3,uVar1,0x2b,1)
		//   ;
		//   return;
		// }
	}

	// RVA: 0x729560
	private void SetRenderMode(Renderer r, RenderMode mode) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] FadeController$$SetRenderMode @ 0x729560
		// // void FadeController__SetRenderMode (FadeController_o* __this, UnityEngine_Renderer_o* r, int32_t mode, const MethodInfo* method);
		//
		// void FUN_00729560(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long lVar3;
		//
		//   FUN_0072c098();
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01445260,4);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142b410,5);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0143d288,0x27);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01439950,0x26);
		//   uVar1 = *(undefined8 *)PTR_DAT_0142a3f8;
		//   if ((bRam00000000014c90dd & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01423be0,0x28);
		//     bRam00000000014c90dd = 1;
		//   }
		//   lVar3 = **(long **)(*(long *)PTR_DAT_0145f218 + 0xb8);
		//   uVar1 = FUN_0070ede0(uVar1);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = *(long *)PTR_DAT_01444f38;
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0,uVar1,0x28);
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00da9eec. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)**(undefined8 **)(*(long *)(*(long *)(lVar2 + 0x18) + 0xc0) + 0x90))(lVar3,uVar1,0x28,1)
		//   ;
		//   return;
		// }
	}

	// RVA: 0x729A8C
	private void _SetAlpha(Material material, float value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] FadeController$$_SetAlpha @ 0x729A8C
		// // void FadeController___SetAlpha (FadeController_o* __this, UnityEngine_Material_o* material, float value, const MethodInfo* method);
		//
		// undefined8 FUN_00729a8c(void)
		//
		// {
		//   return 0;
		// }
	}

	// RVA: 0x729B64
	private void _SetRenderMode(Material material, RenderMode mode) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] FadeController$$_SetRenderMode @ 0x729B64
		// // void FadeController___SetRenderMode (FadeController_o* __this, UnityEngine_Material_o* material, int32_t mode, const MethodInfo* method);
		//
		// undefined8 FUN_00729b64(long param_1)
		//
		// {
		//   int iVar1;
		//   short sVar2;
		//   undefined8 uVar3;
		//   int iVar4;
		//   long lVar5;
		//   long lVar6;
		//   int iVar7;
		//   int iVar8;
		//
		//   iVar1 = *(int *)(param_1 + 0x50);
		//   if (iVar1 == *(int *)(param_1 + 0x54)) {
		//     iVar4 = iVar1 + 1;
		//     do {
		//       iVar7 = iVar4 + -1;
		//       if (iVar7 == 0) {
		//         iVar7 = 0;
		//         iVar4 = iVar1;
		//         break;
		//       }
		//       lVar5 = *(long *)(param_1 + 0x38);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = *(long *)(lVar5 + 0x10);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       sVar2 = func_0x00bd4a18(lVar5,iVar4 + -2,0);
		//       iVar4 = iVar7;
		//     } while (sVar2 != 10);
		//     iVar8 = *(int *)(param_1 + 0x50);
		//     iVar1 = 0;
		//     if (iVar7 != 0) {
		//       iVar1 = iVar4;
		//     }
		//     if (iVar8 == iVar1) {
		//       return 0;
		//     }
		//     lVar5 = *(long *)(param_1 + 0x38);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//       iVar8 = *(int *)(param_1 + 0x50);
		//     }
		//     lVar6 = *(long *)(lVar5 + 0x10);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = func_0x00bdbb2c(lVar6,iVar1,iVar8 - iVar1,0);
		//     *(undefined8 *)(lVar5 + 0x10) = uVar3;
		//     FUN_00728e74(param_1,iVar1);
		//     FUN_00728ee4(param_1,iVar1);
		//   }
		//   else {
		//     FUN_00729c74(param_1);
		//   }
		//   return 1;
		// }
	}

	// RVA: 0x72A04C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] FadeController$$.ctor @ 0x72A04C
		// // void FadeController___ctor (FadeController_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0072a04c(void)
		//
		// {
		//   int iVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   int unaff_w20;
		//   long lVar3;
		//   long lVar4;
		//
		//   lVar4 = *(long *)(unaff_x19 + 0x38);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar4 + 0x10);
		//   iVar1 = *(int *)(unaff_x19 + 0x50);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = func_0x00bdbb2c(lVar3,iVar1,unaff_w20 - iVar1,0);
		//   *(undefined8 *)(lVar4 + 0x10) = uVar2;
		//   return 1;
		// }
	}
}
