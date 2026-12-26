// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4151 | Namespace: GooglePlayGames.BasicApi | Type: Achievement
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi
{
public class Achievement
{
	// Fields
	private static readonly DateTime UnixEpoch; // 0x0
	private string mId; // 0x10
	private bool mIsIncremental; // 0x18
	private bool mIsRevealed; // 0x19
	private bool mIsUnlocked; // 0x1A
	private int mCurrentSteps; // 0x1C
	private int mTotalSteps; // 0x20
	private string mDescription; // 0x28
	private string mName; // 0x30
	private long mLastModifiedTime; // 0x38
	private ulong mPoints; // 0x40
	private string mRevealedImageUrl; // 0x48
	private string mUnlockedImageUrl; // 0x50

	// Properties
	public bool IsIncremental { get; set; }
	public int CurrentSteps { get; set; }
	public int TotalSteps { get; set; }
	public bool IsUnlocked { get; set; }
	public bool IsRevealed { get; set; }
	public string Id { get; set; }
	public string Description { get; set; }
	public string Name { get; set; }
	public DateTime LastModifiedTime { get; set; }
	public ulong Points { get; set; }
	public string RevealedImageUrl { get; set; }
	public string UnlockedImageUrl { get; set; }

	// Methods

	// RVA: 0xA22BB4
	public override string ToString() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$ToString @ 0xA22BB4
		// // public override string ToString() { }
		//
		// void FUN_00a22bb4(undefined8 param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,param_2,0);
		// }
	}

	// RVA: 0xA22F28
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$.ctor @ 0xA22F28
		// // public void .ctor() { }
		//
		// undefined8 FUN_00a22f28(ulong param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   undefined *puVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long unaff_x21;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01451f20);
		//     *(undefined1 *)(unaff_x21 + 0xfe8) = 1;
		//   }
		//   puVar1 = PTR_DAT_0143a580;
		//   if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_00a22ffc(param_2,0);
		//   lVar4 = *(long *)puVar1;
		//   if ((uVar2 & 1) == 0) {
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar4);
		//     }
		//     uVar2 = FUN_00a22ffc(param_3,0);
		//     if ((uVar2 & 1) == 0) {
		//       uVar3 = FUN_00a23080(param_2,param_3);
		//       return uVar3;
		//     }
		//     uVar3 = thunk_FUN_0052cc84(*(undefined8 *)puVar1);
		//   }
		//   else {
		//     uVar3 = thunk_FUN_0052cc84(lVar4);
		//     param_2 = param_3;
		//   }
		//   FUN_00a225f0(uVar3,param_2);
		//   return uVar3;
		// }
	}

	// RVA: 0xA22FA0
	public bool get_IsIncremental() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$get_IsIncremental @ 0xA22FA0
		// // public bool get_IsIncremental() { }
		//
		// undefined8 FUN_00a22fa0(undefined8 param_1)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   int in_w9;
		//   undefined8 *unaff_x21;
		//
		//   if (in_w9 == 0) {
		//     FUN_005013d0(param_1);
		//   }
		//   uVar1 = FUN_00a22ffc();
		//   if ((uVar1 & 1) != 0) {
		//     uVar2 = thunk_FUN_0052cc84(*unaff_x21);
		//     FUN_00a225f0();
		//     return uVar2;
		//   }
		//   uVar2 = FUN_00a23080();
		//   return uVar2;
		// }
	}

	// RVA: 0xA22FA8
	public void set_IsIncremental(bool value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$set_IsIncremental @ 0xA22FA8
		// // public void set_IsIncremental(bool value) { }
		//
		// undefined8 FUN_00a22fa8(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   undefined8 *unaff_x21;
		//
		//   FUN_005013d0();
		//   uVar1 = FUN_00a22ffc();
		//   if ((uVar1 & 1) != 0) {
		//     uVar2 = thunk_FUN_0052cc84(*unaff_x21);
		//     FUN_00a225f0();
		//     return uVar2;
		//   }
		//   uVar2 = FUN_00a23080();
		//   return uVar2;
		// }
	}

	// RVA: 0xA22FB4
	public int get_CurrentSteps() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$get_CurrentSteps @ 0xA22FB4
		// // public int get_CurrentSteps() { }
		//
		// undefined8 FUN_00a22fb4(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   undefined8 *unaff_x21;
		//
		//   uVar1 = FUN_00a22ffc();
		//   if ((uVar1 & 1) != 0) {
		//     uVar2 = thunk_FUN_0052cc84(*unaff_x21);
		//     FUN_00a225f0();
		//     return uVar2;
		//   }
		//   uVar2 = FUN_00a23080();
		//   return uVar2;
		// }
	}

	// RVA: 0xA22FBC
	public void set_CurrentSteps(int value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$set_CurrentSteps @ 0xA22FBC
		// // public void set_CurrentSteps(int value) { }
		//
		// undefined8 FUN_00a22fbc(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 *unaff_x21;
		//
		//   uVar1 = thunk_FUN_0052cc84(*unaff_x21);
		//   FUN_00a225f0();
		//   return uVar1;
		// }
	}

	// RVA: 0xA22FC4
	public int get_TotalSteps() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$get_TotalSteps @ 0xA22FC4
		// // public int get_TotalSteps() { }
		//
		// undefined8 FUN_00a22fc4(undefined8 param_1)
		//
		// {
		//   FUN_00a225f0();
		//   return param_1;
		// }
	}

	// RVA: 0xA22FCC
	public void set_TotalSteps(int value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$set_TotalSteps @ 0xA22FCC
		// // public void set_TotalSteps(int value) { }
		//
		// void FUN_00a22fcc(void)
		//
		// {
		//   FUN_00a225f0();
		//   return;
		// }
	}

	// RVA: 0xA22FD4
	public bool get_IsUnlocked() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$get_IsUnlocked @ 0xA22FD4
		// // public bool get_IsUnlocked() { }
		//
		// void FUN_00a22fd4(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA22FDC
	public void set_IsUnlocked(bool value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$set_IsUnlocked @ 0xA22FDC
		// // public void set_IsUnlocked(bool value) { }
		//
		// void FUN_00a22fdc(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA22FE8
	public bool get_IsRevealed() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$get_IsRevealed @ 0xA22FE8
		// // public bool get_IsRevealed() { }
		//
		// void FUN_00a22fe8(void)
		//
		// {
		//   FUN_00a23080();
		//   return;
		// }
	}

	// RVA: 0xA22FF0
	public void set_IsRevealed(bool value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$set_IsRevealed @ 0xA22FF0
		// // public void set_IsRevealed(bool value) { }
		//
		// void FUN_00a22ff0(void)
		//
		// {
		//   FUN_00a23080();
		//   return;
		// }
	}

	// RVA: 0xA22FFC
	public string get_Id() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$get_Id @ 0xA22FFC
		// // public string get_Id() { }
		//
		// bool FUN_00a22ffc(long param_1,int param_2)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//
		//   if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((*(int *)(param_1 + 0x10) != 1) && (FUN_00a22cdc(param_1), *(int *)(param_1 + 0x10) != 1)) {
		//     return false;
		//   }
		//   lVar2 = *(long *)(param_1 + 0x18);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(lVar2 + 0x18) != 0) {
		//     return *(int *)(lVar2 + 0x20) == param_2;
		//   }
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA23004
	public void set_Id(string value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$set_Id @ 0xA23004
		// // public void set_Id(string value) { }
		//
		// bool FUN_00a23004(long param_1,int param_2)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//
		//   if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((*(int *)(param_1 + 0x10) != 1) && (FUN_00a22cdc(param_1), *(int *)(param_1 + 0x10) != 1)) {
		//     return false;
		//   }
		//   lVar2 = *(long *)(param_1 + 0x18);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(lVar2 + 0x18) != 0) {
		//     return *(int *)(lVar2 + 0x20) == param_2;
		//   }
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA2300C
	public string get_Description() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$get_Description @ 0xA2300C
		// // public string get_Description() { }
		//
		// bool FUN_00a2300c(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   int unaff_w19;
		//   long lVar2;
		//
		//   if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((*(int *)(param_1 + 0x10) != 1) && (FUN_00a22cdc(param_1), *(int *)(param_1 + 0x10) != 1)) {
		//     return false;
		//   }
		//   lVar2 = *(long *)(param_1 + 0x18);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(lVar2 + 0x18) != 0) {
		//     return *(int *)(lVar2 + 0x20) == unaff_w19;
		//   }
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA23014
	public void set_Description(string value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$set_Description @ 0xA23014
		// // public void set_Description(string value) { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xA2301C
	public string get_Name() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$get_Name @ 0xA2301C
		// // public string get_Name() { }
		//
		// bool FUN_00a2301c(void)
		//
		// {
		//   undefined8 uVar1;
		//   int in_w8;
		//   int unaff_w19;
		//   long unaff_x20;
		//   long lVar2;
		//
		//   if ((in_w8 != 1) && (FUN_00a22cdc(), *(int *)(unaff_x20 + 0x10) != 1)) {
		//     return false;
		//   }
		//   lVar2 = *(long *)(unaff_x20 + 0x18);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(lVar2 + 0x18) != 0) {
		//     return *(int *)(lVar2 + 0x20) == unaff_w19;
		//   }
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA23024
	public void set_Name(string value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$set_Name @ 0xA23024
		// // public void set_Name(string value) { }
		//
		// bool FUN_00a23024(void)
		//
		// {
		//   bool bVar1;
		//   undefined8 uVar2;
		//   int unaff_w19;
		//   long unaff_x20;
		//   long lVar3;
		//
		//   FUN_00a22cdc();
		//   if (*(int *)(unaff_x20 + 0x10) == 1) {
		//     lVar3 = *(long *)(unaff_x20 + 0x18);
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar3 + 0x18) == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     bVar1 = *(int *)(lVar3 + 0x20) == unaff_w19;
		//   }
		//   else {
		//     bVar1 = false;
		//   }
		//   return bVar1;
		// }
	}

	// RVA: 0xA2302C
	public DateTime get_LastModifiedTime() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$get_LastModifiedTime @ 0xA2302C
		// // public DateTime get_LastModifiedTime() { }
		//
		// bool FUN_00a2302c(void)
		//
		// {
		//   bool bVar1;
		//   undefined8 uVar2;
		//   int unaff_w19;
		//   long unaff_x20;
		//   long lVar3;
		//
		//   if (*(int *)(unaff_x20 + 0x10) == 1) {
		//     lVar3 = *(long *)(unaff_x20 + 0x18);
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar3 + 0x18) == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     bVar1 = *(int *)(lVar3 + 0x20) == unaff_w19;
		//   }
		//   else {
		//     bVar1 = false;
		//   }
		//   return bVar1;
		// }
	}

	// RVA: 0xA230BC
	public void set_LastModifiedTime(DateTime value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$set_LastModifiedTime @ 0xA230BC
		// // public void set_LastModifiedTime(DateTime value) { }
		//
		// long FUN_00a230bc(undefined4 *param_1)
		//
		// {
		//   long lVar1;
		//   int iVar2;
		//   uint uVar3;
		//   uint *puVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long unaff_x19;
		//   ulong uVar7;
		//   long unaff_x20;
		//   long lVar8;
		//   long unaff_x21;
		//   long lVar9;
		//   uint uVar10;
		//   ulong uVar11;
		//   long lVar12;
		//   undefined1 auVar13 [16];
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x21 + 0xffd) = 1;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = unaff_x20;
		//   puVar4 = (uint *)(unaff_x19 + 0x10);
		//   if (*(uint *)(unaff_x19 + 0x10) <= *(uint *)(unaff_x20 + 0x10)) {
		//     lVar5 = unaff_x19;
		//     unaff_x19 = unaff_x20;
		//     puVar4 = (uint *)(unaff_x20 + 0x10);
		//   }
		//   lVar9 = *(long *)(unaff_x19 + 0x18);
		//   uVar3 = *puVar4;
		//   lVar12 = *(long *)(lVar5 + 0x18);
		//   uVar10 = *(uint *)(lVar5 + 0x10);
		//   auVar13 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar5 = auVar13._0_8_;
		//   FUN_00a22574(lVar5,auVar13._8_8_,uVar3 + 1);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar8 = *(long *)(lVar5 + 0x18);
		//   uVar11 = 0;
		//   uVar7 = 0;
		//   do {
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar9 + 0x18) <= uVar11) {
		//       uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= uVar11) {
		//       uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     uVar7 = uVar7 + *(uint *)(lVar9 + 0x20 + uVar11 * 4) +
		//             (ulong)*(uint *)(lVar12 + 0x20 + uVar11 * 4);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar8 + 0x18) <= uVar11) {
		//       uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     *(int *)(lVar8 + 0x20 + uVar11 * 4) = (int)uVar7;
		//     uVar11 = uVar11 + 1;
		//     uVar7 = uVar7 >> 0x20;
		//   } while (uVar11 < uVar10);
		//   if (uVar7 == 0) {
		// LAB_00a232b8:
		//     if ((uint)uVar11 < uVar3) {
		//       uVar11 = uVar11 & 0xffffffff;
		//       do {
		//         if (*(uint *)(lVar9 + 0x18) <= uVar11) {
		//           uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         lVar12 = uVar11 * 4;
		//         if (*(uint *)(lVar8 + 0x18) <= uVar11) {
		//           uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         lVar1 = uVar11 * 4;
		//         uVar11 = uVar11 + 1;
		//         *(undefined4 *)(lVar8 + lVar1 + 0x20) = *(undefined4 *)(lVar9 + lVar12 + 0x20);
		//       } while (uVar3 != uVar11);
		//     }
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00a22cdc(lVar5);
		//   }
		//   else {
		//     if ((uint)uVar11 < uVar3) {
		//       do {
		//         uVar7 = uVar11 & 0xffffffff;
		//         uVar10 = (uint)uVar11;
		//         if (*(uint *)(lVar9 + 0x18) <= uVar10) {
		//           uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         iVar2 = *(int *)(lVar9 + uVar7 * 4 + 0x20) + 1;
		//         if (*(uint *)(lVar8 + 0x18) <= uVar10) {
		//           uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         uVar11 = (ulong)(uVar10 + 1);
		//         *(int *)(lVar8 + uVar7 * 4 + 0x20) = iVar2;
		//       } while ((uVar10 + 1 < uVar3) && (iVar2 == 0));
		//       if (iVar2 != 0) goto LAB_00a232b8;
		//     }
		//     if (*(uint *)(lVar8 + 0x18) <= (uint)uVar11) {
		//       uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     *(undefined4 *)(lVar8 + (uVar11 & 0xffffffff) * 4 + 0x20) = 1;
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     *(uint *)(lVar5 + 0x10) = (uint)uVar11 + 1;
		//   }
		//   return lVar5;
		// }
	}

	// RVA: 0xA23184
	public ulong get_Points() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$get_Points @ 0xA23184
		// // public ulong get_Points() { }
		//
		// long FUN_00a23184(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   int iVar3;
		//   undefined8 uVar4;
		//   ulong unaff_x19;
		//   ulong uVar5;
		//   long unaff_x20;
		//   long unaff_x21;
		//   uint uVar6;
		//   ulong unaff_x23;
		//   long unaff_x24;
		//   uint uVar7;
		//   ulong unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   ulong in_stack_00000000;
		//   long in_stack_00000008;
		//
		//   while( true ) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x24 + 0x18) <= unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     uVar5 = unaff_x19 + *(uint *)(unaff_x26 + unaff_x23 * 4) +
		//             (ulong)*(uint *)(unaff_x27 + unaff_x23 * 4);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x20 + 0x18) <= unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(int *)(unaff_x28 + unaff_x23 * 4) = (int)uVar5;
		//     unaff_x23 = unaff_x23 + 1;
		//     unaff_x19 = uVar5 >> 0x20;
		//     if (unaff_x25 <= unaff_x23) break;
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x21 + 0x18) <= unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//   }
		//   uVar7 = (uint)in_stack_00000000;
		//   if (unaff_x19 == 0) {
		// LAB_00a232b8:
		//     if ((uint)unaff_x23 < uVar7) {
		//       uVar5 = unaff_x23 & 0xffffffff;
		//       do {
		//         if (*(uint *)(unaff_x21 + 0x18) <= uVar5) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar1 = uVar5 * 4;
		//         if (*(uint *)(unaff_x20 + 0x18) <= uVar5) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar2 = uVar5 * 4;
		//         uVar5 = uVar5 + 1;
		//         *(undefined4 *)(unaff_x20 + lVar2 + 0x20) = *(undefined4 *)(unaff_x21 + lVar1 + 0x20);
		//       } while (in_stack_00000000 != uVar5);
		//     }
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00a22cdc(in_stack_00000008);
		//   }
		//   else {
		//     if ((uint)unaff_x23 < uVar7) {
		//       do {
		//         uVar5 = unaff_x23 & 0xffffffff;
		//         uVar6 = (uint)unaff_x23;
		//         if (*(uint *)(unaff_x21 + 0x18) <= uVar6) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         iVar3 = *(int *)(unaff_x21 + uVar5 * 4 + 0x20) + 1;
		//         if (*(uint *)(unaff_x20 + 0x18) <= uVar6) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         unaff_x23 = (ulong)(uVar6 + 1);
		//         *(int *)(unaff_x20 + uVar5 * 4 + 0x20) = iVar3;
		//       } while ((uVar6 + 1 < uVar7) && (iVar3 == 0));
		//       if (iVar3 != 0) goto LAB_00a232b8;
		//     }
		//     if (*(uint *)(unaff_x20 + 0x18) <= (uint)unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(undefined4 *)(unaff_x20 + (unaff_x23 & 0xffffffff) * 4 + 0x20) = 1;
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     *(uint *)(in_stack_00000008 + 0x10) = (uint)unaff_x23 + 1;
		//   }
		//   return in_stack_00000008;
		// }
	}

	// RVA: 0xA2318C
	public void set_Points(ulong value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$set_Points @ 0xA2318C
		// // public void set_Points(ulong value) { }
		//
		// void FUN_00a2318c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA23194
	public string get_RevealedImageUrl() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$get_RevealedImageUrl @ 0xA23194
		// // public string get_RevealedImageUrl() { }
		//
		// long FUN_00a23194(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   int iVar3;
		//   undefined8 uVar4;
		//   ulong unaff_x19;
		//   ulong uVar5;
		//   long unaff_x20;
		//   long unaff_x21;
		//   ulong unaff_x22;
		//   uint uVar6;
		//   ulong unaff_x23;
		//   long unaff_x24;
		//   uint uVar7;
		//   ulong unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   ulong in_stack_00000000;
		//   long in_stack_00000008;
		//
		//   while( true ) {
		//     if (*(uint *)(unaff_x24 + 0x18) <= unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     uVar5 = unaff_x19 + unaff_x22 + (ulong)*(uint *)(unaff_x27 + unaff_x23 * 4);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x20 + 0x18) <= unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(int *)(unaff_x28 + unaff_x23 * 4) = (int)uVar5;
		//     unaff_x23 = unaff_x23 + 1;
		//     unaff_x19 = uVar5 >> 0x20;
		//     if (unaff_x25 <= unaff_x23) break;
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x21 + 0x18) <= unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     unaff_x22 = (ulong)*(uint *)(unaff_x26 + unaff_x23 * 4);
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   uVar7 = (uint)in_stack_00000000;
		//   if (unaff_x19 == 0) {
		// LAB_00a232b8:
		//     if ((uint)unaff_x23 < uVar7) {
		//       uVar5 = unaff_x23 & 0xffffffff;
		//       do {
		//         if (*(uint *)(unaff_x21 + 0x18) <= uVar5) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar1 = uVar5 * 4;
		//         if (*(uint *)(unaff_x20 + 0x18) <= uVar5) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar2 = uVar5 * 4;
		//         uVar5 = uVar5 + 1;
		//         *(undefined4 *)(unaff_x20 + lVar2 + 0x20) = *(undefined4 *)(unaff_x21 + lVar1 + 0x20);
		//       } while (in_stack_00000000 != uVar5);
		//     }
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00a22cdc(in_stack_00000008);
		//   }
		//   else {
		//     if ((uint)unaff_x23 < uVar7) {
		//       do {
		//         uVar5 = unaff_x23 & 0xffffffff;
		//         uVar6 = (uint)unaff_x23;
		//         if (*(uint *)(unaff_x21 + 0x18) <= uVar6) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         iVar3 = *(int *)(unaff_x21 + uVar5 * 4 + 0x20) + 1;
		//         if (*(uint *)(unaff_x20 + 0x18) <= uVar6) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         unaff_x23 = (ulong)(uVar6 + 1);
		//         *(int *)(unaff_x20 + uVar5 * 4 + 0x20) = iVar3;
		//       } while ((uVar6 + 1 < uVar7) && (iVar3 == 0));
		//       if (iVar3 != 0) goto LAB_00a232b8;
		//     }
		//     if (*(uint *)(unaff_x20 + 0x18) <= (uint)unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(undefined4 *)(unaff_x20 + (unaff_x23 & 0xffffffff) * 4 + 0x20) = 1;
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     *(uint *)(in_stack_00000008 + 0x10) = (uint)unaff_x23 + 1;
		//   }
		//   return in_stack_00000008;
		// }
	}

	// RVA: 0xA2319C
	public void set_RevealedImageUrl(string value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$set_RevealedImageUrl @ 0xA2319C
		// // public void set_RevealedImageUrl(string value) { }
		//
		// long FUN_00a2319c(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   int iVar3;
		//   undefined1 in_CY;
		//   undefined8 uVar4;
		//   ulong unaff_x19;
		//   ulong uVar5;
		//   long unaff_x20;
		//   long unaff_x21;
		//   ulong unaff_x22;
		//   uint uVar6;
		//   ulong unaff_x23;
		//   long unaff_x24;
		//   uint uVar7;
		//   ulong unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   ulong in_stack_00000000;
		//   long in_stack_00000008;
		//
		//   while( true ) {
		//     if ((bool)in_CY) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     uVar5 = unaff_x19 + unaff_x22 + (ulong)*(uint *)(unaff_x27 + unaff_x23 * 4);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x20 + 0x18) <= unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(int *)(unaff_x28 + unaff_x23 * 4) = (int)uVar5;
		//     unaff_x23 = unaff_x23 + 1;
		//     unaff_x19 = uVar5 >> 0x20;
		//     if (unaff_x25 <= unaff_x23) break;
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x21 + 0x18) <= unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     unaff_x22 = (ulong)*(uint *)(unaff_x26 + unaff_x23 * 4);
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     in_CY = *(uint *)(unaff_x24 + 0x18) <= unaff_x23;
		//   }
		//   uVar7 = (uint)in_stack_00000000;
		//   if (unaff_x19 == 0) {
		// LAB_00a232b8:
		//     if ((uint)unaff_x23 < uVar7) {
		//       uVar5 = unaff_x23 & 0xffffffff;
		//       do {
		//         if (*(uint *)(unaff_x21 + 0x18) <= uVar5) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar1 = uVar5 * 4;
		//         if (*(uint *)(unaff_x20 + 0x18) <= uVar5) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar2 = uVar5 * 4;
		//         uVar5 = uVar5 + 1;
		//         *(undefined4 *)(unaff_x20 + lVar2 + 0x20) = *(undefined4 *)(unaff_x21 + lVar1 + 0x20);
		//       } while (in_stack_00000000 != uVar5);
		//     }
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00a22cdc(in_stack_00000008);
		//   }
		//   else {
		//     if ((uint)unaff_x23 < uVar7) {
		//       do {
		//         uVar5 = unaff_x23 & 0xffffffff;
		//         uVar6 = (uint)unaff_x23;
		//         if (*(uint *)(unaff_x21 + 0x18) <= uVar6) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         iVar3 = *(int *)(unaff_x21 + uVar5 * 4 + 0x20) + 1;
		//         if (*(uint *)(unaff_x20 + 0x18) <= uVar6) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         unaff_x23 = (ulong)(uVar6 + 1);
		//         *(int *)(unaff_x20 + uVar5 * 4 + 0x20) = iVar3;
		//       } while ((uVar6 + 1 < uVar7) && (iVar3 == 0));
		//       if (iVar3 != 0) goto LAB_00a232b8;
		//     }
		//     if (*(uint *)(unaff_x20 + 0x18) <= (uint)unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(undefined4 *)(unaff_x20 + (unaff_x23 & 0xffffffff) * 4 + 0x20) = 1;
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     *(uint *)(in_stack_00000008 + 0x10) = (uint)unaff_x23 + 1;
		//   }
		//   return in_stack_00000008;
		// }
	}

	// RVA: 0xA231A4
	public string get_UnlockedImageUrl() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$get_UnlockedImageUrl @ 0xA231A4
		// // public string get_UnlockedImageUrl() { }
		//
		// void FUN_00a231a4(undefined8 param_1)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0,0);
		// }
	}

	// RVA: 0xA231AC
	public void set_UnlockedImageUrl(string value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$set_UnlockedImageUrl @ 0xA231AC
		// // public void set_UnlockedImageUrl(string value) { }
		//
		// void thunk_FUN_0051e99c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0xA231B4
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Achievement$$.cctor @ 0xA231B4
		// // private static void .cctor() { }
		//
		// long FUN_00a231b4(ulong param_1)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   int iVar3;
		//   undefined8 uVar4;
		//   ulong unaff_x19;
		//   ulong uVar5;
		//   long unaff_x20;
		//   long unaff_x21;
		//   ulong unaff_x22;
		//   uint uVar6;
		//   ulong unaff_x23;
		//   long unaff_x24;
		//   uint uVar7;
		//   ulong unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   ulong in_stack_00000000;
		//   long in_stack_00000008;
		//
		//   while( true ) {
		//     param_1 = unaff_x19 + unaff_x22 + param_1;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x20 + 0x18) <= unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(int *)(unaff_x28 + unaff_x23 * 4) = (int)param_1;
		//     unaff_x23 = unaff_x23 + 1;
		//     unaff_x19 = param_1 >> 0x20;
		//     if (unaff_x25 <= unaff_x23) break;
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x21 + 0x18) <= unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     unaff_x22 = (ulong)*(uint *)(unaff_x26 + unaff_x23 * 4);
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x24 + 0x18) <= unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     param_1 = (ulong)*(uint *)(unaff_x27 + unaff_x23 * 4);
		//   }
		//   uVar7 = (uint)in_stack_00000000;
		//   if (unaff_x19 == 0) {
		// LAB_00a232b8:
		//     if ((uint)unaff_x23 < uVar7) {
		//       uVar5 = unaff_x23 & 0xffffffff;
		//       do {
		//         if (*(uint *)(unaff_x21 + 0x18) <= uVar5) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar1 = uVar5 * 4;
		//         if (*(uint *)(unaff_x20 + 0x18) <= uVar5) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar2 = uVar5 * 4;
		//         uVar5 = uVar5 + 1;
		//         *(undefined4 *)(unaff_x20 + lVar2 + 0x20) = *(undefined4 *)(unaff_x21 + lVar1 + 0x20);
		//       } while (in_stack_00000000 != uVar5);
		//     }
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00a22cdc(in_stack_00000008);
		//   }
		//   else {
		//     if ((uint)unaff_x23 < uVar7) {
		//       do {
		//         uVar5 = unaff_x23 & 0xffffffff;
		//         uVar6 = (uint)unaff_x23;
		//         if (*(uint *)(unaff_x21 + 0x18) <= uVar6) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         iVar3 = *(int *)(unaff_x21 + uVar5 * 4 + 0x20) + 1;
		//         if (*(uint *)(unaff_x20 + 0x18) <= uVar6) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         unaff_x23 = (ulong)(uVar6 + 1);
		//         *(int *)(unaff_x20 + uVar5 * 4 + 0x20) = iVar3;
		//       } while ((uVar6 + 1 < uVar7) && (iVar3 == 0));
		//       if (iVar3 != 0) goto LAB_00a232b8;
		//     }
		//     if (*(uint *)(unaff_x20 + 0x18) <= (uint)unaff_x23) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(undefined4 *)(unaff_x20 + (unaff_x23 & 0xffffffff) * 4 + 0x20) = 1;
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     *(uint *)(in_stack_00000008 + 0x10) = (uint)unaff_x23 + 1;
		//   }
		//   return in_stack_00000008;
		// }
	}
}
}
