// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3915 | Namespace: (global) | Type: JQControl
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class JQControl : JQObject
{
	// Fields
	public string operation; // 0x28
	public float speed; // 0x30
	public int direction; // 0x34
	public float endValue; // 0x38
	public float currentValue; // 0x3C
	public bool slowing; // 0x40
	public Vector2 targetPosition; // 0x44
	public Vector2 currentPosition; // 0x4C

	// Methods

	// RVA: 0x6F2BF0
	public override void Loop(float deltaTime) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQControl$$Loop @ 0x6F2BF0
		// // void JQControl__Loop (JQControl_o* __this, float deltaTime, const MethodInfo* method);
		//
		// void FUN_006f2bf0(undefined8 param_1)
		//
		// {
		//   undefined4 uVar1;
		//   undefined8 *puVar2;
		//   long *plVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   int *piVar7;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x22;
		//   long *unaff_x23;
		//   ulong uStack0000000000000008;
		//
		//   uStack0000000000000008 = 0;
		//   FUN_0074cc70(param_1,0);
		//   if (unaff_x20 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *unaff_x20;
		//   uVar6 = uStack0000000000000008 & 0xffffffff;
		//   uVar1 = uStack0000000000000008._4_4_;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 4) * 0x10 + 0x128);
		//         goto code_r0x006f2c64;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2c64:
		//   (*(code *)*puVar2)(uVar6,uVar1);
		//   if (unaff_x19 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *unaff_x19;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar6 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//         goto code_r0x006f2ce0;
		//       }
		//       uVar6 = uVar6 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar6 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2ce0:
		//   plVar3 = (long *)(*(code *)*puVar2)();
		//   if (plVar3 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar3;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar6 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 6) * 0x10 + 0x128);
		//         goto code_r0x006f2d50;
		//       }
		//       uVar6 = uVar6 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar6 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar3,*unaff_x23,6);
		// code_r0x006f2d50:
		//   (*(code *)*puVar2)(plVar3);
		//   return;
		// }
	}

	// RVA: 0x6F1AFC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQControl$$.ctor @ 0x6F1AFC
		// // void JQControl___ctor (JQControl_o* __this, const MethodInfo* method);
		//
		// void FUN_006f1afc(void)
		//
		// {
		//   func_0x005fd748();
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}
}
