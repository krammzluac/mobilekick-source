// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3790 | Namespace: (global) | Type: FMGameData
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class FMGameData
{
	// Fields
	public const int version = 1;
	public static FMGameData current; // 0x0
	public int fileVersion; // 0x10
	public int club_score; // 0x14
	public int club_team_id; // 0x18
	public DataMatch club_match; // 0x20
	public int nat_score; // 0x28
	public int nat_team_id; // 0x2C
	public DataMatch nat_match; // 0x30

	// Methods

	// RVA: 0x729288
	public static void Save() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] FMGameData$$Save @ 0x729288
		// // void FMGameData__Save (const MethodInfo* method);
		//
		// void FUN_00729288(long param_1)
		//
		// {
		//   int iVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   undefined8 *puVar5;
		//   long lVar6;
		//
		//   FUN_0072c098(**(undefined8 **)(param_1 + 0x2c8),0x15);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01427058,0x24);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142bdd0,0x25);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01451f30,0x25);
		//   iVar1 = func_0x00babd48(0);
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
		//     uVar3 = 0x28;
		//     puVar5 = (undefined8 *)PTR_DAT_0142a3f8;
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
		//     puVar5 = (undefined8 *)PTR_DAT_0144bc58;
		//   }
		//   uVar2 = *puVar5;
		//   if ((bRam00000000014c90dd & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01423be0,uVar3);
		//     bRam00000000014c90dd = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0145f218 + 0xb8);
		//   uVar2 = FUN_0070ede0(uVar2);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *(long *)PTR_DAT_01444f38;
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0,uVar2,uVar3);
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00da9eec. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)**(undefined8 **)(*(long *)(*(long *)(lVar4 + 0x18) + 0xc0) + 0x90))
		//             (lVar6,uVar2,uVar3,1);
		//   return;
		// }
	}

	// RVA: 0x729310
	public static void Load() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] FMGameData$$Load @ 0x729310
		// // void FMGameData__Load (const MethodInfo* method);
		//
		// void FUN_00729310(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long lVar3;
		//
		//   FUN_0072c098(**(undefined8 **)(param_1 + 0x938),0xc);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014333f0,0xd);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01428610,0xf);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01446b00,0xe);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01431d70,10);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01438a00,0xb);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0142a598,6);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0145f338,7);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0145f2e8,0x16);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01425580,0x17);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_01443d98,0x1a);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014410f0,0x1b);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_0141fef8,0x22);
		//   FUN_0072c098(*(undefined8 *)PTR_DAT_014535d8,0x23);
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

	// RVA: 0x729418
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] FMGameData$$.ctor @ 0x729418
		// // void FMGameData___ctor (FMGameData_o* __this, const MethodInfo* method);
		//
		// void FUN_00729418(undefined8 *param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long lVar3;
		//
		//   FUN_0072c098(*param_1,0x23);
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
}
