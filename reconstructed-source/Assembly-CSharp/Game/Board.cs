// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3886 | Namespace: (global) | Type: Board
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Board : BaseGUIMenu
{
	// Fields
	private static Board _current; // 0x0
	public BitControl btn_leaderBoard; // 0x50
	public BitControl btn_achievements; // 0x58
	private static bool _initialized; // 0x8
	private static string _gameCode; // 0x10

	// Properties
	public static bool initialized { get; }

	// Methods

	// RVA: 0x71EAB4
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$OnAwake @ 0x71EAB4
		// // void Board__OnAwake (Board_o* __this, const MethodInfo* method);
		//
		// void FUN_0071eab4(long param_1)
		//
		// {
		//   code *pcVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   int iVar4;
		//   int iVar5;
		//   int iVar6;
		//   ulong uVar7;
		//   int in_w9;
		//   long *unaff_x19;
		//   int unaff_w20;
		//   undefined8 *unaff_x23;
		//   undefined8 *unaff_x24;
		//   long *unaff_x25;
		//   undefined4 uVar8;
		//   float unaff_s10;
		//   float unaff_s11;
		//
		//   do {
		//     (**(code **)(param_1 + 0x1c8))
		//               (unaff_s10 + (float)unaff_w20,unaff_s11 - (float)in_w9,unaff_x19,
		//                *(undefined8 *)(param_1 + 0x1d0));
		//     while( true ) {
		//       uVar7 = func_0x00d03efc(&stack0x00000040,*unaff_x23);
		//       if ((uVar7 & 1) == 0) {
		//         func_0x00d03ef8(&stack0x00000040,*(undefined8 *)PTR_DAT_014231e8);
		//         return;
		//       }
		//       unaff_x19 = (long *)func_0x00d04030(&stack0x00000040,*unaff_x24);
		//       if (unaff_x19 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       pcVar1 = *(code **)(*unaff_x19 + 0x168);
		//       if ((int)unaff_x19[6] != 0) break;
		//       iVar4 = (*pcVar1)(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x170));
		//       iVar5 = (**(code **)(*unaff_x19 + 0x168))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x170));
		//       iVar6 = (**(code **)(*unaff_x19 + 0x178))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x180));
		//       lVar3 = unaff_x19[2];
		//       uVar8 = *(undefined4 *)((long)unaff_x19 + 0x14);
		//       if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = func_0x00b98cd4(unaff_s11 - (float)(iVar6 + iVar5),(int)lVar3,uVar8,0);
		//       (**(code **)(*unaff_x19 + 0x1c8))
		//                 (unaff_s10 + (float)iVar4,uVar2,unaff_x19,*(undefined8 *)(*unaff_x19 + 0x1d0));
		//     }
		//     unaff_w20 = (*pcVar1)(unaff_x19);
		//     iVar4 = (**(code **)(*unaff_x19 + 0x168))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x170));
		//     iVar5 = (**(code **)(*unaff_x19 + 0x178))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x180));
		//     param_1 = *unaff_x19;
		//     in_w9 = iVar5 + iVar4;
		//   } while( true );
		// }
	}

	// RVA: 0x71EB0C
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$OnStart @ 0x71EB0C
		// // void Board__OnStart (Board_o* __this, const MethodInfo* method);
		//
		// void FUN_0071eb0c(long param_1)
		//
		// {
		//   code *pcVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   int iVar4;
		//   int iVar5;
		//   int iVar6;
		//   ulong uVar7;
		//   long *unaff_x19;
		//   int unaff_w20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   undefined8 *unaff_x23;
		//   undefined8 *unaff_x24;
		//   long *unaff_x25;
		//   undefined4 uVar8;
		//   float unaff_s10;
		//   float unaff_s11;
		//
		//   do {
		//     lVar3 = unaff_x19[2];
		//     uVar8 = *(undefined4 *)((long)unaff_x19 + 0x14);
		//     if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = func_0x00b98cd4(unaff_s11 - (float)(unaff_w22 + unaff_w21),(int)lVar3,uVar8,0);
		//     (**(code **)(*unaff_x19 + 0x1c8))
		//               (unaff_s10 + (float)unaff_w20,uVar2,unaff_x19,*(undefined8 *)(*unaff_x19 + 0x1d0));
		//     while( true ) {
		//       uVar7 = func_0x00d03efc(&stack0x00000040,*unaff_x23);
		//       if ((uVar7 & 1) == 0) {
		//         func_0x00d03ef8(&stack0x00000040,*(undefined8 *)PTR_DAT_014231e8);
		//         return;
		//       }
		//       unaff_x19 = (long *)func_0x00d04030(&stack0x00000040,*unaff_x24);
		//       if (unaff_x19 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       pcVar1 = *(code **)(*unaff_x19 + 0x168);
		//       if ((int)unaff_x19[6] == 0) break;
		//       iVar4 = (*pcVar1)(unaff_x19);
		//       iVar5 = (**(code **)(*unaff_x19 + 0x168))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x170));
		//       iVar6 = (**(code **)(*unaff_x19 + 0x178))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x180));
		//       (**(code **)(*unaff_x19 + 0x1c8))
		//                 (unaff_s10 + (float)iVar4,unaff_s11 - (float)(iVar6 + iVar5),unaff_x19,
		//                  *(undefined8 *)(*unaff_x19 + 0x1d0));
		//     }
		//     unaff_w20 = (*pcVar1)(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x170));
		//     unaff_w21 = (**(code **)(*unaff_x19 + 0x168))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x170));
		//     unaff_w22 = (**(code **)(*unaff_x19 + 0x178))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x180));
		//     param_1 = *unaff_x25;
		//   } while( true );
		// }
	}

	// RVA: 0x71EC70
	private void Btn_Down(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$Btn_Down @ 0x71EC70
		// // void Board__Btn_Down (Board_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0071ec70(void)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   int iVar5;
		//   int iVar6;
		//   long *plVar7;
		//   long lVar8;
		//   ulong uVar9;
		//   long unaff_x19;
		//   long lVar10;
		//   long *unaff_x23;
		//   undefined8 *unaff_x24;
		//   bool bVar11;
		//   float fVar12;
		//   undefined8 uVar13;
		//   double dVar14;
		//   float fVar15;
		//   float unaff_s8;
		//   float fVar16;
		//   undefined4 uVar17;
		//   float unaff_s10;
		//   float fVar18;
		//   undefined4 uVar19;
		//   float fVar20;
		//   float unaff_s13;
		//   float fVar21;
		//   double in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   double in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   undefined8 in_stack_00000030;
		//
		//   func_0x00e3bd78(0,*unaff_x24);
		//   FUN_0051ea2c(0);
		//   plVar7 = (long *)func_0x00e3be18();
		//   if (plVar7 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   (**(code **)(*plVar7 + 0x178))(plVar7,*(undefined8 *)(*plVar7 + 0x180));
		//   fVar12 = (float)func_0x00b9884c(0);
		//   fVar21 = unaff_s13 + unaff_s10;
		//   lVar10 = *(long *)(unaff_x19 + 0x48);
		//   fVar16 = *(float *)(unaff_x19 + 0x54);
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar5 = func_0x00e3bd78(lVar10,*(undefined8 *)PTR_DAT_01443448);
		//   fVar20 = *(float *)(unaff_x19 + 0x70);
		//   fVar18 = *(float *)(unaff_x19 + 0x74);
		//   fVar12 = (unaff_s8 - (fVar12 + unaff_s10)) - fVar16 * (float)(iVar5 + -1);
		//   if (fVar20 == fVar18) {
		//     uVar13 = 0;
		//   }
		//   else {
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar13 = func_0x00b98cd4((fVar12 - fVar20) / (fVar18 - fVar20),0,0x3f800000,0);
		//     fVar18 = *(float *)(unaff_x19 + 0x74);
		//   }
		//   fVar16 = 0.0;
		//   if ((fVar12 != fVar18 && fVar12 < fVar18 == (NAN(fVar12) || NAN(fVar18))) &&
		//      (fVar16 = 0.0, 0 < *(int *)(unaff_x19 + 100))) {
		//     fVar16 = (fVar12 - fVar18) / (float)*(int *)(unaff_x19 + 100);
		//   }
		//   lVar10 = *unaff_x23;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   func_0x00e3ce98(&stack0x00000008,lVar10,*(undefined8 *)PTR_DAT_0144e8c0);
		//   puVar4 = PTR_DAT_01452950;
		//   puVar3 = PTR_DAT_01438828;
		//   puVar2 = PTR_DAT_01436900;
		//   in_stack_00000030 = in_stack_00000018;
		//   iVar5 = 0;
		//   bVar11 = true;
		//   in_stack_00000028 = in_stack_00000010;
		//   in_stack_00000020 = in_stack_00000008;
		//   do {
		//     uVar9 = func_0x00d03efc(&stack0x00000020,*(undefined8 *)puVar3);
		//     if ((uVar9 & 1) == 0) {
		//       func_0x00d03ef8(&stack0x00000020,*(undefined8 *)PTR_DAT_014231e8);
		//       return;
		//     }
		//     plVar7 = (long *)func_0x00d04030(&stack0x00000020,*(undefined8 *)puVar4);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uVar17 = uRam0000000000000010;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       uVar17 = (undefined4)plVar7[2];
		//     }
		//     lVar10 = *(long *)puVar2;
		//     uVar19 = *(undefined4 *)((long)plVar7 + 0x14);
		//     if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar12 = (float)func_0x00b98d28(uVar17,uVar19,uVar13,0);
		//     lVar10 = plVar7[6];
		//     if ((char)plVar7[7] != '\0') {
		//       iVar6 = (**(code **)(*plVar7 + 0x168))(plVar7,*(undefined8 *)(*plVar7 + 0x170));
		//       iVar1 = 0;
		//       if (!bVar11) {
		//         iVar1 = iVar6;
		//       }
		//       iVar6 = iVar5;
		//       if (iVar5 <= iVar1) {
		//         iVar6 = iVar1;
		//       }
		//       iVar5 = (**(code **)(*plVar7 + 0x178))(plVar7,*(undefined8 *)(*plVar7 + 0x180));
		//       bVar11 = false;
		//       fVar21 = fVar21 + (float)iVar6;
		//     }
		//     lVar8 = *(long *)puVar2;
		//     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar12 = fVar12 + fVar16 * (float)(int)lVar10;
		//     dVar14 = (double)modf((double)fVar21,&stack0x00000008);
		//     if (fVar21 < 0.0 == NAN(fVar21)) {
		//       if (dVar14 == 0.5) {
		//         fVar18 = (float)in_stack_00000008 + 1.0;
		//         goto code_r0x0071ef14;
		//       }
		//       fVar20 = (float)(int)(fVar21 + 0.5);
		//     }
		//     else if (dVar14 == -0.5) {
		//       fVar18 = (float)in_stack_00000008 + -1.0;
		// code_r0x0071ef14:
		//       fVar20 = (float)in_stack_00000008;
		//       if (((long)in_stack_00000008 & 1U) != 0) {
		//         fVar20 = fVar18;
		//       }
		//     }
		//     else {
		//       fVar20 = (float)(int)(fVar21 + -0.5);
		//     }
		//     dVar14 = (double)modf((double)fVar12,&stack0x00000008);
		//     if (fVar12 < 0.0 == NAN(fVar12)) {
		//       if (dVar14 == 0.5) {
		//         fVar18 = (float)in_stack_00000008 + 1.0;
		//         goto code_r0x0071ef88;
		//       }
		//       fVar15 = (float)(int)(fVar12 + 0.5);
		//     }
		//     else if (dVar14 == -0.5) {
		//       fVar18 = (float)in_stack_00000008 + -1.0;
		// code_r0x0071ef88:
		//       fVar15 = (float)in_stack_00000008;
		//       if (((long)in_stack_00000008 & 1U) != 0) {
		//         fVar15 = fVar18;
		//       }
		//     }
		//     else {
		//       fVar15 = (float)(int)(fVar12 + -0.5);
		//     }
		//     (**(code **)(*plVar7 + 0x1c8))(fVar20,fVar15,plVar7,*(undefined8 *)(*plVar7 + 0x1d0));
		//     fVar21 = fVar21 + fVar12 + *(float *)(unaff_x19 + 0x54);
		//   } while( true );
		// }
	}

	// RVA: 0x71ED50
	private void Btn1_Up(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$Btn1_Up @ 0x71ED50
		// // void Board__Btn1_Up (Board_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0071ed50(undefined8 param_1)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   int iVar5;
		//   int iVar6;
		//   long *plVar7;
		//   long lVar8;
		//   ulong uVar9;
		//   long unaff_x19;
		//   long lVar10;
		//   long *unaff_x23;
		//   bool bVar11;
		//   undefined8 uVar12;
		//   double dVar13;
		//   float fVar14;
		//   float fVar15;
		//   float unaff_s9;
		//   undefined4 uVar16;
		//   float fVar17;
		//   float fVar18;
		//   undefined4 uVar19;
		//   float unaff_s11;
		//   float unaff_s13;
		//   double in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   double in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   undefined8 in_stack_00000030;
		//
		//   uVar12 = func_0x00b98cd4(param_1,0,0x3f800000,0);
		//   fVar18 = *(float *)(unaff_x19 + 0x74);
		//   if ((unaff_s9 != fVar18 && unaff_s9 < fVar18 == (NAN(unaff_s9) || NAN(fVar18))) &&
		//      (0 < *(int *)(unaff_x19 + 100))) {
		//     unaff_s11 = (unaff_s9 - fVar18) / (float)*(int *)(unaff_x19 + 100);
		//   }
		//   lVar10 = *unaff_x23;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   func_0x00e3ce98(&stack0x00000008,lVar10,*(undefined8 *)PTR_DAT_0144e8c0);
		//   puVar4 = PTR_DAT_01452950;
		//   puVar3 = PTR_DAT_01438828;
		//   puVar2 = PTR_DAT_01436900;
		//   in_stack_00000030 = in_stack_00000018;
		//   iVar6 = 0;
		//   bVar11 = true;
		//   in_stack_00000028 = in_stack_00000010;
		//   in_stack_00000020 = in_stack_00000008;
		//   do {
		//     uVar9 = func_0x00d03efc(&stack0x00000020,*(undefined8 *)puVar3);
		//     if ((uVar9 & 1) == 0) {
		//       func_0x00d03ef8(&stack0x00000020,*(undefined8 *)PTR_DAT_014231e8);
		//       return;
		//     }
		//     plVar7 = (long *)func_0x00d04030(&stack0x00000020,*(undefined8 *)puVar4);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uVar16 = uRam0000000000000010;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       uVar16 = (undefined4)plVar7[2];
		//     }
		//     lVar10 = *(long *)puVar2;
		//     uVar19 = *(undefined4 *)((long)plVar7 + 0x14);
		//     if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar18 = (float)func_0x00b98d28(uVar16,uVar19,uVar12,0);
		//     lVar10 = plVar7[6];
		//     if ((char)plVar7[7] != '\0') {
		//       iVar5 = (**(code **)(*plVar7 + 0x168))(plVar7,*(undefined8 *)(*plVar7 + 0x170));
		//       iVar1 = 0;
		//       if (!bVar11) {
		//         iVar1 = iVar5;
		//       }
		//       iVar5 = iVar6;
		//       if (iVar6 <= iVar1) {
		//         iVar5 = iVar1;
		//       }
		//       iVar6 = (**(code **)(*plVar7 + 0x178))(plVar7,*(undefined8 *)(*plVar7 + 0x180));
		//       bVar11 = false;
		//       unaff_s13 = unaff_s13 + (float)iVar5;
		//     }
		//     lVar8 = *(long *)puVar2;
		//     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar18 = fVar18 + unaff_s11 * (float)(int)lVar10;
		//     dVar13 = (double)modf((double)unaff_s13,&stack0x00000008);
		//     if (unaff_s13 < 0.0 == NAN(unaff_s13)) {
		//       if (dVar13 == 0.5) {
		//         fVar14 = (float)in_stack_00000008 + 1.0;
		//         goto code_r0x0071ef14;
		//       }
		//       fVar17 = (float)(int)(unaff_s13 + 0.5);
		//     }
		//     else if (dVar13 == -0.5) {
		//       fVar14 = (float)in_stack_00000008 + -1.0;
		// code_r0x0071ef14:
		//       fVar17 = (float)in_stack_00000008;
		//       if (((long)in_stack_00000008 & 1U) != 0) {
		//         fVar17 = fVar14;
		//       }
		//     }
		//     else {
		//       fVar17 = (float)(int)(unaff_s13 + -0.5);
		//     }
		//     dVar13 = (double)modf((double)fVar18,&stack0x00000008);
		//     if (fVar18 < 0.0 == NAN(fVar18)) {
		//       if (dVar13 == 0.5) {
		//         fVar14 = (float)in_stack_00000008 + 1.0;
		//         goto code_r0x0071ef88;
		//       }
		//       fVar15 = (float)(int)(fVar18 + 0.5);
		//     }
		//     else if (dVar13 == -0.5) {
		//       fVar14 = (float)in_stack_00000008 + -1.0;
		// code_r0x0071ef88:
		//       fVar15 = (float)in_stack_00000008;
		//       if (((long)in_stack_00000008 & 1U) != 0) {
		//         fVar15 = fVar14;
		//       }
		//     }
		//     else {
		//       fVar15 = (float)(int)(fVar18 + -0.5);
		//     }
		//     (**(code **)(*plVar7 + 0x1c8))(fVar17,fVar15,plVar7,*(undefined8 *)(*plVar7 + 0x1d0));
		//     unaff_s13 = unaff_s13 + fVar18 + *(float *)(unaff_x19 + 0x54);
		//   } while( true );
		// }
	}

	// RVA: 0x71F0A8
	private void Btn2_Up(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$Btn2_Up @ 0x71F0A8
		// // void Board__Btn2_Up (Board_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0071f0a8(long *param_1)
		//
		// {
		//   long lVar1;
		//
		//   lVar1 = *param_1;
		//   __cxa_end_catch();
		//   func_0x00d03ef8(&stack0x00000060,*(undefined8 *)PTR_DAT_014231e8);
		//   if (lVar1 != 0) {
		//     FUN_0051e99c(lVar1,0,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0x71F224
	public static bool get_initialized() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$get_initialized @ 0x71F224
		// // bool Board__get_initialized (const MethodInfo* method);
		//
		// void FUN_0071f224(undefined1 *param_1,undefined8 param_2)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined4 uVar4;
		//   undefined4 uVar5;
		//   uint uVar6;
		//   long *plVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   undefined8 uVar10;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   long lVar11;
		//   ulong unaff_x22;
		//   undefined8 *unaff_x23;
		//   undefined8 *unaff_x24;
		//   undefined8 *unaff_x25;
		//   long *unaff_x26;
		//   float fVar12;
		//   float fVar13;
		//   float fVar14;
		//
		//   while( true ) {
		//     plVar7 = (long *)func_0x00d04030(param_1,param_2);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar7 + 0x1b8))(plVar7,*(undefined8 *)(*plVar7 + 0x1c0));
		//     if ((char)plVar7[7] == '\0') {
		//       *(float *)(unaff_x19 + 0x78) = *(float *)(unaff_x19 + 0x78) + *(float *)(plVar7 + 3);
		//       *(float *)(unaff_x19 + 0x7c) = *(float *)(unaff_x19 + 0x7c) + *(float *)((long)plVar7 + 0x1c);
		//       *(int *)(unaff_x19 + 0x68) = *(int *)((long)plVar7 + 0x34) + *(int *)(unaff_x19 + 0x68);
		//     }
		//     else {
		//       if ((unaff_x22 & 1) == 0) {
		//         uVar4 = (**(code **)(*plVar7 + 0x188))(plVar7,*(undefined8 *)(*plVar7 + 400));
		//         if (((*(byte *)(*unaff_x26 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x26 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         iVar3 = func_0x00b98858(unaff_w20,uVar4,0);
		//       }
		//       else {
		//         iVar3 = 0;
		//       }
		//       *(float *)(unaff_x19 + 0x78) =
		//            *(float *)(unaff_x19 + 0x78) +
		//            *(float *)(plVar7 + 3) + *(float *)(unaff_x19 + 0x54) + (float)iVar3;
		//       *(float *)(unaff_x19 + 0x7c) =
		//            *(float *)(unaff_x19 + 0x7c) +
		//            *(float *)((long)plVar7 + 0x1c) + *(float *)(unaff_x19 + 0x54) + (float)iVar3;
		//       unaff_w20 = (**(code **)(*plVar7 + 0x198))(plVar7,*(undefined8 *)(*plVar7 + 0x1a0));
		//       unaff_x22 = 0;
		//       *(int *)(unaff_x19 + 0x68) = *(int *)((long)plVar7 + 0x34) + *(int *)(unaff_x19 + 0x68);
		//     }
		//     uVar8 = func_0x00d03efc(&stack0x00000040,*unaff_x24);
		//     if ((uVar8 & 1) == 0) break;
		//     param_2 = *unaff_x25;
		//     param_1 = &stack0x00000040;
		//   }
		//   func_0x00d03ef8(&stack0x00000040,*(undefined8 *)PTR_DAT_014231e8);
		//   lVar11 = *(long *)(unaff_x19 + 0x48);
		//   *(float *)(unaff_x19 + 0x78) = *(float *)(unaff_x19 + 0x78) - *(float *)(unaff_x19 + 0x54);
		//   *(float *)(unaff_x19 + 0x7c) = *(float *)(unaff_x19 + 0x7c) - *(float *)(unaff_x19 + 0x54);
		//   if (lVar11 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = func_0x00e3bd78(lVar11,*unaff_x23);
		//   if (iVar3 == 0) {
		//     unaff_w20 = 0;
		//     uVar4 = 0;
		//   }
		//   else {
		//     lVar11 = *(long *)(unaff_x19 + 0x48);
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar7 = (long *)func_0x00e3be18(lVar11,0,*(undefined8 *)PTR_DAT_014462e0);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar4 = (**(code **)(*plVar7 + 0x188))(plVar7,*(undefined8 *)(*plVar7 + 400));
		//   }
		//   lVar11 = *(long *)(unaff_x19 + 0x40);
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar9 = FUN_00717aec();
		//   if ((lVar11 == lVar9) && (*(char *)(unaff_x19 + 0x6d) == '\0')) {
		//     fVar14 = 0.0;
		//     fVar13 = 0.0;
		//     *(undefined4 *)(unaff_x19 + 0x88) = uVar4;
		//     *(undefined4 *)(unaff_x19 + 0x8c) = unaff_w20;
		//   }
		//   else {
		//     lVar11 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar11 = FUN_0071e644(lVar11);
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar5 = func_0x00ba3c54(lVar11,0);
		//     lVar11 = *(long *)PTR_DAT_01436900;
		//     if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar11);
		//     }
		//     iVar3 = func_0x00b98858(uVar5,uVar4,0);
		//     lVar11 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar11 = FUN_0071e644(lVar11);
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     fVar13 = (float)iVar3;
		//     uVar10 = func_0x00ba3cc0(lVar11,0);
		//     iVar3 = func_0x00b98858(uVar10,unaff_w20,0);
		//     fVar14 = (float)iVar3;
		//   }
		//   puVar2 = PTR_DAT_01436900;
		//   uVar4 = *(undefined4 *)(unaff_x19 + 0x18);
		//   fVar12 = *(float *)(unaff_x19 + 0x78);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar8 = func_0x00b9884c(uVar4,fVar14 + fVar13 + fVar12,0);
		//   fVar12 = *(float *)(unaff_x19 + 0x1c);
		//   *(int *)(unaff_x19 + 0x18) = (int)uVar8;
		//   if (fVar12 == 0.0) {
		//     iVar3 = *(int *)(unaff_x19 + 0x34);
		//     lVar11 = *(long *)(unaff_x19 + 0x40);
		//     iVar1 = *(int *)(unaff_x19 + 0x68);
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = FUN_0071cd48(lVar11);
		//     uVar8 = (ulong)*(uint *)(unaff_x19 + 0x18);
		//     fVar12 = fVar14 + fVar13 + *(float *)(unaff_x19 + 0x7c);
		//     *(uint *)(unaff_x19 + 0x34) = iVar1 + iVar3 + (uVar6 & 1);
		//     *(float *)(unaff_x19 + 0x1c) = fVar12;
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//   }
		//   if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = func_0x00b9884c(fVar12,uVar8,0);
		//   lVar11 = *(long *)(unaff_x19 + 0x40);
		//   *(undefined4 *)(unaff_x19 + 0x1c) = uVar4;
		//   if (lVar11 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar13 = (float)FUN_00717990(lVar11);
		//   if (fVar13 != 0.0) {
		//     lVar11 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = FUN_00717990(lVar11);
		//     *(undefined4 *)(unaff_x19 + 0x18) = uVar4;
		//     *(undefined4 *)(unaff_x19 + 0x1c) = uVar4;
		//     *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x71F274
	public static void Initialize() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$Initialize @ 0x71F274
		// // void Board__Initialize (const MethodInfo* method);
		//
		// void FUN_0071f274(void)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined4 uVar4;
		//   undefined4 uVar5;
		//   uint uVar6;
		//   ulong uVar7;
		//   long *plVar8;
		//   long lVar9;
		//   undefined8 uVar10;
		//   int in_w8;
		//   int in_w9;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   long lVar11;
		//   ulong unaff_x22;
		//   undefined8 *unaff_x23;
		//   undefined8 *unaff_x24;
		//   undefined8 *unaff_x25;
		//   long *unaff_x26;
		//   float fVar12;
		//   float fVar13;
		//   float fVar14;
		//
		//   do {
		//     *(int *)(unaff_x19 + 0x68) = in_w9 + in_w8;
		//     while( true ) {
		//       uVar7 = func_0x00d03efc(&stack0x00000040,*unaff_x24);
		//       if ((uVar7 & 1) == 0) {
		//         func_0x00d03ef8(&stack0x00000040,*(undefined8 *)PTR_DAT_014231e8);
		//         lVar11 = *(long *)(unaff_x19 + 0x48);
		//         *(float *)(unaff_x19 + 0x78) = *(float *)(unaff_x19 + 0x78) - *(float *)(unaff_x19 + 0x54);
		//         *(float *)(unaff_x19 + 0x7c) = *(float *)(unaff_x19 + 0x7c) - *(float *)(unaff_x19 + 0x54);
		//         if (lVar11 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         iVar3 = func_0x00e3bd78(lVar11,*unaff_x23);
		//         if (iVar3 == 0) {
		//           unaff_w20 = 0;
		//           uVar4 = 0;
		//         }
		//         else {
		//           lVar11 = *(long *)(unaff_x19 + 0x48);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           plVar8 = (long *)func_0x00e3be18(lVar11,0,*(undefined8 *)PTR_DAT_014462e0);
		//           if (plVar8 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           uVar4 = (**(code **)(*plVar8 + 0x188))(plVar8,*(undefined8 *)(*plVar8 + 400));
		//         }
		//         lVar11 = *(long *)(unaff_x19 + 0x40);
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar9 = FUN_00717aec();
		//         if ((lVar11 == lVar9) && (*(char *)(unaff_x19 + 0x6d) == '\0')) {
		//           fVar14 = 0.0;
		//           fVar13 = 0.0;
		//           *(undefined4 *)(unaff_x19 + 0x88) = uVar4;
		//           *(undefined4 *)(unaff_x19 + 0x8c) = unaff_w20;
		//         }
		//         else {
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar11 = FUN_0071e644(lVar11);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           uVar5 = func_0x00ba3c54(lVar11,0);
		//           lVar11 = *(long *)PTR_DAT_01436900;
		//           if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar11);
		//           }
		//           iVar3 = func_0x00b98858(uVar5,uVar4,0);
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar11 = FUN_0071e644(lVar11);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           fVar13 = (float)iVar3;
		//           uVar10 = func_0x00ba3cc0(lVar11,0);
		//           iVar3 = func_0x00b98858(uVar10,unaff_w20,0);
		//           fVar14 = (float)iVar3;
		//         }
		//         puVar2 = PTR_DAT_01436900;
		//         uVar4 = *(undefined4 *)(unaff_x19 + 0x18);
		//         fVar12 = *(float *)(unaff_x19 + 0x78);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar7 = func_0x00b9884c(uVar4,fVar14 + fVar13 + fVar12,0);
		//         fVar12 = *(float *)(unaff_x19 + 0x1c);
		//         *(int *)(unaff_x19 + 0x18) = (int)uVar7;
		//         if (fVar12 == 0.0) {
		//           iVar3 = *(int *)(unaff_x19 + 0x34);
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           iVar1 = *(int *)(unaff_x19 + 0x68);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar6 = FUN_0071cd48(lVar11);
		//           uVar7 = (ulong)*(uint *)(unaff_x19 + 0x18);
		//           fVar12 = fVar14 + fVar13 + *(float *)(unaff_x19 + 0x7c);
		//           *(uint *)(unaff_x19 + 0x34) = iVar1 + iVar3 + (uVar6 & 1);
		//           *(float *)(unaff_x19 + 0x1c) = fVar12;
		//         }
		//         else {
		//           *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//         }
		//         if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar4 = func_0x00b9884c(fVar12,uVar7,0);
		//         lVar11 = *(long *)(unaff_x19 + 0x40);
		//         *(undefined4 *)(unaff_x19 + 0x1c) = uVar4;
		//         if (lVar11 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         fVar13 = (float)FUN_00717990(lVar11);
		//         if (fVar13 != 0.0) {
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar4 = FUN_00717990(lVar11);
		//           *(undefined4 *)(unaff_x19 + 0x18) = uVar4;
		//           *(undefined4 *)(unaff_x19 + 0x1c) = uVar4;
		//           *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//         }
		//         return;
		//       }
		//       plVar8 = (long *)func_0x00d04030(&stack0x00000040,*unaff_x25);
		//       if (plVar8 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*plVar8 + 0x1b8))(plVar8,*(undefined8 *)(*plVar8 + 0x1c0));
		//       if ((char)plVar8[7] == '\0') break;
		//       if ((unaff_x22 & 1) == 0) {
		//         uVar4 = (**(code **)(*plVar8 + 0x188))(plVar8,*(undefined8 *)(*plVar8 + 400));
		//         if (((*(byte *)(*unaff_x26 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x26 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         iVar3 = func_0x00b98858(unaff_w20,uVar4,0);
		//       }
		//       else {
		//         iVar3 = 0;
		//       }
		//       *(float *)(unaff_x19 + 0x78) =
		//            *(float *)(unaff_x19 + 0x78) +
		//            *(float *)(plVar8 + 3) + *(float *)(unaff_x19 + 0x54) + (float)iVar3;
		//       *(float *)(unaff_x19 + 0x7c) =
		//            *(float *)(unaff_x19 + 0x7c) +
		//            *(float *)((long)plVar8 + 0x1c) + *(float *)(unaff_x19 + 0x54) + (float)iVar3;
		//       unaff_w20 = (**(code **)(*plVar8 + 0x198))(plVar8,*(undefined8 *)(*plVar8 + 0x1a0));
		//       unaff_x22 = 0;
		//       *(int *)(unaff_x19 + 0x68) = *(int *)((long)plVar8 + 0x34) + *(int *)(unaff_x19 + 0x68);
		//     }
		//     in_w8 = *(int *)(unaff_x19 + 0x68);
		//     *(float *)(unaff_x19 + 0x78) = *(float *)(unaff_x19 + 0x78) + *(float *)(plVar8 + 3);
		//     *(float *)(unaff_x19 + 0x7c) = *(float *)(unaff_x19 + 0x7c) + *(float *)((long)plVar8 + 0x1c);
		//     in_w9 = *(int *)((long)plVar8 + 0x34);
		//   } while( true );
		// }
	}

	// RVA: 0x71F370
	public static void Login() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$Login @ 0x71F370
		// // void Board__Login (const MethodInfo* method);
		//
		// void FUN_0071f370(void)
		//
		// {
		//   int iVar1;
		//   long unaff_x19;
		//
		//   iVar1 = func_0x00ba3d98();
		//   *(float *)(unaff_x19 + 0x18) = (float)iVar1;
		//   *(float *)(unaff_x19 + 0x1c) = (float)iVar1;
		//   return;
		// }
	}

	// RVA: 0x71F37C
	public static void ShowPanel(string code) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$ShowPanel @ 0x71F37C
		// // void Board__ShowPanel (System_String_o* code, const MethodInfo* method);
		//
		// void FUN_0071f37c(int param_1)
		//
		// {
		//   long unaff_x19;
		//
		//   *(float *)(unaff_x19 + 0x18) = (float)param_1;
		//   *(float *)(unaff_x19 + 0x1c) = (float)param_1;
		//   return;
		// }
	}

	// RVA: 0x71F5C4
	public static void HidePanel() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$HidePanel @ 0x71F5C4
		// // void Board__HidePanel (const MethodInfo* method);
		//
		// void FUN_0071f5c4(void)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined4 uVar4;
		//   undefined4 uVar5;
		//   uint uVar6;
		//   long *plVar7;
		//   long lVar8;
		//   undefined8 uVar9;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   long lVar10;
		//   undefined8 *unaff_x23;
		//   ulong uVar11;
		//   float fVar12;
		//   float fVar13;
		//   float fVar14;
		//
		//   FUN_0051e99c();
		//   lVar10 = *(long *)(unaff_x19 + 0x48);
		//   *(float *)(unaff_x19 + 0x78) = *(float *)(unaff_x19 + 0x78) - *(float *)(unaff_x19 + 0x54);
		//   *(float *)(unaff_x19 + 0x7c) = *(float *)(unaff_x19 + 0x7c) - *(float *)(unaff_x19 + 0x54);
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = func_0x00e3bd78(lVar10,*unaff_x23);
		//   if (iVar3 == 0) {
		//     unaff_w20 = 0;
		//     uVar4 = 0;
		//   }
		//   else {
		//     lVar10 = *(long *)(unaff_x19 + 0x48);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar7 = (long *)func_0x00e3be18(lVar10,0,*(undefined8 *)PTR_DAT_014462e0);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar4 = (**(code **)(*plVar7 + 0x188))(plVar7,*(undefined8 *)(*plVar7 + 400));
		//   }
		//   lVar10 = *(long *)(unaff_x19 + 0x40);
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar8 = FUN_00717aec();
		//   if ((lVar10 == lVar8) && (*(char *)(unaff_x19 + 0x6d) == '\0')) {
		//     fVar14 = 0.0;
		//     fVar13 = 0.0;
		//     *(undefined4 *)(unaff_x19 + 0x88) = uVar4;
		//     *(undefined4 *)(unaff_x19 + 0x8c) = unaff_w20;
		//   }
		//   else {
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar10 = FUN_0071e644(lVar10);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar5 = func_0x00ba3c54(lVar10,0);
		//     lVar10 = *(long *)PTR_DAT_01436900;
		//     if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar10);
		//     }
		//     iVar3 = func_0x00b98858(uVar5,uVar4,0);
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar10 = FUN_0071e644(lVar10);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     fVar13 = (float)iVar3;
		//     uVar9 = func_0x00ba3cc0(lVar10,0);
		//     iVar3 = func_0x00b98858(uVar9,unaff_w20,0);
		//     fVar14 = (float)iVar3;
		//   }
		//   puVar2 = PTR_DAT_01436900;
		//   uVar4 = *(undefined4 *)(unaff_x19 + 0x18);
		//   fVar12 = *(float *)(unaff_x19 + 0x78);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar11 = func_0x00b9884c(uVar4,fVar14 + fVar13 + fVar12,0);
		//   fVar12 = *(float *)(unaff_x19 + 0x1c);
		//   *(int *)(unaff_x19 + 0x18) = (int)uVar11;
		//   if (fVar12 == 0.0) {
		//     iVar3 = *(int *)(unaff_x19 + 0x34);
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     iVar1 = *(int *)(unaff_x19 + 0x68);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = FUN_0071cd48(lVar10);
		//     uVar11 = (ulong)*(uint *)(unaff_x19 + 0x18);
		//     fVar12 = fVar14 + fVar13 + *(float *)(unaff_x19 + 0x7c);
		//     *(uint *)(unaff_x19 + 0x34) = iVar1 + iVar3 + (uVar6 & 1);
		//     *(float *)(unaff_x19 + 0x1c) = fVar12;
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//   }
		//   if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = func_0x00b9884c(fVar12,uVar11,0);
		//   lVar10 = *(long *)(unaff_x19 + 0x40);
		//   *(undefined4 *)(unaff_x19 + 0x1c) = uVar4;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar13 = (float)FUN_00717990(lVar10);
		//   if (fVar13 != 0.0) {
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = FUN_00717990(lVar10);
		//     *(undefined4 *)(unaff_x19 + 0x18) = uVar4;
		//     *(undefined4 *)(unaff_x19 + 0x1c) = uVar4;
		//     *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x71F624
	public static void ShowLeaderboard(string code) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$ShowLeaderboard @ 0x71F624
		// // void Board__ShowLeaderboard (System_String_o* code, const MethodInfo* method);
		//
		// void FUN_0071f624(undefined8 *param_1,undefined8 param_2)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   undefined4 uVar3;
		//   undefined4 uVar4;
		//   int iVar5;
		//   uint uVar6;
		//   long *plVar7;
		//   long lVar8;
		//   undefined8 uVar9;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   long lVar10;
		//   ulong uVar11;
		//   float fVar12;
		//   float fVar13;
		//   float fVar14;
		//
		//   plVar7 = (long *)func_0x00e3be18(param_2,0,*param_1);
		//   if (plVar7 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   uVar3 = (**(code **)(*plVar7 + 0x188))(plVar7,*(undefined8 *)(*plVar7 + 400));
		//   lVar10 = *(long *)(unaff_x19 + 0x40);
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar8 = FUN_00717aec();
		//   if ((lVar10 == lVar8) && (*(char *)(unaff_x19 + 0x6d) == '\0')) {
		//     fVar14 = 0.0;
		//     fVar13 = 0.0;
		//     *(undefined4 *)(unaff_x19 + 0x88) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x8c) = unaff_w20;
		//   }
		//   else {
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar10 = FUN_0071e644(lVar10);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar4 = func_0x00ba3c54(lVar10,0);
		//     lVar10 = *(long *)PTR_DAT_01436900;
		//     if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar10);
		//     }
		//     iVar5 = func_0x00b98858(uVar4,uVar3,0);
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar10 = FUN_0071e644(lVar10);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     fVar13 = (float)iVar5;
		//     uVar9 = func_0x00ba3cc0(lVar10,0);
		//     iVar5 = func_0x00b98858(uVar9,unaff_w20,0);
		//     fVar14 = (float)iVar5;
		//   }
		//   puVar2 = PTR_DAT_01436900;
		//   uVar3 = *(undefined4 *)(unaff_x19 + 0x18);
		//   fVar12 = *(float *)(unaff_x19 + 0x78);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar11 = func_0x00b9884c(uVar3,fVar14 + fVar13 + fVar12,0);
		//   fVar12 = *(float *)(unaff_x19 + 0x1c);
		//   *(int *)(unaff_x19 + 0x18) = (int)uVar11;
		//   if (fVar12 == 0.0) {
		//     iVar5 = *(int *)(unaff_x19 + 0x34);
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     iVar1 = *(int *)(unaff_x19 + 0x68);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = FUN_0071cd48(lVar10);
		//     uVar11 = (ulong)*(uint *)(unaff_x19 + 0x18);
		//     fVar12 = fVar14 + fVar13 + *(float *)(unaff_x19 + 0x7c);
		//     *(uint *)(unaff_x19 + 0x34) = iVar1 + iVar5 + (uVar6 & 1);
		//     *(float *)(unaff_x19 + 0x1c) = fVar12;
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//   }
		//   if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = func_0x00b9884c(fVar12,uVar11,0);
		//   lVar10 = *(long *)(unaff_x19 + 0x40);
		//   *(undefined4 *)(unaff_x19 + 0x1c) = uVar3;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar13 = (float)FUN_00717990(lVar10);
		//   if (fVar13 != 0.0) {
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_00717990(lVar10);
		//     *(undefined4 *)(unaff_x19 + 0x18) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x1c) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x71F6CC
	public static void PostScore(string code, int score, Action callback) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$PostScore @ 0x71F6CC
		// // void Board__PostScore (System_String_o* code, int32_t score, System_Action_o* callback, const MethodInfo* method);
		//
		// void FUN_0071f6cc(long *param_1,undefined4 param_2)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   int iVar5;
		//   uint uVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   undefined4 unaff_w21;
		//   ulong uVar9;
		//   undefined4 uVar10;
		//   float fVar11;
		//
		//   lVar8 = *param_1;
		//   if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar8);
		//   }
		//   iVar4 = func_0x00b98858(param_2,unaff_w21,0);
		//   lVar8 = *(long *)(unaff_x19 + 0x40);
		//   if (lVar8 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar8 = FUN_0071e644(lVar8);
		//   if (lVar8 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   uVar7 = func_0x00ba3cc0(lVar8,0);
		//   iVar5 = func_0x00b98858(uVar7,unaff_w20,0);
		//   puVar3 = PTR_DAT_01436900;
		//   uVar10 = *(undefined4 *)(unaff_x19 + 0x18);
		//   fVar11 = *(float *)(unaff_x19 + 0x78);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar9 = func_0x00b9884c(uVar10,(float)iVar5 + (float)iVar4 + fVar11,0);
		//   fVar11 = *(float *)(unaff_x19 + 0x1c);
		//   *(int *)(unaff_x19 + 0x18) = (int)uVar9;
		//   if (fVar11 == 0.0) {
		//     iVar1 = *(int *)(unaff_x19 + 0x34);
		//     lVar8 = *(long *)(unaff_x19 + 0x40);
		//     iVar2 = *(int *)(unaff_x19 + 0x68);
		//     if (lVar8 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = FUN_0071cd48(lVar8);
		//     uVar9 = (ulong)*(uint *)(unaff_x19 + 0x18);
		//     fVar11 = (float)iVar5 + (float)iVar4 + *(float *)(unaff_x19 + 0x7c);
		//     *(uint *)(unaff_x19 + 0x34) = iVar2 + iVar1 + (uVar6 & 1);
		//     *(float *)(unaff_x19 + 0x1c) = fVar11;
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//   }
		//   if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar10 = func_0x00b9884c(fVar11,uVar9,0);
		//   lVar8 = *(long *)(unaff_x19 + 0x40);
		//   *(undefined4 *)(unaff_x19 + 0x1c) = uVar10;
		//   if (lVar8 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar11 = (float)FUN_00717990(lVar8);
		//   if (fVar11 != 0.0) {
		//     lVar8 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar8 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = FUN_00717990(lVar8);
		//     *(undefined4 *)(unaff_x19 + 0x18) = uVar10;
		//     *(undefined4 *)(unaff_x19 + 0x1c) = uVar10;
		//     *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x71F7B0
	public static void PostAchievement(string code, Action callback) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$PostAchievement @ 0x71F7B0
		// // void Board__PostAchievement (System_String_o* code, System_Action_o* callback, const MethodInfo* method);
		//
		// void FUN_0071f7b0(void)
		//
		// {
		//   uint uVar1;
		//   long unaff_x19;
		//   long lVar2;
		//   long *unaff_x21;
		//   int unaff_w22;
		//   int unaff_w23;
		//   undefined4 uVar3;
		//   float fVar4;
		//   float unaff_s10;
		//   float unaff_s11;
		//
		//   uVar1 = FUN_0071cd48();
		//   uVar3 = *(undefined4 *)(unaff_x19 + 0x18);
		//   fVar4 = unaff_s11 + unaff_s10 + *(float *)(unaff_x19 + 0x7c);
		//   *(uint *)(unaff_x19 + 0x34) = unaff_w23 + unaff_w22 + (uVar1 & 1);
		//   *(float *)(unaff_x19 + 0x1c) = fVar4;
		//   if (((*(byte *)(*unaff_x21 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x21 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = func_0x00b9884c(fVar4,uVar3,0);
		//   lVar2 = *(long *)(unaff_x19 + 0x40);
		//   *(undefined4 *)(unaff_x19 + 0x1c) = uVar3;
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar4 = (float)FUN_00717990(lVar2);
		//   if (fVar4 != 0.0) {
		//     lVar2 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_00717990(lVar2);
		//     *(undefined4 *)(unaff_x19 + 0x18) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x1c) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x71F478
	private static void AnimateBtn(float startTime, BitControl btn) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$AnimateBtn @ 0x71F478
		// // void Board__AnimateBtn (float startTime, BitControl_o* btn, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x0071f420) */
		//
		// void FUN_0071f478(void)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   uint uVar4;
		//   undefined8 uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   long *unaff_x22;
		//   long lVar8;
		//   undefined4 unaff_w23;
		//   undefined8 *unaff_x24;
		//   undefined8 *unaff_x25;
		//   long *unaff_x26;
		//   undefined4 uVar9;
		//   float fVar10;
		//   float fVar11;
		//   float fVar12;
		//
		//   do {
		//     uVar5 = (**(code **)(*unaff_x22 + 0x198))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x1a0));
		//     unaff_w20 = func_0x00b98840(uVar5,unaff_w20,0);
		//     lVar8 = unaff_x22[3];
		//     uVar9 = *(undefined4 *)(unaff_x19 + 0x78);
		//     if (((*(byte *)(*unaff_x26 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x26 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar9 = func_0x00b9884c((int)lVar8,uVar9,0);
		//     *(undefined4 *)(unaff_x19 + 0x78) = uVar9;
		//     uVar9 = func_0x00b9884c(*(undefined4 *)((long)unaff_x22 + 0x1c),
		//                             *(undefined4 *)(unaff_x19 + 0x7c),0);
		//     *(undefined4 *)(unaff_x19 + 0x7c) = uVar9;
		//     do {
		//       *(int *)(unaff_x19 + 0x68) = *(int *)((long)unaff_x22 + 0x34) + *(int *)(unaff_x19 + 0x68);
		//       uVar6 = func_0x00d03efc(&stack0x00000020,*unaff_x24);
		//       if ((uVar6 & 1) == 0) {
		//         func_0x00d03ef8(&stack0x00000020,*(undefined8 *)PTR_DAT_014231e8);
		//         lVar8 = *(long *)(unaff_x19 + 0x40);
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar7 = FUN_00717aec();
		//         if ((lVar8 == lVar7) && (*(char *)(unaff_x19 + 0x6d) == '\0')) {
		//           fVar12 = 0.0;
		//           fVar11 = 0.0;
		//           *(undefined4 *)(unaff_x19 + 0x88) = unaff_w23;
		//           *(undefined4 *)(unaff_x19 + 0x8c) = unaff_w20;
		//         }
		//         else {
		//           lVar8 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar8 = FUN_0071e644(lVar8);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           uVar9 = func_0x00ba3c54(lVar8,0);
		//           lVar8 = *(long *)PTR_DAT_01436900;
		//           if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar8);
		//           }
		//           iVar3 = func_0x00b98858(uVar9,unaff_w23,0);
		//           lVar8 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar8 = FUN_0071e644(lVar8);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           fVar11 = (float)iVar3;
		//           uVar5 = func_0x00ba3cc0(lVar8,0);
		//           iVar3 = func_0x00b98858(uVar5,unaff_w20,0);
		//           fVar12 = (float)iVar3;
		//         }
		//         puVar2 = PTR_DAT_01436900;
		//         uVar9 = *(undefined4 *)(unaff_x19 + 0x18);
		//         fVar10 = *(float *)(unaff_x19 + 0x78);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar6 = func_0x00b9884c(uVar9,fVar12 + fVar11 + fVar10,0);
		//         fVar10 = *(float *)(unaff_x19 + 0x1c);
		//         *(int *)(unaff_x19 + 0x18) = (int)uVar6;
		//         if (fVar10 == 0.0) {
		//           iVar3 = *(int *)(unaff_x19 + 0x34);
		//           lVar8 = *(long *)(unaff_x19 + 0x40);
		//           iVar1 = *(int *)(unaff_x19 + 0x68);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar4 = FUN_0071cd48(lVar8);
		//           uVar6 = (ulong)*(uint *)(unaff_x19 + 0x18);
		//           fVar10 = fVar12 + fVar11 + *(float *)(unaff_x19 + 0x7c);
		//           *(uint *)(unaff_x19 + 0x34) = iVar1 + iVar3 + (uVar4 & 1);
		//           *(float *)(unaff_x19 + 0x1c) = fVar10;
		//         }
		//         else {
		//           *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//         }
		//         if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar9 = func_0x00b9884c(fVar10,uVar6,0);
		//         lVar8 = *(long *)(unaff_x19 + 0x40);
		//         *(undefined4 *)(unaff_x19 + 0x1c) = uVar9;
		//         if (lVar8 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         fVar11 = (float)FUN_00717990(lVar8);
		//         if (fVar11 != 0.0) {
		//           lVar8 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar9 = FUN_00717990(lVar8);
		//           *(undefined4 *)(unaff_x19 + 0x18) = uVar9;
		//           *(undefined4 *)(unaff_x19 + 0x1c) = uVar9;
		//           *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//         }
		//         return;
		//       }
		//       unaff_x22 = (long *)func_0x00d04030(&stack0x00000020,*unaff_x25);
		//       if (unaff_x22 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*unaff_x22 + 0x1b8))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x1c0));
		//     } while ((char)unaff_x22[7] == '\0');
		//     uVar9 = (**(code **)(*unaff_x22 + 0x188))(unaff_x22,*(undefined8 *)(*unaff_x22 + 400));
		//     if (((*(byte *)(*unaff_x26 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x26 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     unaff_w23 = func_0x00b98840(uVar9,unaff_w23,0);
		//   } while( true );
		// }
	}

	// RVA: 0x71F884
	private static string GetLeaderboardId(string code) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$GetLeaderboardId @ 0x71F884
		// // System_String_o* Board__GetLeaderboardId (System_String_o* code, const MethodInfo* method);
		//
		// void FUN_0071f884(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0x71FC2C
	private static string GetAchievementId(string code) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$GetAchievementId @ 0x71FC2C
		// // System_String_o* Board__GetAchievementId (System_String_o* code, const MethodInfo* method);
		//
		// void FUN_0071fc2c(long param_1)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   int iVar5;
		//   int iVar6;
		//   long *plVar7;
		//   ulong uVar8;
		//   uint in_w9;
		//   long unaff_x19;
		//   long lVar9;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   bool bVar10;
		//   float fVar11;
		//   float fVar12;
		//   undefined8 uVar13;
		//   double dVar14;
		//   float unaff_s8;
		//   float fVar15;
		//   undefined4 uVar16;
		//   float fVar17;
		//   undefined4 uVar18;
		//   int iVar19;
		//   float fVar20;
		//   float unaff_s13;
		//   float fVar21;
		//   double in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   double in_stack_00000060;
		//   undefined8 in_stack_00000068;
		//   undefined8 in_stack_00000070;
		//
		//   if (((in_w9 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0(param_1);
		//   }
		//   fVar11 = (float)func_0x00b9884c(0);
		//   lVar9 = *(long *)(unaff_x19 + 0x48);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//     iVar5 = func_0x00e3bd78(0,*unaff_x23);
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     iVar5 = func_0x00e3bd78(lVar9,*unaff_x23);
		//   }
		//   plVar7 = (long *)func_0x00e3be18(lVar9,iVar5 + -1,*unaff_x22);
		//   if (plVar7 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   (**(code **)(*plVar7 + 0x198))(plVar7,*(undefined8 *)(*plVar7 + 0x1a0));
		//   fVar12 = (float)func_0x00b9884c(0);
		//   fVar21 = unaff_s13 + fVar11;
		//   lVar9 = *(long *)(unaff_x19 + 0x48);
		//   fVar15 = *(float *)(unaff_x19 + 0x54);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar5 = func_0x00e3bd78(lVar9,*unaff_x23);
		//   fVar20 = *(float *)(unaff_x19 + 0x78);
		//   fVar17 = *(float *)(unaff_x19 + 0x7c);
		//   fVar11 = (unaff_s8 - (fVar12 + fVar11)) - fVar15 * (float)(iVar5 + -1);
		//   if (fVar20 == fVar17) {
		//     uVar13 = 0;
		//   }
		//   else {
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar13 = func_0x00b98cd4((fVar11 - fVar20) / (fVar17 - fVar20),0,0x3f800000,0);
		//     fVar17 = *(float *)(unaff_x19 + 0x7c);
		//   }
		//   fVar12 = 0.0;
		//   if ((fVar11 != fVar17 && fVar11 < fVar17 == (NAN(fVar11) || NAN(fVar17))) &&
		//      (fVar12 = 0.0, 0 < *(int *)(unaff_x19 + 0x68))) {
		//     fVar12 = (fVar11 - fVar17) / (float)*(int *)(unaff_x19 + 0x68);
		//   }
		//   lVar9 = *(long *)(unaff_x19 + 0x48);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   func_0x00e3ce98(&stack0x00000008,lVar9,*(undefined8 *)PTR_DAT_0144e8c0);
		//   puVar4 = PTR_DAT_01452950;
		//   puVar3 = PTR_DAT_01438828;
		//   puVar2 = PTR_DAT_01436900;
		//   in_stack_00000070 = in_stack_00000018;
		//   iVar5 = 0;
		//   bVar10 = true;
		//   in_stack_00000068 = in_stack_00000010;
		//   in_stack_00000060 = in_stack_00000008;
		//   do {
		//     uVar8 = func_0x00d03efc(&stack0x00000060,*(undefined8 *)puVar3);
		//     if ((uVar8 & 1) == 0) {
		//       func_0x00d03ef8(&stack0x00000060,*(undefined8 *)PTR_DAT_014231e8);
		//       return;
		//     }
		//     plVar7 = (long *)func_0x00d04030(&stack0x00000060,*(undefined8 *)puVar4);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uVar16 = uRam0000000000000018;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       uVar16 = (undefined4)plVar7[3];
		//     }
		//     lVar9 = *(long *)puVar2;
		//     uVar18 = *(undefined4 *)((long)plVar7 + 0x1c);
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar11 = (float)func_0x00b98d28(uVar16,uVar18,uVar13,0);
		//     iVar19 = *(int *)((long)plVar7 + 0x34);
		//     if ((char)plVar7[7] != '\0') {
		//       iVar6 = (**(code **)(*plVar7 + 0x188))(plVar7,*(undefined8 *)(*plVar7 + 400));
		//       iVar1 = 0;
		//       if (!bVar10) {
		//         iVar1 = iVar6;
		//       }
		//       iVar6 = iVar5;
		//       if (iVar5 <= iVar1) {
		//         iVar6 = iVar1;
		//       }
		//       iVar5 = (**(code **)(*plVar7 + 0x198))(plVar7,*(undefined8 *)(*plVar7 + 0x1a0));
		//       bVar10 = false;
		//       fVar21 = fVar21 + (float)iVar6;
		//     }
		//     lVar9 = *(long *)puVar2;
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar11 = fVar11 + fVar12 * (float)iVar19;
		//     dVar14 = (double)modf((double)fVar21,&stack0x00000008);
		//     if (fVar21 < 0.0 == NAN(fVar21)) {
		//       if (dVar14 == 0.5) {
		//         fVar15 = (float)in_stack_00000008 + 1.0;
		//         goto code_r0x007200cc;
		//       }
		//       fVar17 = (float)(int)(fVar21 + 0.5);
		//     }
		//     else if (dVar14 == -0.5) {
		//       fVar15 = (float)in_stack_00000008 + -1.0;
		// code_r0x007200cc:
		//       fVar17 = (float)in_stack_00000008;
		//       if (((long)in_stack_00000008 & 1U) != 0) {
		//         fVar17 = fVar15;
		//       }
		//     }
		//     else {
		//       fVar17 = (float)(int)(fVar21 + -0.5);
		//     }
		//     dVar14 = (double)modf((double)fVar11,&stack0x00000008);
		//     if (fVar11 < 0.0 == NAN(fVar11)) {
		//       if (dVar14 == 0.5) {
		//         fVar15 = (float)in_stack_00000008 + 1.0;
		//         goto code_r0x00720140;
		//       }
		//       fVar20 = (float)(int)(fVar11 + 0.5);
		//     }
		//     else if (dVar14 == -0.5) {
		//       fVar15 = (float)in_stack_00000008 + -1.0;
		// code_r0x00720140:
		//       fVar20 = (float)in_stack_00000008;
		//       if (((long)in_stack_00000008 & 1U) != 0) {
		//         fVar20 = fVar15;
		//       }
		//     }
		//     else {
		//       fVar20 = (float)(int)(fVar11 + -0.5);
		//     }
		//     (**(code **)(*plVar7 + 0x1d8))(fVar17,fVar20,plVar7,*(undefined8 *)(*plVar7 + 0x1e0));
		//     fVar21 = fVar21 + fVar11 + *(float *)(unaff_x19 + 0x54);
		//   } while( true );
		// }
	}

	// RVA: 0x71FF8C
	private static bool CheckConnection() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$CheckConnection @ 0x71FF8C
		// // bool Board__CheckConnection (const MethodInfo* method);
		//
		// void FUN_0071ff8c(undefined8 param_1)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   int iVar3;
		//   long *plVar4;
		//   ulong uVar5;
		//   long unaff_x19;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   long *unaff_x25;
		//   bool bVar6;
		//   float fVar7;
		//   double dVar8;
		//   float fVar9;
		//   float fVar10;
		//   undefined4 uVar11;
		//   float fVar12;
		//   undefined4 uVar13;
		//   int iVar14;
		//   float unaff_s11;
		//   float unaff_s13;
		//   double in_stack_00000008;
		//   undefined8 uStack0000000000000060;
		//
		//   iVar3 = 0;
		//   bVar6 = true;
		//   uStack0000000000000060 = param_1;
		//   do {
		//     uVar5 = func_0x00d03efc(&stack0x00000060,*unaff_x22);
		//     if ((uVar5 & 1) == 0) {
		//       func_0x00d03ef8(&stack0x00000060,*(undefined8 *)PTR_DAT_014231e8);
		//       return;
		//     }
		//     plVar4 = (long *)func_0x00d04030(&stack0x00000060,*unaff_x23);
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uVar11 = uRam0000000000000018;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       uVar11 = (undefined4)plVar4[3];
		//     }
		//     uVar13 = *(undefined4 *)((long)plVar4 + 0x1c);
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar7 = (float)func_0x00b98d28(uVar11,uVar13,0);
		//     iVar14 = *(int *)((long)plVar4 + 0x34);
		//     if ((char)plVar4[7] != '\0') {
		//       iVar2 = (**(code **)(*plVar4 + 0x188))(plVar4,*(undefined8 *)(*plVar4 + 400));
		//       iVar1 = 0;
		//       if (!bVar6) {
		//         iVar1 = iVar2;
		//       }
		//       iVar2 = iVar3;
		//       if (iVar3 <= iVar1) {
		//         iVar2 = iVar1;
		//       }
		//       iVar3 = (**(code **)(*plVar4 + 0x198))(plVar4,*(undefined8 *)(*plVar4 + 0x1a0));
		//       bVar6 = false;
		//       unaff_s13 = unaff_s13 + (float)iVar2;
		//     }
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar7 = fVar7 + unaff_s11 * (float)iVar14;
		//     dVar8 = (double)modf((double)unaff_s13,&stack0x00000008);
		//     if (unaff_s13 < 0.0 == NAN(unaff_s13)) {
		//       if (dVar8 == 0.5) {
		//         fVar9 = (float)in_stack_00000008 + 1.0;
		//         goto code_r0x007200cc;
		//       }
		//       fVar12 = (float)(int)(unaff_s13 + 0.5);
		//     }
		//     else if (dVar8 == -0.5) {
		//       fVar9 = (float)in_stack_00000008 + -1.0;
		// code_r0x007200cc:
		//       fVar12 = (float)in_stack_00000008;
		//       if (((long)in_stack_00000008 & 1U) != 0) {
		//         fVar12 = fVar9;
		//       }
		//     }
		//     else {
		//       fVar12 = (float)(int)(unaff_s13 + -0.5);
		//     }
		//     dVar8 = (double)modf((double)fVar7,&stack0x00000008);
		//     if (fVar7 < 0.0 == NAN(fVar7)) {
		//       if (dVar8 == 0.5) {
		//         fVar9 = (float)in_stack_00000008 + 1.0;
		//         goto code_r0x00720140;
		//       }
		//       fVar10 = (float)(int)(fVar7 + 0.5);
		//     }
		//     else if (dVar8 == -0.5) {
		//       fVar9 = (float)in_stack_00000008 + -1.0;
		// code_r0x00720140:
		//       fVar10 = (float)in_stack_00000008;
		//       if (((long)in_stack_00000008 & 1U) != 0) {
		//         fVar10 = fVar9;
		//       }
		//     }
		//     else {
		//       fVar10 = (float)(int)(fVar7 + -0.5);
		//     }
		//     (**(code **)(*plVar4 + 0x1d8))(fVar12,fVar10,plVar4,*(undefined8 *)(*plVar4 + 0x1e0));
		//     unaff_s13 = unaff_s13 + fVar7 + *(float *)(unaff_x19 + 0x54);
		//   } while( true );
		// }
	}

	// RVA: 0x71EECC
	private static void DoRequest(Action callback, bool showErrors) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$DoRequest @ 0x71EECC
		// // void Board__DoRequest (System_Action_o* callback, bool showErrors, const MethodInfo* method);
		//
		// void FUN_0071eecc(double param_1)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   long unaff_x19;
		//   int unaff_w20;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   undefined4 *unaff_x24;
		//   long *unaff_x25;
		//   ulong unaff_x26;
		//   double dVar5;
		//   float fVar6;
		//   float fVar7;
		//   undefined4 uVar8;
		//   float fVar9;
		//   undefined4 uVar10;
		//   float unaff_s10;
		//   float unaff_s11;
		//   double unaff_d12;
		//   float unaff_s13;
		//   float unaff_s14;
		//   double unaff_d15;
		//   double in_stack_00000008;
		//
		//   do {
		//     dVar5 = (double)modf(param_1,&stack0x00000008);
		//     if (unaff_s13 < 0.0 == NAN(unaff_s13)) {
		//       if (dVar5 == unaff_d15) {
		//         fVar6 = (float)in_stack_00000008 + unaff_s14;
		//         goto code_r0x0071ef14;
		//       }
		//       fVar9 = (float)(int)(unaff_s13 + 0.5);
		//     }
		//     else if (dVar5 == unaff_d12) {
		//       fVar6 = (float)in_stack_00000008 + -1.0;
		// code_r0x0071ef14:
		//       fVar9 = (float)in_stack_00000008;
		//       if (((long)in_stack_00000008 & 1U) != 0) {
		//         fVar9 = fVar6;
		//       }
		//     }
		//     else {
		//       fVar9 = (float)(int)(unaff_s13 + -0.5);
		//     }
		//     dVar5 = (double)modf((double)unaff_s10,&stack0x00000008);
		//     if (unaff_s10 < 0.0 == NAN(unaff_s10)) {
		//       if (dVar5 == unaff_d15) {
		//         fVar6 = (float)in_stack_00000008 + unaff_s14;
		//         goto code_r0x0071ef88;
		//       }
		//       fVar7 = (float)(int)(unaff_s10 + 0.5);
		//     }
		//     else if (dVar5 == unaff_d12) {
		//       fVar6 = (float)in_stack_00000008 + -1.0;
		// code_r0x0071ef88:
		//       fVar7 = (float)in_stack_00000008;
		//       if (((long)in_stack_00000008 & 1U) != 0) {
		//         fVar7 = fVar6;
		//       }
		//     }
		//     else {
		//       fVar7 = (float)(int)(unaff_s10 + -0.5);
		//     }
		//     (**(code **)(*unaff_x21 + 0x1c8))(fVar9,fVar7,unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1d0));
		//     unaff_s13 = unaff_s13 + unaff_s10 + *(float *)(unaff_x19 + 0x54);
		//     uVar4 = func_0x00d03efc(&stack0x00000020,*unaff_x22);
		//     if ((uVar4 & 1) == 0) {
		//       func_0x00d03ef8(&stack0x00000020,*(undefined8 *)PTR_DAT_014231e8);
		//       return;
		//     }
		//     unaff_x21 = (long *)func_0x00d04030(&stack0x00000020,*unaff_x23);
		//     if (unaff_x21 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uVar8 = *unaff_x24;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       uVar8 = (undefined4)unaff_x21[2];
		//     }
		//     uVar10 = *(undefined4 *)((long)unaff_x21 + 0x14);
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar6 = (float)func_0x00b98d28(uVar8,uVar10,0);
		//     lVar2 = unaff_x21[6];
		//     if ((char)unaff_x21[7] != '\0') {
		//       iVar3 = (**(code **)(*unaff_x21 + 0x168))(unaff_x21,*(undefined8 *)(*unaff_x21 + 0x170));
		//       iVar1 = 0;
		//       if ((unaff_x26 & 1) == 0) {
		//         iVar1 = iVar3;
		//       }
		//       iVar3 = unaff_w20;
		//       if (unaff_w20 <= iVar1) {
		//         iVar3 = iVar1;
		//       }
		//       unaff_w20 = (**(code **)(*unaff_x21 + 0x178))(unaff_x21,*(undefined8 *)(*unaff_x21 + 0x180));
		//       unaff_x26 = 0;
		//       unaff_s13 = unaff_s13 + (float)iVar3;
		//     }
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     unaff_s10 = fVar6 + unaff_s11 * (float)(int)lVar2;
		//     param_1 = (double)unaff_s13;
		//   } while( true );
		// }
	}

	// RVA: 0x72003C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Board$$.ctor @ 0x72003C
		// // void Board___ctor (Board_o* __this, const MethodInfo* method);
		//
		// void FUN_0072003c(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   int in_w8;
		//   code *in_x9;
		//   long unaff_x19;
		//   int unaff_w20;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   undefined4 *unaff_x24;
		//   long *unaff_x25;
		//   double dVar3;
		//   float fVar4;
		//   float fVar5;
		//   undefined4 uVar6;
		//   float unaff_s9;
		//   float fVar7;
		//   undefined4 uVar8;
		//   int unaff_s10;
		//   float fVar9;
		//   float unaff_s11;
		//   double unaff_d12;
		//   float unaff_s13;
		//   float unaff_s14;
		//   double unaff_d15;
		//   double in_stack_00000008;
		//
		//   do {
		//     iVar1 = unaff_w20;
		//     if (unaff_w20 <= in_w8) {
		//       iVar1 = in_w8;
		//     }
		//     unaff_w20 = (*in_x9)(unaff_x21,param_2);
		//     unaff_s13 = unaff_s13 + (float)iVar1;
		//     do {
		//       if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       fVar9 = unaff_s9 + unaff_s11 * (float)unaff_s10;
		//       dVar3 = (double)modf((double)unaff_s13,&stack0x00000008);
		//       if (unaff_s13 < 0.0 == NAN(unaff_s13)) {
		//         if (dVar3 == unaff_d15) {
		//           fVar4 = (float)in_stack_00000008 + unaff_s14;
		//           goto code_r0x007200cc;
		//         }
		//         fVar7 = (float)(int)(unaff_s13 + 0.5);
		//       }
		//       else if (dVar3 == unaff_d12) {
		//         fVar4 = (float)in_stack_00000008 + -1.0;
		// code_r0x007200cc:
		//         fVar7 = (float)in_stack_00000008;
		//         if (((long)in_stack_00000008 & 1U) != 0) {
		//           fVar7 = fVar4;
		//         }
		//       }
		//       else {
		//         fVar7 = (float)(int)(unaff_s13 + -0.5);
		//       }
		//       dVar3 = (double)modf((double)fVar9,&stack0x00000008);
		//       if (fVar9 < 0.0 == NAN(fVar9)) {
		//         if (dVar3 == unaff_d15) {
		//           fVar4 = (float)in_stack_00000008 + unaff_s14;
		//           goto code_r0x00720140;
		//         }
		//         fVar5 = (float)(int)(fVar9 + 0.5);
		//       }
		//       else if (dVar3 == unaff_d12) {
		//         fVar4 = (float)in_stack_00000008 + -1.0;
		// code_r0x00720140:
		//         fVar5 = (float)in_stack_00000008;
		//         if (((long)in_stack_00000008 & 1U) != 0) {
		//           fVar5 = fVar4;
		//         }
		//       }
		//       else {
		//         fVar5 = (float)(int)(fVar9 + -0.5);
		//       }
		//       (**(code **)(*unaff_x21 + 0x1d8))(fVar7,fVar5,unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1e0));
		//       unaff_s13 = unaff_s13 + fVar9 + *(float *)(unaff_x19 + 0x54);
		//       uVar2 = func_0x00d03efc(&stack0x00000060,*unaff_x22);
		//       if ((uVar2 & 1) == 0) {
		//         func_0x00d03ef8(&stack0x00000060,*(undefined8 *)PTR_DAT_014231e8);
		//         return;
		//       }
		//       unaff_x21 = (long *)func_0x00d04030(&stack0x00000060,*unaff_x23);
		//       if (unaff_x21 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//         uVar6 = *unaff_x24;
		//         FUN_0051ea2c(0);
		//       }
		//       else {
		//         uVar6 = (undefined4)unaff_x21[3];
		//       }
		//       uVar8 = *(undefined4 *)((long)unaff_x21 + 0x1c);
		//       if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       unaff_s9 = (float)func_0x00b98d28(uVar6,uVar8,0);
		//       unaff_s10 = *(int *)((long)unaff_x21 + 0x34);
		//     } while ((char)unaff_x21[7] == '\0');
		//     in_w8 = (**(code **)(*unaff_x21 + 0x188))(unaff_x21,*(undefined8 *)(*unaff_x21 + 400));
		//     in_x9 = *(code **)(*unaff_x21 + 0x198);
		//     param_2 = *(undefined8 *)(*unaff_x21 + 0x1a0);
		//   } while( true );
		// }
	}
}
