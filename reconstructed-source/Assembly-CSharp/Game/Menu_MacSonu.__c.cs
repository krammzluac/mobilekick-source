// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3940 | Namespace: (global) | Type: Menu_MacSonu.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class Menu_MacSonu.<>c
{
	// Fields
	public static readonly Menu_MacSonu.<>c <>9; // 0x0
	public static Action<ShowResult> <>9__12_0; // 0x8

	// Methods

	// RVA: 0x542E7C
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_MacSonu.<>c$$.cctor @ 0x542E7C
		// // private static void .cctor() { }
		//
		// undefined8 FUN_00542e7c(int param_1,undefined8 param_2,undefined8 *param_3)
		//
		// {
		//   long *plVar1;
		//   long *plVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   int iVar5;
		//   long *plVar6;
		//   undefined8 uVar7;
		//   ulong uVar8;
		//   char *__s1;
		//   int iVar9;
		//   long lVar10;
		//
		//   plVar6 = (long *)FUN_00530c9c();
		//   plVar1 = (long *)*plVar6;
		//   plVar2 = (long *)plVar6[1];
		//   iVar9 = param_1 + -2;
		//   plVar6 = plVar1;
		//   if (plVar1 != plVar2) {
		//     do {
		//       lVar10 = *(long *)(*plVar6 + 0x18);
		//       iVar5 = strcmp(*(char **)(lVar10 + 0x18),"System.Diagnostics");
		//       plVar4 = plVar1;
		//       if ((iVar5 == 0) && (iVar5 = strcmp(*(char **)(lVar10 + 0x10),"StackTrace"), iVar5 == 0)) {
		//         iVar9 = param_1 + -4;
		//         break;
		//       }
		//       plVar6 = plVar6 + 1;
		//     } while (plVar2 != plVar6);
		//     for (; plVar4 != plVar2; plVar4 = plVar4 + 1) {
		//       lVar10 = *(long *)(*plVar4 + 0x18);
		//       iVar5 = strcmp(*(char **)(lVar10 + 0x18),"System.Diagnostics");
		//       if (iVar5 == 0) {
		//         __s1 = *(char **)(lVar10 + 0x10);
		//         iVar5 = strcmp(__s1,"StackFrame");
		//         if ((iVar5 == 0) || (iVar5 = strcmp(__s1,"StackTrace"), iVar5 == 0)) {
		//           iVar9 = iVar9 + 1;
		//         }
		//       }
		//     }
		//   }
		//   uVar8 = (long)plVar2 - (long)plVar1 >> 3;
		//   lVar10 = uVar8 - (long)iVar9;
		//   uVar3 = lVar10 - 1;
		//   uVar7 = 0;
		//   if ((0 < lVar10) && (uVar3 < uVar8)) {
		//     uVar7 = FUN_005093e8(plVar1[uVar3],*(undefined8 *)(plVar1[uVar3] + 0x18));
		//     *param_3 = uVar7;
		//     uVar7 = 1;
		//   }
		//   return uVar7;
		// }
	}

	// RVA: 0x542EE0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_MacSonu.<>c$$.ctor @ 0x542EE0
		// // public void .ctor() { }
		//
		// undefined8 FUN_00542ee0(void)
		//
		// {
		//   ulong uVar1;
		//   undefined1 in_ZR;
		//   int iVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   undefined8 *unaff_x19;
		//   int unaff_w20;
		//   char *unaff_x21;
		//   char *unaff_x22;
		//   long *unaff_x23;
		//   long lVar5;
		//   char *__s1;
		//   long *unaff_x24;
		//   long *unaff_x25;
		//   int unaff_w26;
		//   long *plVar6;
		//
		//   do {
		//     if ((bool)in_ZR) {
		// LAB_00542eec:
		//       plVar6 = unaff_x24;
		//       if (unaff_x24 != unaff_x25) {
		//         do {
		//           lVar5 = *(long *)(*plVar6 + 0x18);
		//           iVar2 = strcmp(*(char **)(lVar5 + 0x18),"System.Diagnostics");
		//           if (iVar2 == 0) {
		//             __s1 = *(char **)(lVar5 + 0x10);
		//             iVar2 = strcmp(__s1,"StackFrame");
		//             if ((iVar2 == 0) || (iVar2 = strcmp(__s1,"StackTrace"), iVar2 == 0)) {
		//               unaff_w26 = unaff_w26 + 1;
		//             }
		//           }
		//           plVar6 = plVar6 + 1;
		//         } while (unaff_x25 != plVar6);
		//       }
		//       uVar4 = (long)unaff_x25 - (long)unaff_x24 >> 3;
		//       lVar5 = uVar4 - (long)unaff_w26;
		//       uVar1 = lVar5 - 1;
		//       uVar3 = 0;
		//       if ((0 < lVar5) && (uVar1 < uVar4)) {
		//         uVar3 = FUN_005093e8(unaff_x24[uVar1],*(undefined8 *)(unaff_x24[uVar1] + 0x18));
		//         *unaff_x19 = uVar3;
		//         uVar3 = 1;
		//       }
		//       return uVar3;
		//     }
		//     lVar5 = *(long *)(*unaff_x23 + 0x18);
		//     iVar2 = strcmp(*(char **)(lVar5 + 0x18),unaff_x21);
		//     if ((iVar2 == 0) && (iVar2 = strcmp(*(char **)(lVar5 + 0x10),unaff_x22), iVar2 == 0)) {
		//       unaff_w26 = unaff_w20 + -4;
		//       goto LAB_00542eec;
		//     }
		//     unaff_x23 = unaff_x23 + 1;
		//     in_ZR = unaff_x25 == unaff_x23;
		//   } while( true );
		// }
	}

	// RVA: 0x542EE8
	internal void <Next_Click>b__12_0(ShowResult x) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_MacSonu.<>c$$<Next_Click>b__12_0 @ 0x542EE8
		// // internal void <Next_Click>b__12_0(ShowResult x) { }
		//
		// undefined8 FUN_00542ee8(void)
		//
		// {
		//   ulong uVar1;
		//   int iVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   undefined8 *unaff_x19;
		//   int unaff_w20;
		//   long lVar5;
		//   char *__s1;
		//   long *unaff_x24;
		//   long *unaff_x25;
		//   int iVar6;
		//   long *plVar7;
		//
		//   iVar6 = unaff_w20 + -4;
		//   plVar7 = unaff_x24;
		//   if (unaff_x24 != unaff_x25) {
		//     do {
		//       lVar5 = *(long *)(*plVar7 + 0x18);
		//       iVar2 = strcmp(*(char **)(lVar5 + 0x18),"System.Diagnostics");
		//       if (iVar2 == 0) {
		//         __s1 = *(char **)(lVar5 + 0x10);
		//         iVar2 = strcmp(__s1,"StackFrame");
		//         if ((iVar2 == 0) || (iVar2 = strcmp(__s1,"StackTrace"), iVar2 == 0)) {
		//           iVar6 = iVar6 + 1;
		//         }
		//       }
		//       plVar7 = plVar7 + 1;
		//     } while (unaff_x25 != plVar7);
		//   }
		//   uVar4 = (long)unaff_x25 - (long)unaff_x24 >> 3;
		//   lVar5 = uVar4 - (long)iVar6;
		//   uVar1 = lVar5 - 1;
		//   uVar3 = 0;
		//   if ((0 < lVar5) && (uVar1 < uVar4)) {
		//     uVar3 = FUN_005093e8(unaff_x24[uVar1],*(undefined8 *)(unaff_x24[uVar1] + 0x18));
		//     *unaff_x19 = uVar3;
		//     uVar3 = 1;
		//   }
		//   return uVar3;
		// }
	}
}
