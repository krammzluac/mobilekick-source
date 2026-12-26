// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4074 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.<>c__DisplayClass18_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidRealTimeMultiplayerClient.<>c__DisplayClass18_0
{
	// Fields
	public AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener listenerOnGameThread; // 0x10
	public AndroidRealTimeMultiplayerClient <>4__this; // 0x18
	public string invitationId; // 0x20
	public Action<AndroidJavaObject> <>9__2; // 0x28

	// Methods

	// RVA: 0xA0CE74
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass18_0$$.ctor @ 0xA0CE74
		// // public void .ctor() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a0d1c4) */
		// /* WARNING: Removing unreachable block (ram,0x00a0d168) */
		// /* WARNING: Removing unreachable block (ram,0x00a0d1f0) */
		// /* WARNING: Removing unreachable block (ram,0x00a0cff0) */
		//
		// long FUN_00a0ce74(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 *puVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   undefined8 uVar6;
		//   undefined4 uVar7;
		//   long lVar8;
		//   long lVar9;
		//   uint *puVar10;
		//   int *piVar11;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x28;
		//   long unaff_x29;
		//
		// code_r0x00a0ce74:
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		//   do {
		//     uVar3 = (*(code *)*puVar2)();
		//     if ((uVar3 & 1) == 0) {
		//       lVar8 = 0;
		//       uVar7 = 0x78;
		//       goto LAB_00a0d080;
		//     }
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* try { // try from 00a0ce9c to 00a0cf0b has its CatchHandler @ 00a0d0bc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//       uVar3 = 0;
		//       piVar11 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar11 + -2) == *unaff_x19) {
		//           puVar2 = (undefined8 *)(lVar8 + (ulong)(*piVar11 + 1) * 0x10 + 0x128);
		//           goto LAB_00a0cefc;
		//         }
		//         uVar3 = uVar3 + 1;
		//         piVar11 = piVar11 + 4;
		//       } while (uVar3 < *(ushort *)(lVar8 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_00a0cefc:
		//     plVar4 = (long *)(*(code *)*puVar2)();
		//     if (plVar4 == (long *)0x0) {
		//                     /* try { // try from 00a0cf64 to 00a0cfe7 has its CatchHandler @ 00a0d0b8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = *unaff_x28;
		//                     /* try { // try from 00a0cf14 to 00a0cf47 has its CatchHandler @ 00a0d0b4 */
		//     plVar5 = (long *)FUN_0052cb94(plVar4,lVar8);
		//     if (plVar5 == (long *)0x0) {
		//       FUN_005555dc(unaff_x29 + -0x58,*(undefined8 *)(*plVar4 + 0x40),lVar8);
		//                     /* try { // try from 00a0cf4c to 00a0cf4f has its CatchHandler @ 00a0d09c */
		//       uVar6 = FUN_0051f818(*(undefined8 *)(unaff_x29 + -0x58));
		//                     /* try { // try from 00a0cf50 to 00a0cf5b has its CatchHandler @ 00a0d098 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     lVar8 = *plVar5;
		//     if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//       uVar3 = 0;
		//       puVar10 = (uint *)(*(long *)(lVar8 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar10 + -2) == *unaff_x28) {
		//           puVar2 = (undefined8 *)(lVar8 + (ulong)*puVar10 * 0x10 + 0x128);
		//           goto LAB_00a0cfcc;
		//         }
		//         uVar3 = uVar3 + 1;
		//         puVar10 = puVar10 + 4;
		//       } while (uVar3 < *(ushort *)(lVar8 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(plVar5,*unaff_x28,0);
		// LAB_00a0cfcc:
		//     lVar8 = (*(code *)*puVar2)(plVar5);
		//     if (lVar8 != 0) {
		//       lVar9 = *plVar5;
		//       if ((ulong)*(ushort *)(lVar9 + 0x11e) == 0) goto LAB_00a0d030;
		//       uVar3 = 0;
		//       piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//       break;
		//     }
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar8 + 0x11e) == 0) goto code_r0x00a0ce74;
		//     uVar3 = 0;
		//     puVar10 = (uint *)(*(long *)(lVar8 + 0xb0) + 8);
		//     while (*(long *)(puVar10 + -2) != *unaff_x19) {
		//       uVar3 = uVar3 + 1;
		//       puVar10 = puVar10 + 4;
		//       if (*(ushort *)(lVar8 + 0x11e) <= uVar3) goto code_r0x00a0ce74;
		//     }
		//     puVar2 = (undefined8 *)(lVar8 + (ulong)*puVar10 * 0x10 + 0x128);
		//   } while( true );
		//   while( true ) {
		//     uVar3 = uVar3 + 1;
		//     piVar11 = piVar11 + 4;
		//     if (*(ushort *)(lVar9 + 0x11e) <= uVar3) break;
		//     if (*(long *)(piVar11 + -2) == *unaff_x28) {
		//       puVar2 = (undefined8 *)(lVar9 + (ulong)(*piVar11 + 2) * 0x10 + 0x128);
		//       goto LAB_00a0d064;
		//     }
		//   }
		// LAB_00a0d030:
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar5,*unaff_x28,2);
		// LAB_00a0d064:
		//   uVar6 = (*(code *)*puVar2)(plVar5,puVar2[1]);
		//   *(undefined8 *)(lVar8 + 0x20) = uVar6;
		//   uVar7 = 0x7a;
		// LAB_00a0d080:
		//   **(undefined4 **)(unaff_x29 + -0x68) = uVar7;
		//   puVar1 = PTR_DAT_0142f7e0;
		//                     /* try { // try from 00a0d0f4 to 00a0d0ff has its CatchHandler @ 00a0d218 */
		//   plVar4 = (long *)FUN_0052cb94();
		//   if (plVar4 != (long *)0x0) {
		//     lVar9 = *plVar4;
		//     if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//       uVar3 = 0;
		//       puVar10 = (uint *)(*(long *)(lVar9 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar10 + -2) == *(long *)puVar1) {
		//           puVar2 = (undefined8 *)(lVar9 + (ulong)*puVar10 * 0x10 + 0x128);
		//           goto LAB_00a0d158;
		//         }
		//         uVar3 = uVar3 + 1;
		//         puVar10 = puVar10 + 4;
		//       } while (uVar3 < *(ushort *)(lVar9 + 0x11e));
		//     }
		//                     /* try { // try from 00a0d13c to 00a0d163 has its CatchHandler @ 00a0d21c */
		//     puVar2 = (undefined8 *)FUN_004ebb78(plVar4,*(long *)puVar1,0);
		// LAB_00a0d158:
		//     (*(code *)*puVar2)(plVar4,puVar2[1]);
		//   }
		//   if (*(char *)(unaff_x29 + -0x5c) != '\0') {
		//     thunk_FUN_005529fc(*(undefined8 *)(unaff_x29 + -0x70),0);
		//   }
		//   if (**(int **)(unaff_x29 + -0x68) != 0x7a) {
		//     lVar8 = 0;
		//   }
		//   return lVar8;
		// }
	}

	// RVA: 0xA0CE7C
	internal void <AcceptInvitation>b__0(bool fail) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass18_0$$<AcceptInvitation>b__0 @ 0xA0CE7C
		// // internal void <AcceptInvitation>b__0(bool fail) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a0d1c4) */
		// /* WARNING: Removing unreachable block (ram,0x00a0d168) */
		// /* WARNING: Removing unreachable block (ram,0x00a0d1f0) */
		// /* WARNING: Removing unreachable block (ram,0x00a0cff0) */
		//
		// long FUN_00a0ce7c(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   ulong uVar2;
		//   undefined8 *puVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   undefined8 uVar6;
		//   undefined4 uVar7;
		//   long lVar8;
		//   long lVar9;
		//   uint *in_x11;
		//   uint *puVar10;
		//   int *piVar11;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x28;
		//   long unaff_x29;
		//
		// code_r0x00a0ce7c:
		//   puVar3 = (undefined8 *)(param_1 + (ulong)*in_x11 * 0x10 + 0x128);
		//   do {
		//     uVar2 = (*(code *)*puVar3)();
		//     if ((uVar2 & 1) == 0) {
		//       lVar8 = 0;
		//       uVar7 = 0x78;
		//       goto LAB_00a0d080;
		//     }
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* try { // try from 00a0ce9c to 00a0cf0b has its CatchHandler @ 00a0d0bc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//       uVar2 = 0;
		//       piVar11 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar11 + -2) == *unaff_x19) {
		//           puVar3 = (undefined8 *)(lVar8 + (ulong)(*piVar11 + 1) * 0x10 + 0x128);
		//           goto LAB_00a0cefc;
		//         }
		//         uVar2 = uVar2 + 1;
		//         piVar11 = piVar11 + 4;
		//       } while (uVar2 < *(ushort *)(lVar8 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78();
		// LAB_00a0cefc:
		//     plVar4 = (long *)(*(code *)*puVar3)();
		//     if (plVar4 == (long *)0x0) {
		//                     /* try { // try from 00a0cf64 to 00a0cfe7 has its CatchHandler @ 00a0d0b8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = *unaff_x28;
		//                     /* try { // try from 00a0cf14 to 00a0cf47 has its CatchHandler @ 00a0d0b4 */
		//     plVar5 = (long *)FUN_0052cb94(plVar4,lVar8);
		//     if (plVar5 == (long *)0x0) {
		//       FUN_005555dc(unaff_x29 + -0x58,*(undefined8 *)(*plVar4 + 0x40),lVar8);
		//                     /* try { // try from 00a0cf4c to 00a0cf4f has its CatchHandler @ 00a0d09c */
		//       uVar6 = FUN_0051f818(*(undefined8 *)(unaff_x29 + -0x58));
		//                     /* try { // try from 00a0cf50 to 00a0cf5b has its CatchHandler @ 00a0d098 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     lVar8 = *plVar5;
		//     if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//       uVar2 = 0;
		//       puVar10 = (uint *)(*(long *)(lVar8 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar10 + -2) == *unaff_x28) {
		//           puVar3 = (undefined8 *)(lVar8 + (ulong)*puVar10 * 0x10 + 0x128);
		//           goto LAB_00a0cfcc;
		//         }
		//         uVar2 = uVar2 + 1;
		//         puVar10 = puVar10 + 4;
		//       } while (uVar2 < *(ushort *)(lVar8 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78(plVar5,*unaff_x28,0);
		// LAB_00a0cfcc:
		//     lVar8 = (*(code *)*puVar3)(plVar5);
		//     if (lVar8 != 0) {
		//       lVar9 = *plVar5;
		//       if ((ulong)*(ushort *)(lVar9 + 0x11e) == 0) goto LAB_00a0d030;
		//       uVar2 = 0;
		//       piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//       break;
		//     }
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     param_1 = *unaff_x20;
		//     if ((ulong)*(ushort *)(param_1 + 0x11e) != 0) {
		//       uVar2 = 0;
		//       in_x11 = (uint *)(*(long *)(param_1 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(in_x11 + -2) == *unaff_x19) goto code_r0x00a0ce7c;
		//         uVar2 = uVar2 + 1;
		//         in_x11 = in_x11 + 4;
		//       } while (uVar2 < *(ushort *)(param_1 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78();
		//   } while( true );
		//   while( true ) {
		//     uVar2 = uVar2 + 1;
		//     piVar11 = piVar11 + 4;
		//     if (*(ushort *)(lVar9 + 0x11e) <= uVar2) break;
		//     if (*(long *)(piVar11 + -2) == *unaff_x28) {
		//       puVar3 = (undefined8 *)(lVar9 + (ulong)(*piVar11 + 2) * 0x10 + 0x128);
		//       goto LAB_00a0d064;
		//     }
		//   }
		// LAB_00a0d030:
		//   puVar3 = (undefined8 *)FUN_004ebb78(plVar5,*unaff_x28,2);
		// LAB_00a0d064:
		//   uVar6 = (*(code *)*puVar3)(plVar5,puVar3[1]);
		//   *(undefined8 *)(lVar8 + 0x20) = uVar6;
		//   uVar7 = 0x7a;
		// LAB_00a0d080:
		//   **(undefined4 **)(unaff_x29 + -0x68) = uVar7;
		//   puVar1 = PTR_DAT_0142f7e0;
		//                     /* try { // try from 00a0d0f4 to 00a0d0ff has its CatchHandler @ 00a0d218 */
		//   plVar4 = (long *)FUN_0052cb94();
		//   if (plVar4 != (long *)0x0) {
		//     lVar9 = *plVar4;
		//     if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//       uVar2 = 0;
		//       puVar10 = (uint *)(*(long *)(lVar9 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar10 + -2) == *(long *)puVar1) {
		//           puVar3 = (undefined8 *)(lVar9 + (ulong)*puVar10 * 0x10 + 0x128);
		//           goto LAB_00a0d158;
		//         }
		//         uVar2 = uVar2 + 1;
		//         puVar10 = puVar10 + 4;
		//       } while (uVar2 < *(ushort *)(lVar9 + 0x11e));
		//     }
		//                     /* try { // try from 00a0d13c to 00a0d163 has its CatchHandler @ 00a0d21c */
		//     puVar3 = (undefined8 *)FUN_004ebb78(plVar4,*(long *)puVar1,0);
		// LAB_00a0d158:
		//     (*(code *)*puVar3)(plVar4,puVar3[1]);
		//   }
		//   if (*(char *)(unaff_x29 + -0x5c) != '\0') {
		//     thunk_FUN_005529fc(*(undefined8 *)(unaff_x29 + -0x70),0);
		//   }
		//   if (**(int **)(unaff_x29 + -0x68) != 0x7a) {
		//     lVar8 = 0;
		//   }
		//   return lVar8;
		// }
	}

	// RVA: 0xA0CEAC
	internal void <AcceptInvitation>b__1(Invitation invitation) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass18_0$$<AcceptInvitation>b__1 @ 0xA0CEAC
		// // internal void <AcceptInvitation>b__1(Invitation invitation) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a0d1c4) */
		// /* WARNING: Removing unreachable block (ram,0x00a0d168) */
		// /* WARNING: Removing unreachable block (ram,0x00a0d1f0) */
		// /* WARNING: Removing unreachable block (ram,0x00a0cff0) */
		//
		// long FUN_00a0ceac(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 *puVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   undefined4 uVar6;
		//   long lVar7;
		//   ulong uVar8;
		//   int *piVar9;
		//   uint *puVar10;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long lVar11;
		//   long *unaff_x28;
		//   long unaff_x29;
		//
		//   do {
		//     if ((ulong)*(ushort *)(param_1 + 0x11e) != 0) {
		//       uVar8 = 0;
		//       piVar9 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar9 + -2) == param_3) {
		//           puVar2 = (undefined8 *)(param_1 + (ulong)(*piVar9 + 1) * 0x10 + 0x128);
		//           goto LAB_00a0cefc;
		//         }
		//         uVar8 = uVar8 + 1;
		//         piVar9 = piVar9 + 4;
		//       } while (uVar8 < *(ushort *)(param_1 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_00a0cefc:
		//     plVar3 = (long *)(*(code *)*puVar2)();
		//     if (plVar3 == (long *)0x0) {
		//                     /* try { // try from 00a0cf64 to 00a0cfe7 has its CatchHandler @ 00a0d0b8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar11 = *unaff_x28;
		//                     /* try { // try from 00a0cf14 to 00a0cf47 has its CatchHandler @ 00a0d0b4 */
		//     plVar4 = (long *)FUN_0052cb94(plVar3,lVar11);
		//     if (plVar4 == (long *)0x0) {
		//       FUN_005555dc(unaff_x29 + -0x58,*(undefined8 *)(*plVar3 + 0x40),lVar11);
		//                     /* try { // try from 00a0cf4c to 00a0cf4f has its CatchHandler @ 00a0d09c */
		//       uVar5 = FUN_0051f818(*(undefined8 *)(unaff_x29 + -0x58));
		//                     /* try { // try from 00a0cf50 to 00a0cf5b has its CatchHandler @ 00a0d098 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//     lVar11 = *plVar4;
		//     if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//       uVar8 = 0;
		//       puVar10 = (uint *)(*(long *)(lVar11 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar10 + -2) == *unaff_x28) {
		//           puVar2 = (undefined8 *)(lVar11 + (ulong)*puVar10 * 0x10 + 0x128);
		//           goto LAB_00a0cfcc;
		//         }
		//         uVar8 = uVar8 + 1;
		//         puVar10 = puVar10 + 4;
		//       } while (uVar8 < *(ushort *)(lVar11 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(plVar4,*unaff_x28,0);
		// LAB_00a0cfcc:
		//     lVar11 = (*(code *)*puVar2)(plVar4);
		//     if (lVar11 != 0) {
		//       lVar7 = *plVar4;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) == 0) goto LAB_00a0d030;
		//       uVar8 = 0;
		//       piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//       break;
		//     }
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar11 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//       uVar8 = 0;
		//       puVar10 = (uint *)(*(long *)(lVar11 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar10 + -2) == *unaff_x19) {
		//           puVar2 = (undefined8 *)(lVar11 + (ulong)*puVar10 * 0x10 + 0x128);
		//           goto LAB_00a0ce88;
		//         }
		//         uVar8 = uVar8 + 1;
		//         puVar10 = puVar10 + 4;
		//       } while (uVar8 < *(ushort *)(lVar11 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_00a0ce88:
		//     uVar8 = (*(code *)*puVar2)();
		//     if ((uVar8 & 1) == 0) {
		//       lVar11 = 0;
		//       uVar6 = 0x78;
		//       goto LAB_00a0d080;
		//     }
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     param_1 = *unaff_x20;
		//     param_3 = *unaff_x19;
		//   } while( true );
		//   while( true ) {
		//     uVar8 = uVar8 + 1;
		//     piVar9 = piVar9 + 4;
		//     if (*(ushort *)(lVar7 + 0x11e) <= uVar8) break;
		//     if (*(long *)(piVar9 + -2) == *unaff_x28) {
		//       puVar2 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + 2) * 0x10 + 0x128);
		//       goto LAB_00a0d064;
		//     }
		//   }
		// LAB_00a0d030:
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar4,*unaff_x28,2);
		// LAB_00a0d064:
		//   uVar5 = (*(code *)*puVar2)(plVar4,puVar2[1]);
		//   *(undefined8 *)(lVar11 + 0x20) = uVar5;
		//   uVar6 = 0x7a;
		// LAB_00a0d080:
		//   **(undefined4 **)(unaff_x29 + -0x68) = uVar6;
		//   puVar1 = PTR_DAT_0142f7e0;
		//                     /* try { // try from 00a0d0f4 to 00a0d0ff has its CatchHandler @ 00a0d218 */
		//   plVar3 = (long *)FUN_0052cb94();
		//   if (plVar3 != (long *)0x0) {
		//     lVar7 = *plVar3;
		//     if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//       uVar8 = 0;
		//       puVar10 = (uint *)(*(long *)(lVar7 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar10 + -2) == *(long *)puVar1) {
		//           puVar2 = (undefined8 *)(lVar7 + (ulong)*puVar10 * 0x10 + 0x128);
		//           goto LAB_00a0d158;
		//         }
		//         uVar8 = uVar8 + 1;
		//         puVar10 = puVar10 + 4;
		//       } while (uVar8 < *(ushort *)(lVar7 + 0x11e));
		//     }
		//                     /* try { // try from 00a0d13c to 00a0d163 has its CatchHandler @ 00a0d21c */
		//     puVar2 = (undefined8 *)FUN_004ebb78(plVar3,*(long *)puVar1,0);
		// LAB_00a0d158:
		//     (*(code *)*puVar2)(plVar3,puVar2[1]);
		//   }
		//   if (*(char *)(unaff_x29 + -0x5c) != '\0') {
		//     thunk_FUN_005529fc(*(undefined8 *)(unaff_x29 + -0x70),0);
		//   }
		//   if (**(int **)(unaff_x29 + -0x68) != 0x7a) {
		//     lVar11 = 0;
		//   }
		//   return lVar11;
		// }
	}

	// RVA: 0xA0DC0C
	internal void <AcceptInvitation>b__2(AndroidJavaObject e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass18_0$$<AcceptInvitation>b__2 @ 0xA0DC0C
		// // internal void <AcceptInvitation>b__2(AndroidJavaObject e) { }
		//
		// undefined8 FUN_00a0dc0c(undefined8 param_1)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//
		//   uVar1 = FUN_00bdc26c(*(undefined8 *)PTR_DAT_0145a988,param_1,0);
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01426d00);
		//   FUN_00a0d7d8(uVar2,uVar1);
		//   return uVar2;
		// }
	}
}
