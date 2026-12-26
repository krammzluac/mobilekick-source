// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3894 | Namespace: (global) | Type: Dialog.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class Dialog.<>c
{
	// Fields
	public static readonly Dialog.<>c <>9; // 0x0
	public static JQEvent <>9__4_3; // 0x8
	public static JQEvent <>9__4_2; // 0x10
	public static MouseClickEventHandler <>9__4_0; // 0x18
	public static MouseClickEventHandler <>9__4_1; // 0x20
	public static JQEvent <>9__7_0; // 0x28
	public static JQEvent <>9__7_1; // 0x30

	// Methods

	// RVA: 0x728F30
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Dialog.<>c$$.cctor @ 0x728F30
		// // private static void .cctor() { }
		//
		// void FUN_00728f30(long param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x00728f40. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(param_1 + 0x198))(param_2,*(undefined8 *)(param_1 + 0x1a0));
		//   return;
		// }
	}

	// RVA: 0x728F94
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Dialog.<>c$$.ctor @ 0x728F94
		// // public void .ctor() { }
		//
		// void FUN_00728f94(void)
		//
		// {
		//   undefined1 in_w8;
		//   long unaff_x19;
		//
		//   *(undefined1 *)(unaff_x19 + 0x2b) = in_w8;
		//   return;
		// }
	}

	// RVA: 0x728F9C
	internal void <OnStart>b__4_0(object <p0>, MouseEventArgs <p1>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Dialog.<>c$$<OnStart>b__4_0 @ 0x728F9C
		// // internal void <OnStart>b__4_0(object <p0>, MouseEventArgs <p1>) { }
		//
		// void FUN_00728f9c(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x7290A0
	internal void <OnStart>b__4_2(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Dialog.<>c$$<OnStart>b__4_2 @ 0x7290A0
		// // internal void <OnStart>b__4_2(BitControl <p0>) { }
		//
		// void FUN_007290a0(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   long *unaff_x19;
		//   long lVar1;
		//   undefined4 uVar2;
		//   undefined8 uVar3;
		//
		//   lVar1 = unaff_x19[4];
		//   uVar3 = (**(code **)(*unaff_x19 + 0x168))();
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_007245b0(uVar3,param_2,param_3,param_4,lVar1,unaff_x19[7],(int)unaff_x19[10]);
		//   *(undefined4 *)((long)unaff_x19 + 0x5c) = uVar2;
		//   *(int *)(unaff_x19 + 0xc) = (int)param_2;
		//   lVar1 = unaff_x19[4];
		//   uVar3 = (**(code **)(*unaff_x19 + 0x168))();
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_007245b0(uVar3,param_2,param_3,param_4,lVar1,unaff_x19[7],
		//                        *(undefined4 *)((long)unaff_x19 + 0x54));
		//   *(undefined4 *)((long)unaff_x19 + 100) = uVar2;
		//   *(int *)(unaff_x19 + 0xd) = (int)param_2;
		//   *(undefined1 *)((long)unaff_x19 + 0x29) = 0;
		//   return;
		// }
	}

	// RVA: 0x7291A4
	internal void <OnStart>b__4_3(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Dialog.<>c$$<OnStart>b__4_3 @ 0x7291A4
		// // internal void <OnStart>b__4_3(BitControl <p0>) { }
		//
		// void FUN_007291a4(void)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//
		//   puVar1 = PTR_DAT_0145f218;
		//   if (**(long **)(*(long *)PTR_DAT_0145f218 + 0xb8) != 0) {
		//     return;
		//   }
		//   uVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014415a8);
		//   FUN_00da92bc(uVar3,*(undefined8 *)PTR_DAT_01438368);
		//   **(undefined8 **)(*(long *)puVar1 + 0xb8) = uVar3;
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01459ea0,0);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0143fba0,1);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014549a8,2);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0143d6d0,3);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01432460,0x12);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01460688,0x13);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01421210,0x14);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142d2c8,0x15);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01427058,0x24);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142bdd0,0x25);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01451f30,0x25);
		//   iVar2 = thunk_FUN_00babd4c(0);
		//   if (iVar2 == 1) {
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01460630,10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f670,0xb);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01431938,0xc);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014333f0,0xd);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01428610,0xf);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01446b00,0xe);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01431d70,10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01438a00,0xb);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a598,6);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f338,7);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f2e8,0x16);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01425580,0x17);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01443d98,0x1a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014410f0,0x1b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141fef8,0x22);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014535d8,0x23);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014495c8,0x1e);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01433510,0x1f);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144a0d0,0x22);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0143d720,0x23);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014402b0,0x1a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01426e40,0x1b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141eec8,0x16);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01422a78,0x17);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01435478,0x2c);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142fa70,0x29);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142c068,0x2a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144e068,0x2b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014552a8,0x24);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014518c0,0x25);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141f238,0);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01424500,1);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01445260,4);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142b410,5);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0143d288,0x27);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01439950,0x26);
		//     uVar3 = 0x28;
		//     puVar4 = (undefined8 *)PTR_DAT_0142a3f8;
		//   }
		//   else {
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a4e0,10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144b020,0xb);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01431d70,0xc);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01438a00,0xd);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a598,0xf);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f338,0xe);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01460630,0x11);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f670,0x10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0143d1d8,0xf);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144cf18,0xe);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01443d98,0x20);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014410f0,0x21);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141fef8,0x22);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014535d8,0x23);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f2e8,0x1c);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01425580,0x1d);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01434e50,0x27);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01424be8,0x26);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a3f8,0x28);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01445260,0x2c);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014248b8,0x29);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014571c8,0x2a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144e218,0x2b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014476b0,0x29);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01444ac8,0x2a);
		//     uVar3 = 0x2b;
		//     puVar4 = (undefined8 *)PTR_DAT_0144bc58;
		//   }
		//   FUN_0072c098(*puVar4,uVar3);
		//   return;
		// }
	}

	// RVA: 0x7291A8
	internal void <OnStart>b__4_1(object <p0>, MouseEventArgs <p1>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Dialog.<>c$$<OnStart>b__4_1 @ 0x7291A8
		// // internal void <OnStart>b__4_1(object <p0>, MouseEventArgs <p1>) { }
		//
		// void FUN_007291a8(void)
		//
		// {
		//   int iVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   long unaff_x20;
		//   long *plVar4;
		//
		//   plVar4 = *(long **)(unaff_x20 + 0x218);
		//   if (**(long **)(*plVar4 + 0xb8) != 0) {
		//     return;
		//   }
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014415a8);
		//   FUN_00da92bc(uVar2,*(undefined8 *)PTR_DAT_01438368);
		//   **(undefined8 **)(*plVar4 + 0xb8) = uVar2;
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01459ea0,0);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0143fba0,1);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014549a8,2);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0143d6d0,3);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01432460,0x12);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01460688,0x13);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01421210,0x14);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142d2c8,0x15);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01427058,0x24);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142bdd0,0x25);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01451f30,0x25);
		//   iVar1 = thunk_FUN_00babd4c(0);
		//   if (iVar1 == 1) {
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01460630,10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f670,0xb);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01431938,0xc);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014333f0,0xd);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01428610,0xf);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01446b00,0xe);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01431d70,10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01438a00,0xb);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a598,6);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f338,7);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f2e8,0x16);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01425580,0x17);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01443d98,0x1a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014410f0,0x1b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141fef8,0x22);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014535d8,0x23);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014495c8,0x1e);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01433510,0x1f);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144a0d0,0x22);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0143d720,0x23);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014402b0,0x1a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01426e40,0x1b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141eec8,0x16);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01422a78,0x17);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01435478,0x2c);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142fa70,0x29);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142c068,0x2a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144e068,0x2b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014552a8,0x24);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014518c0,0x25);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141f238,0);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01424500,1);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01445260,4);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142b410,5);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0143d288,0x27);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01439950,0x26);
		//     uVar2 = 0x28;
		//     puVar3 = (undefined8 *)PTR_DAT_0142a3f8;
		//   }
		//   else {
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a4e0,10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144b020,0xb);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01431d70,0xc);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01438a00,0xd);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a598,0xf);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f338,0xe);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01460630,0x11);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f670,0x10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0143d1d8,0xf);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144cf18,0xe);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01443d98,0x20);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014410f0,0x21);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141fef8,0x22);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014535d8,0x23);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f2e8,0x1c);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01425580,0x1d);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01434e50,0x27);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01424be8,0x26);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a3f8,0x28);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01445260,0x2c);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014248b8,0x29);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014571c8,0x2a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144e218,0x2b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014476b0,0x29);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01444ac8,0x2a);
		//     uVar2 = 0x2b;
		//     puVar3 = (undefined8 *)PTR_DAT_0144bc58;
		//   }
		//   FUN_0072c098(*puVar3,uVar2);
		//   return;
		// }
	}

	// RVA: 0x7291AC
	internal void <Show>b__7_0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Dialog.<>c$$<Show>b__7_0 @ 0x7291AC
		// // internal void <Show>b__7_0(BitControl <p0>) { }
		//
		// void FUN_007291ac(void)
		//
		// {
		//   int iVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   long *unaff_x20;
		//
		//   if (**(long **)(*unaff_x20 + 0xb8) != 0) {
		//     return;
		//   }
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014415a8);
		//   FUN_00da92bc(uVar2,*(undefined8 *)PTR_DAT_01438368);
		//   **(undefined8 **)(*unaff_x20 + 0xb8) = uVar2;
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01459ea0,0);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0143fba0,1);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014549a8,2);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0143d6d0,3);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01432460,0x12);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01460688,0x13);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01421210,0x14);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142d2c8,0x15);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01427058,0x24);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142bdd0,0x25);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01451f30,0x25);
		//   iVar1 = thunk_FUN_00babd4c(0);
		//   if (iVar1 == 1) {
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01460630,10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f670,0xb);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01431938,0xc);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014333f0,0xd);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01428610,0xf);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01446b00,0xe);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01431d70,10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01438a00,0xb);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a598,6);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f338,7);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f2e8,0x16);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01425580,0x17);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01443d98,0x1a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014410f0,0x1b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141fef8,0x22);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014535d8,0x23);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014495c8,0x1e);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01433510,0x1f);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144a0d0,0x22);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0143d720,0x23);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014402b0,0x1a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01426e40,0x1b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141eec8,0x16);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01422a78,0x17);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01435478,0x2c);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142fa70,0x29);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142c068,0x2a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144e068,0x2b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014552a8,0x24);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014518c0,0x25);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141f238,0);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01424500,1);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01445260,4);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142b410,5);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0143d288,0x27);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01439950,0x26);
		//     uVar2 = 0x28;
		//     puVar3 = (undefined8 *)PTR_DAT_0142a3f8;
		//   }
		//   else {
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a4e0,10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144b020,0xb);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01431d70,0xc);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01438a00,0xd);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a598,0xf);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f338,0xe);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01460630,0x11);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f670,0x10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0143d1d8,0xf);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144cf18,0xe);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01443d98,0x20);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014410f0,0x21);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141fef8,0x22);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014535d8,0x23);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f2e8,0x1c);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01425580,0x1d);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01434e50,0x27);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01424be8,0x26);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a3f8,0x28);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01445260,0x2c);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014248b8,0x29);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014571c8,0x2a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144e218,0x2b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014476b0,0x29);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01444ac8,0x2a);
		//     uVar2 = 0x2b;
		//     puVar3 = (undefined8 *)PTR_DAT_0144bc58;
		//   }
		//   FUN_0072c098(*puVar3,uVar2);
		//   return;
		// }
	}

	// RVA: 0x729218
	internal void <Show>b__7_1(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Dialog.<>c$$<Show>b__7_1 @ 0x729218
		// // internal void <Show>b__7_1(BitControl <p0>) { }
		//
		// void FUN_00729218(undefined8 *param_1)
		//
		// {
		//   int iVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//
		//   FUN_0072c098(*param_1);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014549a8,2);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0143d6d0,3);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01432460,0x12);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01460688,0x13);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01421210,0x14);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142d2c8,0x15);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01427058,0x24);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142bdd0,0x25);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01451f30,0x25);
		//   iVar1 = thunk_FUN_00babd4c(0);
		//   if (iVar1 == 1) {
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01460630,10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f670,0xb);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01431938,0xc);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014333f0,0xd);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01428610,0xf);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01446b00,0xe);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01431d70,10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01438a00,0xb);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a598,6);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f338,7);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f2e8,0x16);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01425580,0x17);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01443d98,0x1a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014410f0,0x1b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141fef8,0x22);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014535d8,0x23);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014495c8,0x1e);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01433510,0x1f);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144a0d0,0x22);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0143d720,0x23);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014402b0,0x1a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01426e40,0x1b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141eec8,0x16);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01422a78,0x17);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01435478,0x2c);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142fa70,0x29);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142c068,0x2a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144e068,0x2b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014552a8,0x24);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014518c0,0x25);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141f238,0);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01424500,1);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01445260,4);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142b410,5);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0143d288,0x27);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01439950,0x26);
		//     uVar2 = 0x28;
		//     puVar3 = (undefined8 *)PTR_DAT_0142a3f8;
		//   }
		//   else {
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a4e0,10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144b020,0xb);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01431d70,0xc);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01438a00,0xd);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a598,0xf);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f338,0xe);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01460630,0x11);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f670,0x10);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0143d1d8,0xf);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144cf18,0xe);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01443d98,0x20);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014410f0,0x21);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0141fef8,0x22);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014535d8,0x23);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0145f2e8,0x1c);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01425580,0x1d);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01434e50,0x27);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01424be8,0x26);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0142a3f8,0x28);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01445260,0x2c);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014248b8,0x29);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014571c8,0x2a);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_0144e218,0x2b);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_014476b0,0x29);
		//     FUN_0072c098(*(undefined8 *)PTR_DAT_01444ac8,0x2a);
		//     uVar2 = 0x2b;
		//     puVar3 = (undefined8 *)PTR_DAT_0144bc58;
		//   }
		//   FUN_0072c098(*puVar3,uVar2);
		//   return;
		// }
	}
}
