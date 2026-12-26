// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3935 | Namespace: (global) | Type: Menu_Login.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class Menu_Login.<>c
{
	// Fields
	public static readonly Menu_Login.<>c <>9; // 0x0
	public static NotifyEvent <>9__8_0; // 0x8

	// Methods

	// RVA: 0x540374
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_Login.<>c$$.cctor @ 0x540374
		// // private static void .cctor() { }
		//
		// void * FUN_00540374(ulong param_1)
		//
		// {
		//   void *pvVar1;
		//   long *plVar2;
		//   undefined8 *unaff_x20;
		//
		//   pvVar1 = operator_new(param_1);
		//   *(undefined8 *)((long)pvVar1 + 0x20) = *unaff_x20;
		//                     /* try { // try from 0054038c to 005403a3 has its CatchHandler @ 005403b4 */
		//   FUN_0054273c(unaff_x20[2],(long)pvVar1 + 0x30);
		//   plVar2 = (long *)unaff_x20[1];
		//   *(long **)((long)pvVar1 + 0x28) = plVar2;
		//   (**(code **)(*plVar2 + 8))();
		//   return pvVar1;
		// }
	}

	// RVA: 0x5403D8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_Login.<>c$$.ctor @ 0x5403D8
		// // public void .ctor() { }
		//
		// undefined8 FUN_005403d8(undefined8 param_1,long param_2)
		//
		// {
		//   uint uVar1;
		//   int *piVar2;
		//   undefined8 uVar3;
		//   void *__dest;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   undefined8 *puVar6;
		//   long lVar7;
		//   int iVar8;
		//   int iVar9;
		//
		//   piVar2 = (int *)FUN_0050ac9c();
		//   if (piVar2 != (int *)0x0) {
		//     if (param_2 == 0) {
		//       uVar4 = FUN_0053319c(*(undefined8 *)(PTR_DAT_0142f580 + 8),(long)*piVar2);
		//       __dest = (void *)FUN_00533298(uVar4,8,0);
		//       memcpy(__dest,*(void **)(piVar2 + 2),(long)*piVar2 << 3);
		//     }
		//     else {
		//       uVar3 = FUN_004e8724(*(undefined8 *)(param_2 + 0x10),1);
		//       if (*piVar2 < 1) {
		//         lVar7 = 0;
		//       }
		//       else {
		//         iVar8 = 0;
		//         iVar9 = 0;
		//         do {
		//           uVar1 = FUN_004e94bc(uVar3,**(undefined8 **)(*(long *)(piVar2 + 2) + (long)iVar9 * 8));
		//           iVar9 = iVar9 + 1;
		//           iVar8 = iVar8 + (uVar1 & 1);
		//         } while (iVar9 < *piVar2);
		//         lVar7 = (long)iVar8;
		//       }
		//       uVar4 = FUN_0053319c(*(undefined8 *)(PTR_DAT_0142f580 + 8),lVar7);
		//       if (0 < *piVar2) {
		//         iVar8 = 0;
		//         iVar9 = 0;
		//         do {
		//           uVar5 = FUN_004e94bc(uVar3,**(undefined8 **)(*(long *)(piVar2 + 2) + (long)iVar8 * 8));
		//           if ((uVar5 & 1) != 0) {
		//             puVar6 = (undefined8 *)FUN_00533298(uVar4,8,(long)iVar9);
		//             iVar9 = iVar9 + 1;
		//             *puVar6 = *(undefined8 *)(*(long *)(piVar2 + 2) + (long)iVar8 * 8);
		//           }
		//           iVar8 = iVar8 + 1;
		//         } while (iVar8 < *piVar2);
		//       }
		//     }
		//     return uVar4;
		//   }
		//   uVar4 = FUN_0053319c(*(undefined8 *)(PTR_DAT_0142f580 + 8),0);
		//   return uVar4;
		// }
	}

	// RVA: 0x5403E0
	internal void <Btn2_Click>b__8_0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_Login.<>c$$<Btn2_Click>b__8_0 @ 0x5403E0
		// // internal void <Btn2_Click>b__8_0() { }
		//
		// undefined8 FUN_005403e0(undefined8 param_1,long param_2)
		//
		// {
		//   uint uVar1;
		//   int *piVar2;
		//   undefined8 uVar3;
		//   void *__dest;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   undefined8 *puVar6;
		//   long lVar7;
		//   int iVar8;
		//   int iVar9;
		//
		//   piVar2 = (int *)FUN_0050ac9c();
		//   if (piVar2 != (int *)0x0) {
		//     if (param_2 == 0) {
		//       uVar4 = FUN_0053319c(*(undefined8 *)(PTR_DAT_0142f580 + 8),(long)*piVar2);
		//       __dest = (void *)FUN_00533298(uVar4,8,0);
		//       memcpy(__dest,*(void **)(piVar2 + 2),(long)*piVar2 << 3);
		//     }
		//     else {
		//       uVar3 = FUN_004e8724(*(undefined8 *)(param_2 + 0x10),1);
		//       if (*piVar2 < 1) {
		//         lVar7 = 0;
		//       }
		//       else {
		//         iVar8 = 0;
		//         iVar9 = 0;
		//         do {
		//           uVar1 = FUN_004e94bc(uVar3,**(undefined8 **)(*(long *)(piVar2 + 2) + (long)iVar9 * 8));
		//           iVar9 = iVar9 + 1;
		//           iVar8 = iVar8 + (uVar1 & 1);
		//         } while (iVar9 < *piVar2);
		//         lVar7 = (long)iVar8;
		//       }
		//       uVar4 = FUN_0053319c(*(undefined8 *)(PTR_DAT_0142f580 + 8),lVar7);
		//       if (0 < *piVar2) {
		//         iVar8 = 0;
		//         iVar9 = 0;
		//         do {
		//           uVar5 = FUN_004e94bc(uVar3,**(undefined8 **)(*(long *)(piVar2 + 2) + (long)iVar8 * 8));
		//           if ((uVar5 & 1) != 0) {
		//             puVar6 = (undefined8 *)FUN_00533298(uVar4,8,(long)iVar9);
		//             iVar9 = iVar9 + 1;
		//             *puVar6 = *(undefined8 *)(*(long *)(piVar2 + 2) + (long)iVar8 * 8);
		//           }
		//           iVar8 = iVar8 + 1;
		//         } while (iVar8 < *piVar2);
		//       }
		//     }
		//     return uVar4;
		//   }
		//   uVar4 = FUN_0053319c(*(undefined8 *)(PTR_DAT_0142f580 + 8),0);
		//   return uVar4;
		// }
	}
}
