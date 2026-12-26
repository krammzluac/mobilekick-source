// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4073 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.<>c__DisplayClass17_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidRealTimeMultiplayerClient.<>c__DisplayClass17_0
{
	// Fields
	public AndroidRealTimeMultiplayerClient <>4__this; // 0x10
	public AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener listenerOnGameThread; // 0x18
	public RealTimeMultiplayerListener listener; // 0x20
	public Action <>9__1; // 0x28

	// Methods

	// RVA: 0xA0CCB4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass17_0$$.ctor @ 0xA0CCB4
		// // public void .ctor() { }
		//
		// void FUN_00a0ccb4(undefined8 *param_1)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = thunk_FUN_0052cc84(*param_1);
		//   FUN_009dcac8(uVar1,*(undefined8 *)PTR_DAT_01447a88,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_0144ee90);
		// }
	}

	// RVA: 0xA0CCBC
	internal void <AcceptFromInbox>b__0(UIStatus status, Invitation invitation) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass17_0$$<AcceptFromInbox>b__0 @ 0xA0CCBC
		// // internal void <AcceptFromInbox>b__0(UIStatus status, Invitation invitation) { }
		//
		// void FUN_00a0ccbc(undefined8 param_1)
		//
		// {
		//   FUN_009dcac8(param_1,*(undefined8 *)PTR_DAT_01447a88,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0,*(undefined8 *)PTR_DAT_0144ee90);
		// }
	}

	// RVA: 0xA0CE44
	internal void <AcceptFromInbox>b__1() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass17_0$$<AcceptFromInbox>b__1 @ 0xA0CE44
		// // internal void <AcceptFromInbox>b__1() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a0d1c4) */
		// /* WARNING: Removing unreachable block (ram,0x00a0d168) */
		// /* WARNING: Removing unreachable block (ram,0x00a0d1f0) */
		// /* WARNING: Removing unreachable block (ram,0x00a0cff0) */
		//
		// long FUN_00a0ce44(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 *puVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   undefined4 uVar6;
		//   long lVar7;
		//   long lVar8;
		//   ulong in_x9;
		//   ulong uVar9;
		//   uint *puVar10;
		//   int *piVar11;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x28;
		//   long unaff_x29;
		//
		//   do {
		//     uVar9 = 0;
		//     puVar10 = (uint *)(*(long *)(param_1 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(puVar10 + -2) == param_3) {
		//         puVar2 = (undefined8 *)(param_1 + (ulong)*puVar10 * 0x10 + 0x128);
		//         goto LAB_00a0ce88;
		//       }
		//       uVar9 = uVar9 + 1;
		//       puVar10 = puVar10 + 4;
		//     } while (uVar9 < in_x9);
		//     do {
		//       puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_00a0ce88:
		//       uVar9 = (*(code *)*puVar2)();
		//       if ((uVar9 & 1) == 0) {
		//         lVar7 = 0;
		//         uVar6 = 0x78;
		//         goto LAB_00a0d080;
		//       }
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* try { // try from 00a0ce9c to 00a0cf0b has its CatchHandler @ 00a0d0bc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar7 = *unaff_x20;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//         uVar9 = 0;
		//         piVar11 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar11 + -2) == *unaff_x19) {
		//             puVar2 = (undefined8 *)(lVar7 + (ulong)(*piVar11 + 1) * 0x10 + 0x128);
		//             goto LAB_00a0cefc;
		//           }
		//           uVar9 = uVar9 + 1;
		//           piVar11 = piVar11 + 4;
		//         } while (uVar9 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_00a0cefc:
		//       plVar3 = (long *)(*(code *)*puVar2)();
		//       if (plVar3 == (long *)0x0) {
		//                     /* try { // try from 00a0cf64 to 00a0cfe7 has its CatchHandler @ 00a0d0b8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar7 = *unaff_x28;
		//                     /* try { // try from 00a0cf14 to 00a0cf47 has its CatchHandler @ 00a0d0b4 */
		//       plVar4 = (long *)FUN_0052cb94(plVar3,lVar7);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_005555dc(unaff_x29 + -0x58,*(undefined8 *)(*plVar3 + 0x40),lVar7);
		//                     /* try { // try from 00a0cf4c to 00a0cf4f has its CatchHandler @ 00a0d09c */
		//         uVar5 = FUN_0051f818(*(undefined8 *)(unaff_x29 + -0x58));
		//                     /* try { // try from 00a0cf50 to 00a0cf5b has its CatchHandler @ 00a0d098 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       lVar7 = *plVar4;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//         uVar9 = 0;
		//         puVar10 = (uint *)(*(long *)(lVar7 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(puVar10 + -2) == *unaff_x28) {
		//             puVar2 = (undefined8 *)(lVar7 + (ulong)*puVar10 * 0x10 + 0x128);
		//             goto LAB_00a0cfcc;
		//           }
		//           uVar9 = uVar9 + 1;
		//           puVar10 = puVar10 + 4;
		//         } while (uVar9 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       puVar2 = (undefined8 *)FUN_004ebb78(plVar4,*unaff_x28,0);
		// LAB_00a0cfcc:
		//       lVar7 = (*(code *)*puVar2)(plVar4);
		//       if (lVar7 != 0) {
		//         lVar8 = *plVar4;
		//         if ((ulong)*(ushort *)(lVar8 + 0x11e) == 0) goto LAB_00a0d030;
		//         uVar9 = 0;
		//         piVar11 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//         goto LAB_00a0d014;
		//       }
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       param_1 = *unaff_x20;
		//       param_3 = *unaff_x19;
		//       in_x9 = (ulong)*(ushort *)(param_1 + 0x11e);
		//     } while (in_x9 == 0);
		//   } while( true );
		//   while( true ) {
		//     uVar9 = uVar9 + 1;
		//     piVar11 = piVar11 + 4;
		//     if (*(ushort *)(lVar8 + 0x11e) <= uVar9) break;
		// LAB_00a0d014:
		//     if (*(long *)(piVar11 + -2) == *unaff_x28) {
		//       puVar2 = (undefined8 *)(lVar8 + (ulong)(*piVar11 + 2) * 0x10 + 0x128);
		//       goto LAB_00a0d064;
		//     }
		//   }
		// LAB_00a0d030:
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar4,*unaff_x28,2);
		// LAB_00a0d064:
		//   uVar5 = (*(code *)*puVar2)(plVar4,puVar2[1]);
		//   *(undefined8 *)(lVar7 + 0x20) = uVar5;
		//   uVar6 = 0x7a;
		// LAB_00a0d080:
		//   **(undefined4 **)(unaff_x29 + -0x68) = uVar6;
		//   puVar1 = PTR_DAT_0142f7e0;
		//                     /* try { // try from 00a0d0f4 to 00a0d0ff has its CatchHandler @ 00a0d218 */
		//   plVar3 = (long *)FUN_0052cb94();
		//   if (plVar3 != (long *)0x0) {
		//     lVar8 = *plVar3;
		//     if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//       uVar9 = 0;
		//       puVar10 = (uint *)(*(long *)(lVar8 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar10 + -2) == *(long *)puVar1) {
		//           puVar2 = (undefined8 *)(lVar8 + (ulong)*puVar10 * 0x10 + 0x128);
		//           goto LAB_00a0d158;
		//         }
		//         uVar9 = uVar9 + 1;
		//         puVar10 = puVar10 + 4;
		//       } while (uVar9 < *(ushort *)(lVar8 + 0x11e));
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
		//     lVar7 = 0;
		//   }
		//   return lVar7;
		// }
	}
}
