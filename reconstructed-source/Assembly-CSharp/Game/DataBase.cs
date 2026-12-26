// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3780 | Namespace: (global) | Type: DataBase
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class DataBase
{
	// Fields
	protected string flagFile; // 0x10
	protected string logoFile; // 0x18
	private Texture _flag; // 0x20
	private Texture _logo; // 0x28

	// Properties
	public Texture flag { get; }
	public Texture logo { get; }

	// Methods

	// RVA: 0x7223CC
	public Texture get_flag() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataBase$$get_flag @ 0x7223CC
		// // UnityEngine_Texture_o* DataBase__get_flag (DataBase_o* __this, const MethodInfo* method);
		//
		// void FUN_007223cc(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  long param_5,undefined8 param_6)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   uint uVar8;
		//   undefined4 uVar9;
		//   undefined4 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uStack_80;
		//   undefined4 uStack_7c;
		//   undefined4 uStack_78;
		//   undefined4 uStack_74;
		//
		//   *(undefined8 *)(param_5 + 0x40) = param_6;
		//   if ((bRam00000000014c8ecc & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0144a658);
		//     bRam00000000014c8ecc = 1;
		//   }
		//   if (*(long *)(param_5 + 0xc0) == 0) {
		//     if (((*(byte *)(*(long *)PTR_DAT_014422f0 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_014422f0 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00c219c4(*(undefined8 *)PTR_DAT_0145ee38,0);
		//   }
		//   if ((bRam00000000014c8ecd & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145fa58);
		//     bRam00000000014c8ecd = 1;
		//   }
		//   if (*(long *)(param_5 + 0x20) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x20) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x28) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x28) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x30) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x30) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x38) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x38) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x50) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x50) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x40) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x40) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x48) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x48) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x58) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x58) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x60) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x60) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x68) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x68) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x70) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x70) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x78) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x78) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x80) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x80) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x88) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x88) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x90) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x90) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x98) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x98) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0xa0) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0xa0) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0xa8) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0xa8) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0xb0) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0xb0) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0xb8) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0xb8) = uVar3;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01452d70 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01452d70 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = func_0x00bde744(0);
		//   lVar4 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144e6f8);
		//   func_0x00db1a8c(lVar4,uVar3,*(undefined8 *)PTR_DAT_01430408);
		//   uVar3 = *(undefined8 *)(param_5 + 0x20);
		//   *(long *)(param_5 + 0xd0) = lVar4;
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar2 = PTR_DAT_01431680;
		//   puVar1 = PTR_DAT_0142bec0;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_0142bec0,uVar3,*(undefined8 *)PTR_DAT_01431680);
		//   lVar4 = *(long *)(param_5 + 0x20);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x28);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_014323f8;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_014323f8,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x28);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x30);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0144bb08;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_0144bb08,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x30);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x38);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_014291c0;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_014291c0,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x38);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x50);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0142c598;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_0142c598,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x50);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x40);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0141ed20;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_0141ed20,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x40);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x48);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01440e88;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01440e88,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x48);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x58);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01460970;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01460970,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x58);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x60);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0142e270;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_0142e270,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x60);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x68);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01457ac8;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01457ac8,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x68);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x70);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01433ca8;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01433ca8,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x70);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x78);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01436b10;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01436b10,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x78);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x80);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0144fe70;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_0144fe70,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x80);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x88);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01438798;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01438798,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x88);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x90);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01449918;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01449918,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x90);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x98);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01460450;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01460450,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x98);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0xa0);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_014425c0;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_014425c0,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0xa0);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0xa8);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01443a50;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01443a50,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0xa8);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0xb0);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01459570;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01459570,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0xb0);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0xb8);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0142be58;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_0142be58,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0xb8);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   uVar11 = (undefined4)param_4;
		//   uVar10 = (undefined4)param_3;
		//   uVar9 = (undefined4)param_2;
		//   lVar4 = *(long *)(param_5 + 0xc0);
		//   if (lVar4 != 0) {
		//     uVar8 = 0;
		//     while( true ) {
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = (undefined4)param_4;
		//       uVar10 = (undefined4)param_3;
		//       uVar9 = (undefined4)param_2;
		//       if (*(int *)(lVar4 + 0x18) <= (int)uVar8) break;
		//       lVar4 = *(long *)(param_5 + 0xc0);
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar7 = (long)(int)uVar8;
		//       if (*(uint *)(lVar4 + 0x18) <= uVar8) {
		//         uVar3 = FUN_0051f84c();
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       if (*(long *)(lVar4 + lVar7 * 8 + 0x20) != 0) {
		//         lVar6 = *(long *)(param_5 + 0xc0);
		//         lVar4 = *(long *)(param_5 + 0xd0);
		//         if (lVar6 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar6 + 0x18) <= uVar8) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar6 = *(long *)(lVar6 + lVar7 * 8 + 0x20);
		//         if (lVar6 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = FUN_00716afc(lVar6);
		//         lVar6 = *(long *)(param_5 + 0xc0);
		//         if (lVar6 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar6 + 0x18) <= uVar8) {
		//           uVar5 = FUN_0051f84c();
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         uVar5 = *(undefined8 *)(lVar6 + lVar7 * 8 + 0x20);
		//         if (lVar4 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         func_0x00db25d4(lVar4,uVar3,uVar5,*(undefined8 *)puVar2);
		//       }
		//       lVar4 = *(long *)(param_5 + 0xc0);
		//       uVar8 = uVar8 + 1;
		//     }
		//   }
		//   lVar4 = FUN_007224cc();
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   FUN_00723178(lVar4,1);
		//   lVar4 = FUN_007224cc();
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = FUN_007231ec(lVar4);
		//   uStack_80 = func_0x00c29d94(0);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack_7c = uVar9;
		//   uStack_78 = uVar10;
		//   uStack_74 = uVar11;
		//   FUN_00725988(lVar4,&uStack_80);
		//   return;
		// }
	}

	// RVA: 0x722458
	public Texture get_logo() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataBase$$get_logo @ 0x722458
		// // UnityEngine_Texture_o* DataBase__get_logo (DataBase_o* __this, const MethodInfo* method);
		//
		// void FUN_00722458(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  long param_5)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   uint uVar8;
		//   undefined4 uVar9;
		//   undefined4 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uStack_80;
		//   undefined4 uStack_7c;
		//   undefined4 uStack_78;
		//   undefined4 uStack_74;
		//
		//   if ((bRam00000000014c8ecc & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0144a658);
		//     bRam00000000014c8ecc = 1;
		//   }
		//   if (*(long *)(param_5 + 0xc0) == 0) {
		//     if (((*(byte *)(*(long *)PTR_DAT_014422f0 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_014422f0 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00c219c4(*(undefined8 *)PTR_DAT_0145ee38,0);
		//   }
		//   if ((bRam00000000014c8ecd & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145fa58);
		//     bRam00000000014c8ecd = 1;
		//   }
		//   if (*(long *)(param_5 + 0x20) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x20) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x28) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x28) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x30) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x30) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x38) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x38) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x50) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x50) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x40) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x40) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x48) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x48) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x58) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x58) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x60) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x60) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x68) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x68) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x70) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x70) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x78) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x78) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x80) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x80) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x88) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x88) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x90) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x90) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0x98) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0x98) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0xa0) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0xa0) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0xa8) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0xa8) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0xb0) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0xb0) = uVar3;
		//   }
		//   if (*(long *)(param_5 + 0xb8) == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     *(undefined8 *)(param_5 + 0xb8) = uVar3;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01452d70 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01452d70 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = func_0x00bde744(0);
		//   lVar4 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144e6f8);
		//   func_0x00db1a8c(lVar4,uVar3,*(undefined8 *)PTR_DAT_01430408);
		//   uVar3 = *(undefined8 *)(param_5 + 0x20);
		//   *(long *)(param_5 + 0xd0) = lVar4;
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar2 = PTR_DAT_01431680;
		//   puVar1 = PTR_DAT_0142bec0;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_0142bec0,uVar3,*(undefined8 *)PTR_DAT_01431680);
		//   lVar4 = *(long *)(param_5 + 0x20);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x28);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_014323f8;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_014323f8,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x28);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x30);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0144bb08;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_0144bb08,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x30);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x38);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_014291c0;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_014291c0,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x38);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x50);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0142c598;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_0142c598,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x50);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x40);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0141ed20;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_0141ed20,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x40);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x48);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01440e88;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01440e88,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x48);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x58);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01460970;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01460970,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x58);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x60);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0142e270;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_0142e270,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x60);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x68);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01457ac8;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01457ac8,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x68);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x70);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01433ca8;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01433ca8,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x70);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x78);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01436b10;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01436b10,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x78);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x80);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0144fe70;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_0144fe70,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x80);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x88);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01438798;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01438798,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x88);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x90);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01449918;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01449918,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x90);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0x98);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01460450;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01460450,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0x98);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0xa0);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_014425c0;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_014425c0,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0xa0);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0xa8);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01443a50;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01443a50,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0xa8);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0xb0);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01459570;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_01459570,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0xb0);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   lVar4 = *(long *)(param_5 + 0xd0);
		//   uVar3 = *(undefined8 *)(param_5 + 0xb8);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0142be58;
		//   func_0x00db25d4(lVar4,*(undefined8 *)PTR_DAT_0142be58,uVar3,*(undefined8 *)puVar2);
		//   lVar4 = *(long *)(param_5 + 0xb8);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar4,*(undefined8 *)puVar1);
		//   uVar11 = (undefined4)param_4;
		//   uVar10 = (undefined4)param_3;
		//   uVar9 = (undefined4)param_2;
		//   lVar4 = *(long *)(param_5 + 0xc0);
		//   if (lVar4 != 0) {
		//     uVar8 = 0;
		//     while( true ) {
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = (undefined4)param_4;
		//       uVar10 = (undefined4)param_3;
		//       uVar9 = (undefined4)param_2;
		//       if (*(int *)(lVar4 + 0x18) <= (int)uVar8) break;
		//       lVar4 = *(long *)(param_5 + 0xc0);
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar7 = (long)(int)uVar8;
		//       if (*(uint *)(lVar4 + 0x18) <= uVar8) {
		//         uVar3 = FUN_0051f84c();
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       if (*(long *)(lVar4 + lVar7 * 8 + 0x20) != 0) {
		//         lVar6 = *(long *)(param_5 + 0xc0);
		//         lVar4 = *(long *)(param_5 + 0xd0);
		//         if (lVar6 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar6 + 0x18) <= uVar8) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar6 = *(long *)(lVar6 + lVar7 * 8 + 0x20);
		//         if (lVar6 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = FUN_00716afc(lVar6);
		//         lVar6 = *(long *)(param_5 + 0xc0);
		//         if (lVar6 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar6 + 0x18) <= uVar8) {
		//           uVar5 = FUN_0051f84c();
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         uVar5 = *(undefined8 *)(lVar6 + lVar7 * 8 + 0x20);
		//         if (lVar4 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         func_0x00db25d4(lVar4,uVar3,uVar5,*(undefined8 *)puVar2);
		//       }
		//       lVar4 = *(long *)(param_5 + 0xc0);
		//       uVar8 = uVar8 + 1;
		//     }
		//   }
		//   lVar4 = FUN_007224cc();
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   FUN_00723178(lVar4,1);
		//   lVar4 = FUN_007224cc();
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = FUN_007231ec(lVar4);
		//   uStack_80 = func_0x00c29d94(0);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack_7c = uVar9;
		//   uStack_78 = uVar10;
		//   uStack_74 = uVar11;
		//   FUN_00725988(lVar4,&uStack_80);
		//   return;
		// }
	}

	// RVA: 0x7224E4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataBase$$.ctor @ 0x7224E4
		// // void DataBase___ctor (DataBase_o* __this, const MethodInfo* method);
		//
		// long FUN_007224e4(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_014371d0);
		//   *(undefined1 *)(unaff_x19 + 0xecb) = 1;
		//   puVar1 = PTR_DAT_01437c48;
		//   lVar2 = **(long **)(*(long *)PTR_DAT_01437c48 + 0xb8);
		//   if (lVar2 == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     **(undefined8 **)(*(long *)puVar1 + 0xb8) = uVar3;
		//     lVar2 = **(long **)(*(long *)puVar1 + 0xb8);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_007225f4(lVar2,*(undefined8 *)PTR_DAT_01427818);
		//     lVar2 = **(long **)(*(long *)puVar1 + 0xb8);
		//   }
		//   return lVar2;
		// }
	}
}
