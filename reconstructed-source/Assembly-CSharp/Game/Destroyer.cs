// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3834 | Namespace: (global) | Type: Destroyer
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Destroyer : MonoBehaviour
{
	// Fields
	public float lifeTime; // 0x18
	public bool destroyEnabled; // 0x1C
	public GameObject[] destroyObjects; // 0x20

	// Methods

	// RVA: 0x7289E0
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Destroyer$$Awake @ 0x7289E0
		// // void Destroyer__Awake (Destroyer_o* __this, const MethodInfo* method);
		//
		// void FUN_007289e0(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long unaff_x19;
		//   long lVar3;
		//   undefined8 uVar4;
		//   float *pfVar5;
		//   long unaff_x29;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined4 uVar9;
		//   float fVar10;
		//   float fVar11;
		//   undefined4 in_stack_00000010;
		//   undefined8 uStack0000000000000014;
		//   undefined4 uStack000000000000001c;
		//   undefined8 uStack0000000000000020;
		//   undefined8 uStack0000000000000028;
		//   float fStack0000000000000030;
		//   float fStack0000000000000034;
		//
		//   uStack0000000000000028 = *(undefined8 *)(unaff_x19 + 0x48);
		//   uStack0000000000000020 = *(undefined8 *)(unaff_x19 + 0x40);
		//   uVar9 = *(undefined4 *)(unaff_x29 + -0x48);
		//   lVar3 = *(long *)(unaff_x19 + 0x20);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x38);
		//   uVar8 = func_0x00ba33bc(&stack0x00000020,0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = FUN_007248bc(uVar8,lVar3,uVar4);
		//   FUN_0074cc70(uVar9,uVar4,&stack0x00000030,0);
		//   fVar10 = fStack0000000000000030;
		//   in_stack_00000010 = *(undefined4 *)(unaff_x19 + 0x40);
		//   uStack0000000000000014 = *(undefined8 *)(unaff_x19 + 0x44);
		//   uStack000000000000001c = *(undefined4 *)(unaff_x19 + 0x4c);
		//   fVar6 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//   if (fVar6 <= fVar10) {
		//     if (*(char *)(unaff_x19 + 0x58) != '\0') {
		//       fVar7 = *(float *)(unaff_x19 + 0x5c);
		//       fVar6 = *(float *)(unaff_x19 + 0x2c);
		//       fVar10 = (float)func_0x00ba33bc(&stack0x00000038,0);
		//       fVar7 = fVar7 + 1.0;
		//       fVar6 = fVar6 + fVar10;
		//       if (fVar7 == fVar6 || fVar7 < fVar6 != (NAN(fVar7) || NAN(fVar6))) {
		//         fVar10 = *(float *)(unaff_x19 + 0x2c);
		//       }
		//       else {
		//         fVar10 = *(float *)(unaff_x19 + 0x5c);
		//         fVar6 = (float)func_0x00ba33bc(&stack0x00000038,0);
		//         fVar10 = fVar10 - fVar6;
		//         *(float *)(unaff_x19 + 0x2c) = fVar10;
		//       }
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       fVar6 = *(float *)(unaff_x19 + 0x5c);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3b7c(lVar3,0);
		//       if (fVar6 < fVar10 + (float)iVar1) {
		//         lVar3 = *(long *)(unaff_x19 + 0x20);
		//         fVar10 = *(float *)(unaff_x19 + 0x5c);
		//         if (lVar3 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar3 = FUN_0071e644(lVar3);
		//         if (lVar3 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar1 = func_0x00ba3b7c(lVar3,0);
		//         *(float *)(unaff_x19 + 0x2c) = fVar10 - (float)iVar1;
		//       }
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x2c) = 0;
		//   }
		//   fVar10 = fStack0000000000000034;
		//   fVar6 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//   if (fVar10 < fVar6) {
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//     fVar10 = 0.0;
		//     goto code_r0x00728e34;
		//   }
		//   if (*(char *)(unaff_x19 + 0x58) == '\0') {
		// code_r0x00728cfc:
		//     fVar10 = *(float *)(unaff_x19 + 0x30);
		//   }
		//   else {
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar10 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar6 = (float)FUN_00724e5c(lVar3);
		//     pfVar5 = (float *)(unaff_x19 + 0x30);
		//     fVar11 = *pfVar5;
		//     fVar7 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     fVar10 = fVar10 + fVar6;
		//     fVar6 = fVar11 + fVar7 + (float)iVar1;
		//     if (fVar10 == fVar6 || fVar10 < fVar6 != (NAN(fVar10) || NAN(fVar6))) {
		//       fVar10 = *pfVar5;
		//     }
		//     else {
		//       fVar7 = *(float *)(unaff_x19 + 0x60);
		//       fVar6 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3c54(lVar3,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       fVar10 = (float)FUN_00724e5c(lVar3);
		//       fVar10 = ((fVar7 - fVar6) - (float)iVar1) + fVar10;
		//       *pfVar5 = fVar10;
		//     }
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar6 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     if (fVar10 + (float)iVar1 <= fVar6) goto code_r0x00728cfc;
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar10 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     fVar10 = fVar10 - (float)iVar1;
		//     *pfVar5 = fVar10;
		//   }
		//   fVar6 = fStack0000000000000034;
		//   if (fVar10 != 0.0 && fVar10 < 0.0 == NAN(fVar10)) {
		//     fVar7 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar2 = func_0x00ba3cc0(lVar3,0);
		//     if (fVar7 + (float)iVar1 + (float)iVar2 <= fVar6 - fVar10) {
		//       fVar10 = *(float *)(unaff_x19 + 0x30);
		//     }
		//     else {
		//       fVar10 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3c54(lVar3,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar2 = func_0x00ba3cc0(lVar3,0);
		//       fVar10 = ((fStack0000000000000034 - fVar10) - (float)iVar1) - (float)iVar2;
		//       *(float *)(unaff_x19 + 0x30) = fVar10;
		//     }
		//   }
		// code_r0x00728e34:
		//   *(float *)(unaff_x19 + 0x30) = fVar10;
		//   *(undefined1 *)(unaff_x19 + 0x58) = 0;
		//   return;
		// }
	}

	// RVA: 0x728B38
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Destroyer$$.ctor @ 0x728B38
		// // void Destroyer___ctor (Destroyer_o* __this, const MethodInfo* method);
		//
		// void FUN_00728b38(float param_1)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long unaff_x19;
		//   long lVar3;
		//   float *pfVar4;
		//   float fVar5;
		//   float fVar6;
		//   float fVar7;
		//   float unaff_s8;
		//   float fVar8;
		//   undefined8 in_stack_00000030;
		//
		//   *(float *)(unaff_x19 + 0x2c) = unaff_s8 - param_1;
		//   fVar5 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//   if (in_stack_00000030._4_4_ < fVar5) {
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//     fVar5 = 0.0;
		//     goto code_r0x00728e34;
		//   }
		//   if (*(char *)(unaff_x19 + 0x58) == '\0') {
		// code_r0x00728cfc:
		//     fVar5 = *(float *)(unaff_x19 + 0x30);
		//   }
		//   else {
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar5 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar6 = (float)FUN_00724e5c(lVar3);
		//     pfVar4 = (float *)(unaff_x19 + 0x30);
		//     fVar8 = *pfVar4;
		//     fVar7 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     fVar5 = fVar5 + fVar6;
		//     fVar6 = fVar8 + fVar7 + (float)iVar1;
		//     if (fVar5 == fVar6 || fVar5 < fVar6 != (NAN(fVar5) || NAN(fVar6))) {
		//       fVar5 = *pfVar4;
		//     }
		//     else {
		//       fVar7 = *(float *)(unaff_x19 + 0x60);
		//       fVar6 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3c54(lVar3,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       fVar5 = (float)FUN_00724e5c(lVar3);
		//       fVar5 = ((fVar7 - fVar6) - (float)iVar1) + fVar5;
		//       *pfVar4 = fVar5;
		//     }
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar6 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     if (fVar5 + (float)iVar1 <= fVar6) goto code_r0x00728cfc;
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar5 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     fVar5 = fVar5 - (float)iVar1;
		//     *pfVar4 = fVar5;
		//   }
		//   if (fVar5 != 0.0 && fVar5 < 0.0 == NAN(fVar5)) {
		//     fVar6 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar2 = func_0x00ba3cc0(lVar3,0);
		//     if (fVar6 + (float)iVar1 + (float)iVar2 <= in_stack_00000030._4_4_ - fVar5) {
		//       fVar5 = *(float *)(unaff_x19 + 0x30);
		//     }
		//     else {
		//       fVar5 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3c54(lVar3,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar2 = func_0x00ba3cc0(lVar3,0);
		//       fVar5 = ((in_stack_00000030._4_4_ - fVar5) - (float)iVar1) - (float)iVar2;
		//       *(float *)(unaff_x19 + 0x30) = fVar5;
		//     }
		//   }
		// code_r0x00728e34:
		//   *(float *)(unaff_x19 + 0x30) = fVar5;
		//   *(undefined1 *)(unaff_x19 + 0x58) = 0;
		//   return;
		// }
	}
}
