// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3971 | Namespace: GooglePlayGames | Type: PlayGamesAchievement
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames
{
internal class PlayGamesAchievement : IAchievement, IAchievementDescription
{
	// Fields
	private readonly ReportProgress mProgressCallback; // 0x10
	private string mId; // 0x18
	private bool mIsIncremental; // 0x20
	private int mCurrentSteps; // 0x24
	private int mTotalSteps; // 0x28
	private double mPercentComplete; // 0x30
	private bool mCompleted; // 0x38
	private bool mHidden; // 0x39
	private DateTime mLastModifiedTime; // 0x40
	private string mTitle; // 0x48
	private string mRevealedImageUrl; // 0x50
	private string mUnlockedImageUrl; // 0x58
	private UnityWebRequest mImageFetcher; // 0x60
	private Texture2D mImage; // 0x68
	private string mDescription; // 0x70
	private ulong mPoints; // 0x78

	// Properties
	public string id { get; set; }
	public bool isIncremental { get; }
	public int currentSteps { get; }
	public int totalSteps { get; }
	public double percentCompleted { get; set; }
	public bool completed { get; }
	public bool hidden { get; }
	public DateTime lastReportedDate { get; }
	public string title { get; }
	public Texture2D image { get; }
	public string achievedDescription { get; }
	public string unachievedDescription { get; }
	public int points { get; }

	// Methods

	// RVA: 0x6E2ADC
	internal void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$.ctor @ 0x6E2ADC
		// // internal void .ctor() { }
		//
		// void FUN_006e2adc(long param_1)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x006e2af0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(param_1 + 0x1c8))();
		//   return;
		// }
	}

	// RVA: 0x6E2CE0
	internal void .ctor(ReportProgress progressCallback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$.ctor @ 0x6E2CE0
		// // internal void .ctor(ReportProgress progressCallback) { }
		//
		// void thunk_FUN_00baf96c(void)
		//
		// {
		//   FUN_00baf96c();
		//   return;
		// }
	}

	// RVA: 0x6E2DC4
	internal void .ctor(Achievement ach) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$.ctor @ 0x6E2DC4
		// // internal void .ctor(Achievement ach) { }
		//
		// void FUN_006e2dc4(void)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   long *plVar3;
		//   ulong uVar4;
		//   undefined1 in_w8;
		//   long lVar5;
		//   byte unaff_w19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   int iVar6;
		//
		//   *(undefined1 *)(unaff_x21 + 0xadc) = in_w8;
		//   iVar2 = FUN_006e2cb0();
		//   puVar1 = PTR_DAT_0142e218;
		//   if (0 < iVar2) {
		//     iVar6 = 0;
		//     do {
		//       plVar3 = (long *)FUN_006e2ce4();
		//       lVar5 = *(long *)puVar1;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar5);
		//       }
		//       uVar4 = FUN_00b9efa4(plVar3,0,0);
		//       if ((uVar4 & 1) != 0) {
		//         if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         (**(code **)(*plVar3 + 0x1a8))(plVar3,unaff_w19 & 1,*(undefined8 *)(*plVar3 + 0x1b0));
		//       }
		//       iVar6 = iVar6 + 1;
		//     } while (iVar2 != iVar6);
		//   }
		//   *(byte *)(unaff_x20 + 0x153) = unaff_w19 & 1;
		//   return;
		// }
	}

	// RVA: 0x6E30A4
	public void ReportProgress(Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$ReportProgress @ 0x6E30A4
		// // public void ReportProgress(Action<bool> callback) { }
		//
		// void FUN_006e30a4(long *param_1)
		//
		// {
		//   undefined *puVar1;
		//   uint uVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   float extraout_var;
		//   float extraout_w1;
		//   long lVar6;
		//   float fVar7;
		//   undefined4 uVar8;
		//   float fVar9;
		//   undefined8 uVar10;
		//   undefined8 uVar11;
		//   undefined4 uVar12;
		//   undefined8 uVar13;
		//   undefined4 uVar14;
		//   undefined8 uVar15;
		//   undefined8 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//   undefined8 in_stack_00000050;
		//   undefined8 in_stack_00000058;
		//   undefined8 in_stack_00000060;
		//   undefined8 in_stack_00000068;
		//   undefined8 in_stack_00000070;
		//   undefined8 in_stack_00000078;
		//   undefined8 in_stack_00000080;
		//   undefined8 in_stack_00000088;
		//   undefined8 in_stack_00000090;
		//   undefined8 in_stack_00000098;
		//   undefined8 in_stack_000000a0;
		//   undefined8 in_stack_000000a8;
		//   undefined8 in_stack_000000b0;
		//   undefined8 in_stack_000000b8;
		//   undefined8 in_stack_000000c0;
		//   undefined8 in_stack_000000c8;
		//   undefined8 in_stack_000000d0;
		//   undefined8 in_stack_000000d8;
		//   undefined8 in_stack_000000e0;
		//   undefined8 in_stack_000000e8;
		//   undefined8 in_stack_000000f0;
		//   undefined8 in_stack_000000f8;
		//   undefined8 in_stack_00000100;
		//   undefined8 in_stack_00000108;
		//
		//   if ((DAT_014c8b0f & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01441968);
		//     DAT_014c8b0f = 1;
		//   }
		//   in_stack_000000c0 = 0;
		//   in_stack_000000c8 = 0;
		//   in_stack_000000f8 = 0;
		//   in_stack_000000f0 = 0;
		//   in_stack_00000108 = 0;
		//   in_stack_00000100 = 0;
		//   in_stack_000000d8 = 0;
		//   in_stack_000000d0 = 0;
		//   in_stack_000000e8 = 0;
		//   in_stack_000000e0 = 0;
		//   FUN_006e830c(param_1);
		//   puVar1 = PTR_DAT_0145a070;
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00712110(&stack0x00000080,0);
		//   in_stack_000000f8 = in_stack_000000a8;
		//   in_stack_000000f0 = in_stack_000000a0;
		//   in_stack_00000108 = in_stack_000000b8;
		//   in_stack_00000100 = in_stack_000000b0;
		//   in_stack_000000d8 = in_stack_00000088;
		//   in_stack_000000d0 = in_stack_00000080;
		//   in_stack_000000e8 = in_stack_00000098;
		//   in_stack_000000e0 = in_stack_00000090;
		//   uVar11 = in_stack_000000a0;
		//   uVar13 = in_stack_00000090;
		//   uVar15 = in_stack_00000080;
		//   uVar10 = (**(code **)(*param_1 + 0x3d8))(param_1,*(undefined8 *)(*param_1 + 0x3e0));
		//   uVar3 = (**(code **)(*param_1 + 0x1b8))(param_1,*(undefined8 *)(*param_1 + 0x1c0));
		//   if ((uVar3 & 1) == 0) {
		//     lVar6 = param_1[0x6a];
		//     if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar3 = FUN_00b9efa4(lVar6,0,0);
		//     if ((uVar3 & 1) == 0) {
		// LAB_006e3464:
		//       if (*(char *)((long)param_1 + 0x182) == '\0') {
		//         return;
		//       }
		//       *(undefined1 *)((long)param_1 + 0x182) = 0;
		//       if (param_1[0x53] == 0) {
		//         return;
		//       }
		//       FUN_00a8b6d8(param_1[0x53],param_1,0);
		//       return;
		//     }
		//     if (param_1[0x6a] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_00765978(param_1[0x6a],0);
		//     if ((uVar3 & 1) == 0) goto LAB_006e3464;
		//   }
		//   uVar3 = (**(code **)(*param_1 + 0x1b8))(param_1,*(undefined8 *)(*param_1 + 0x1c0));
		//   if (((uVar3 & 1) != 0) && (*(char *)((long)param_1 + 0x182) == '\0')) {
		//     lVar6 = param_1[0x6a];
		//     if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar3 = FUN_00b9efa4(lVar6,0,0);
		//     if ((uVar3 & 1) != 0) {
		//       if (param_1[0x6a] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = FUN_00765978(param_1[0x6a],0);
		//       if ((uVar3 & 1) != 0) goto LAB_006e323c;
		//     }
		//     (**(code **)(*param_1 + 0x318))(param_1,*(undefined8 *)(*param_1 + 800));
		//   }
		// LAB_006e323c:
		//   fVar7 = (float)FUN_00ba33bc((long)param_1 + 0x2f4,0);
		//   if ((fVar7 <= 0.0) || (fVar7 = (float)FUN_00ba33cc((long)param_1 + 0x2f4,0), fVar7 <= 0.0)) {
		//     (**(code **)(*param_1 + 0x438))(param_1,*(undefined8 *)(*param_1 + 0x440));
		//     FUN_006e97fc(param_1);
		//     return;
		//   }
		//   if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = FUN_00711f98(0);
		//   uVar5 = FUN_006dc15c(param_1);
		//   FUN_00711df0(uVar5,0);
		//   fVar7 = *(float *)(param_1 + 0x24);
		//   uVar12 = *(undefined4 *)((long)param_1 + 0x124);
		//   uVar14 = (undefined4)param_1[0x25];
		//   FUN_00711570(*(undefined4 *)((long)param_1 + 0x11c),0);
		//   FUN_00711a68(param_1[0x11],0);
		//   uVar2 = FUN_006e7aa8(param_1);
		//   FUN_0071176c(uVar2 & 1,0);
		//   FUN_006e9860(param_1);
		//   FUN_006e92b8(param_1);
		//   if (((*(float *)((long)param_1 + 0x314) != 0.0) &&
		//       (fVar7 = *(float *)(param_1 + 99), fVar7 != 0.0)) &&
		//      ((uVar12 = 0x3f800000, *(float *)((long)param_1 + 0x314) != 1.0 || (fVar7 != 1.0)))) {
		//     uVar12 = *(undefined4 *)((long)param_1 + 0x31c);
		//     uVar14 = (undefined4)param_1[100];
		//     FUN_00726ad4(0);
		//   }
		//   if (*(float *)(param_1 + 0x61) != 0.0) {
		//     uVar8 = (**(code **)(*param_1 + 0x3d8))(param_1,*(undefined8 *)(*param_1 + 0x3e0));
		//     in_stack_000000c0 = CONCAT44(fVar7,uVar8);
		//     in_stack_000000c8 = CONCAT44(uVar14,uVar12);
		//     fVar9 = (float)FUN_00ba32a0(&stack0x000000c0,0);
		//     FUN_006e9968(param_1);
		//     FUN_006e9968(param_1);
		//     lVar6 = param_1[0x61];
		//     uVar3 = (ulong)(uint)(fVar7 + extraout_w1 * 0.5);
		//     uVar5 = FUN_00726784(fVar9 + extraout_var * 0.5,uVar3,0);
		//     FUN_007267cc((int)lVar6,uVar5,uVar3,0);
		//   }
		//   (**(code **)(*param_1 + 0x448))(param_1,*(undefined8 *)(*param_1 + 0x450));
		//   lVar6 = param_1[0x6a];
		//   if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = FUN_00b9c4f4(lVar6,0,0);
		//   if ((uVar3 & 1) == 0) {
		//     if (param_1[0x6a] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_00765978(param_1[0x6a],0);
		//     if ((uVar3 & 1) != 0) goto LAB_006e342c;
		//   }
		//   FUN_006e97fc(param_1);
		// LAB_006e342c:
		//   FUN_006e99d4(param_1);
		//   if (*(char *)((long)param_1 + 0x181) == '\0') {
		//     FUN_006e80ec(param_1);
		//     FUN_006e9cd4(param_1);
		//     (**(code **)(*param_1 + 600))(param_1,*(undefined8 *)(*param_1 + 0x260));
		//     lVar6 = FUN_006e5658(param_1);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if (*(char *)(lVar6 + 0x379) != '\0') {
		//       (**(code **)(*param_1 + 1000))
		//                 (uVar10,uVar11,uVar13,uVar15,param_1,*(undefined8 *)(*param_1 + 0x3f0));
		//     }
		//     FUN_006ea3dc(param_1);
		//   }
		//   else {
		//     *(undefined1 *)((long)param_1 + 0x181) = 0;
		//   }
		//   FUN_006eb02c(param_1);
		//   lVar6 = param_1[0xb];
		//   if (lVar6 != 0) {
		//     if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00712110(&stack0x00000080,0);
		//     in_stack_00000068 = in_stack_000000a8;
		//     in_stack_00000060 = in_stack_000000a0;
		//     in_stack_00000078 = in_stack_000000b8;
		//     in_stack_00000070 = in_stack_000000b0;
		//     in_stack_00000048 = in_stack_00000088;
		//     in_stack_00000040 = in_stack_00000080;
		//     in_stack_00000058 = in_stack_00000098;
		//     in_stack_00000050 = in_stack_00000090;
		//     FUN_00a99edc(lVar6,&stack0x00000040,0);
		//   }
		//   in_stack_000000a8 = in_stack_000000f8;
		//   in_stack_000000a0 = in_stack_000000f0;
		//   in_stack_000000b8 = in_stack_00000108;
		//   in_stack_000000b0 = in_stack_00000100;
		//   in_stack_00000088 = in_stack_000000d8;
		//   in_stack_00000080 = in_stack_000000d0;
		//   in_stack_00000098 = in_stack_000000e8;
		//   in_stack_00000090 = in_stack_000000e0;
		//   if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_007121b8();
		//   FUN_00711df0(uVar4,0);
		//   *(undefined1 *)(param_1 + 0x32) = 0;
		//   return;
		// }
	}

	// RVA: 0x6E38B0
	private Texture2D LoadImage() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$LoadImage @ 0x6E38B0
		// // private Texture2D LoadImage() { }
		//
		// void FUN_006e38b0(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   long lVar5;
		//   long *plVar6;
		//   ulong uVar7;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//
		//   puVar4 = PTR_DAT_01459ec8;
		//   puVar3 = PTR_DAT_0144b470;
		//   puVar2 = PTR_DAT_0142e218;
		//   if (-1 < unaff_w21) {
		//     do {
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_00bafc40();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       plVar6 = (long *)FUN_00880360(lVar5,*(undefined8 *)puVar4);
		//       lVar5 = *(long *)puVar2;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar5);
		//       }
		//       uVar7 = FUN_00b9efa4(plVar6,0,0);
		//       if ((plVar6 != (long *)0x0) && ((uVar7 & 1) != 0)) {
		//         if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         (**(code **)(*unaff_x19 + 0x2f8))();
		//         bVar1 = *(byte *)(*(long *)puVar3 + 0x120);
		//         if ((bVar1 <= *(byte *)(*plVar6 + 0x120)) &&
		//            (*(long *)(*(long *)(*plVar6 + 200) + (ulong)bVar1 * 8 + -8) == *(long *)puVar3)) {
		//           FUN_006e3844(plVar6);
		//         }
		//       }
		//       unaff_w21 = unaff_w21 + -1;
		//     } while (-1 < unaff_w21);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E3A04
	public string get_id() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$get_id @ 0x6E3A04
		// // public string get_id() { }
		//
		// void FUN_006e3a04(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long unaff_x20;
		//   int iVar7;
		//
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar3 = FUN_00baf96c();
		//   puVar2 = PTR_DAT_01459ec8;
		//   puVar1 = PTR_DAT_0142e218;
		//   if (0 < iVar3) {
		//     iVar7 = 0;
		//     do {
		//       lVar4 = FUN_00c2a1dc();
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = FUN_00bafc40(lVar4,iVar7,0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = FUN_00880360(lVar4,*(undefined8 *)puVar2);
		//       lVar6 = *(long *)puVar1;
		//       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar6);
		//       }
		//       uVar5 = FUN_00b9c4f4(lVar4,0,0);
		//       if ((uVar5 & 1) == 0) {
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         *(undefined1 *)(lVar4 + 0x155) = 1;
		//         *(undefined1 *)(lVar4 + 0x150) = 1;
		//       }
		//       iVar7 = iVar7 + 1;
		//     } while (iVar3 != iVar7);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E3A0C
	public void set_id(string value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$set_id @ 0x6E3A0C
		// // public void set_id(string value) { }
		//
		// void FUN_006e3a0c(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   int iVar7;
		//
		//   iVar3 = FUN_00baf96c();
		//   puVar2 = PTR_DAT_01459ec8;
		//   puVar1 = PTR_DAT_0142e218;
		//   if (0 < iVar3) {
		//     iVar7 = 0;
		//     do {
		//       lVar4 = FUN_00c2a1dc();
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = FUN_00bafc40(lVar4,iVar7,0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = FUN_00880360(lVar4,*(undefined8 *)puVar2);
		//       lVar6 = *(long *)puVar1;
		//       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar6);
		//       }
		//       uVar5 = FUN_00b9c4f4(lVar4,0,0);
		//       if ((uVar5 & 1) == 0) {
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         *(undefined1 *)(lVar4 + 0x155) = 1;
		//         *(undefined1 *)(lVar4 + 0x150) = 1;
		//       }
		//       iVar7 = iVar7 + 1;
		//     } while (iVar3 != iVar7);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E3A14
	public bool get_isIncremental() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$get_isIncremental @ 0x6E3A14
		// // public bool get_isIncremental() { }
		//
		// void FUN_006e3a14(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   int iVar7;
		//
		//   iVar3 = FUN_00baf96c();
		//   puVar2 = PTR_DAT_01459ec8;
		//   puVar1 = PTR_DAT_0142e218;
		//   if (0 < iVar3) {
		//     iVar7 = 0;
		//     do {
		//       lVar4 = FUN_00c2a1dc();
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = FUN_00bafc40(lVar4,iVar7,0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = FUN_00880360(lVar4,*(undefined8 *)puVar2);
		//       lVar6 = *(long *)puVar1;
		//       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar6);
		//       }
		//       uVar5 = FUN_00b9c4f4(lVar4,0,0);
		//       if ((uVar5 & 1) == 0) {
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         *(undefined1 *)(lVar4 + 0x155) = 1;
		//         *(undefined1 *)(lVar4 + 0x150) = 1;
		//       }
		//       iVar7 = iVar7 + 1;
		//     } while (iVar3 != iVar7);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E3A1C
	public int get_currentSteps() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$get_currentSteps @ 0x6E3A1C
		// // public int get_currentSteps() { }
		//
		// void FUN_006e3a1c(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   int unaff_w20;
		//   int iVar6;
		//
		//   puVar2 = PTR_DAT_01459ec8;
		//   puVar1 = PTR_DAT_0142e218;
		//   if (0 < unaff_w20) {
		//     iVar6 = 0;
		//     do {
		//       lVar3 = FUN_00c2a1dc();
		//       if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar3 = FUN_00bafc40(lVar3,iVar6,0);
		//       if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar3 = FUN_00880360(lVar3,*(undefined8 *)puVar2);
		//       lVar5 = *(long *)puVar1;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar5);
		//       }
		//       uVar4 = FUN_00b9c4f4(lVar3,0,0);
		//       if ((uVar4 & 1) == 0) {
		//         if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         *(undefined1 *)(lVar3 + 0x155) = 1;
		//         *(undefined1 *)(lVar3 + 0x150) = 1;
		//       }
		//       iVar6 = iVar6 + 1;
		//     } while (unaff_w20 != iVar6);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E3A24
	public int get_totalSteps() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$get_totalSteps @ 0x6E3A24
		// // public int get_totalSteps() { }
		//
		// void FUN_006e3a24(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   int unaff_w20;
		//   int iVar6;
		//
		//   puVar2 = PTR_DAT_01459ec8;
		//   puVar1 = PTR_DAT_0142e218;
		//   iVar6 = 0;
		//   do {
		//     lVar3 = FUN_00c2a1dc();
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar3 = FUN_00bafc40(lVar3,iVar6,0);
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar3 = FUN_00880360(lVar3,*(undefined8 *)puVar2);
		//     lVar5 = *(long *)puVar1;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar5);
		//     }
		//     uVar4 = FUN_00b9c4f4(lVar3,0,0);
		//     if ((uVar4 & 1) == 0) {
		//       if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined1 *)(lVar3 + 0x155) = 1;
		//       *(undefined1 *)(lVar3 + 0x150) = 1;
		//     }
		//     iVar6 = iVar6 + 1;
		//   } while (unaff_w20 != iVar6);
		//   return;
		// }
	}

	// RVA: 0x6E3A2C
	public double get_percentCompleted() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$get_percentCompleted @ 0x6E3A2C
		// // public double get_percentCompleted() { }
		//
		// void FUN_006e3a2c(void)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   int unaff_w20;
		//   int iVar4;
		//   long unaff_x23;
		//   undefined8 *puVar5;
		//   long unaff_x24;
		//   long *plVar6;
		//
		//   puVar5 = *(undefined8 **)(unaff_x23 + 0xec8);
		//   plVar6 = *(long **)(unaff_x24 + 0x218);
		//   iVar4 = 0;
		//   do {
		//     lVar1 = FUN_00c2a1dc();
		//     if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar1 = FUN_00bafc40(lVar1,iVar4,0);
		//     if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar1 = FUN_00880360(lVar1,*puVar5);
		//     lVar3 = *plVar6;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar3);
		//     }
		//     uVar2 = FUN_00b9c4f4(lVar1,0,0);
		//     if ((uVar2 & 1) == 0) {
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined1 *)(lVar1 + 0x155) = 1;
		//       *(undefined1 *)(lVar1 + 0x150) = 1;
		//     }
		//     iVar4 = iVar4 + 1;
		//   } while (unaff_w20 != iVar4);
		//   return;
		// }
	}

	// RVA: 0x6E3A34
	public void set_percentCompleted(double value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$set_percentCompleted @ 0x6E3A34
		// // public void set_percentCompleted(double value) { }
		//
		// void FUN_006e3a34(void)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   int unaff_w20;
		//   int iVar4;
		//   undefined8 *unaff_x23;
		//   long *unaff_x24;
		//
		//   iVar4 = 0;
		//   do {
		//     lVar1 = FUN_00c2a1dc();
		//     if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar1 = FUN_00bafc40(lVar1,iVar4,0);
		//     if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar1 = FUN_00880360(lVar1,*unaff_x23);
		//     lVar3 = *unaff_x24;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar3);
		//     }
		//     uVar2 = FUN_00b9c4f4(lVar1,0,0);
		//     if ((uVar2 & 1) == 0) {
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined1 *)(lVar1 + 0x155) = 1;
		//       *(undefined1 *)(lVar1 + 0x150) = 1;
		//     }
		//     iVar4 = iVar4 + 1;
		//   } while (unaff_w20 != iVar4);
		//   return;
		// }
	}

	// RVA: 0x6E39FC
	public bool get_completed() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$get_completed @ 0x6E39FC
		// // public bool get_completed() { }
		//
		// void FUN_006e39fc(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   int iVar7;
		//
		//   lVar4 = FUN_00c2a1dc();
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar3 = FUN_00baf96c(lVar4,0);
		//   puVar2 = PTR_DAT_01459ec8;
		//   puVar1 = PTR_DAT_0142e218;
		//   if (0 < iVar3) {
		//     iVar7 = 0;
		//     do {
		//       lVar4 = FUN_00c2a1dc();
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = FUN_00bafc40(lVar4,iVar7,0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = FUN_00880360(lVar4,*(undefined8 *)puVar2);
		//       lVar6 = *(long *)puVar1;
		//       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar6);
		//       }
		//       uVar5 = FUN_00b9c4f4(lVar4,0,0);
		//       if ((uVar5 & 1) == 0) {
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         *(undefined1 *)(lVar4 + 0x155) = 1;
		//         *(undefined1 *)(lVar4 + 0x150) = 1;
		//       }
		//       iVar7 = iVar7 + 1;
		//     } while (iVar3 != iVar7);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E39F4
	public bool get_hidden() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$get_hidden @ 0x6E39F4
		// // public bool get_hidden() { }
		//
		// void FUN_006e39f4(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   int iVar7;
		//
		//   lVar4 = FUN_00c2a1dc();
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar3 = FUN_00baf96c(lVar4,0);
		//   puVar2 = PTR_DAT_01459ec8;
		//   puVar1 = PTR_DAT_0142e218;
		//   if (0 < iVar3) {
		//     iVar7 = 0;
		//     do {
		//       lVar4 = FUN_00c2a1dc();
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = FUN_00bafc40(lVar4,iVar7,0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = FUN_00880360(lVar4,*(undefined8 *)puVar2);
		//       lVar6 = *(long *)puVar1;
		//       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar6);
		//       }
		//       uVar5 = FUN_00b9c4f4(lVar4,0,0);
		//       if ((uVar5 & 1) == 0) {
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         *(undefined1 *)(lVar4 + 0x155) = 1;
		//         *(undefined1 *)(lVar4 + 0x150) = 1;
		//       }
		//       iVar7 = iVar7 + 1;
		//     } while (iVar3 != iVar7);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E3A3C
	public DateTime get_lastReportedDate() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$get_lastReportedDate @ 0x6E3A3C
		// // public DateTime get_lastReportedDate() { }
		//
		// void FUN_006e3a3c(void)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   int unaff_w20;
		//   int unaff_w21;
		//   undefined8 *unaff_x23;
		//   long *unaff_x24;
		//   undefined1 unaff_w25;
		//
		//   do {
		//     lVar1 = FUN_00c2a1dc();
		//     if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar1 = FUN_00bafc40(lVar1,unaff_w21,0);
		//     if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar1 = FUN_00880360(lVar1,*unaff_x23);
		//     lVar3 = *unaff_x24;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar3);
		//     }
		//     uVar2 = FUN_00b9c4f4(lVar1,0,0);
		//     if ((uVar2 & 1) == 0) {
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined1 *)(lVar1 + 0x155) = unaff_w25;
		//       *(undefined1 *)(lVar1 + 0x150) = unaff_w25;
		//     }
		//     unaff_w21 = unaff_w21 + 1;
		//   } while (unaff_w20 != unaff_w21);
		//   return;
		// }
	}

	// RVA: 0x6E3A44
	public string get_title() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$get_title @ 0x6E3A44
		// // public string get_title() { }
		//
		// void FUN_006e3a44(void)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   int unaff_w20;
		//   int unaff_w21;
		//   undefined8 *unaff_x23;
		//   long *unaff_x24;
		//   undefined1 unaff_w25;
		//
		//   do {
		//     lVar1 = FUN_00c2a1dc();
		//     if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar1 = FUN_00bafc40(lVar1,unaff_w21,0);
		//     if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar1 = FUN_00880360(lVar1,*unaff_x23);
		//     lVar3 = *unaff_x24;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar3);
		//     }
		//     uVar2 = FUN_00b9c4f4(lVar1,0,0);
		//     if ((uVar2 & 1) == 0) {
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined1 *)(lVar1 + 0x155) = unaff_w25;
		//       *(undefined1 *)(lVar1 + 0x150) = unaff_w25;
		//     }
		//     unaff_w21 = unaff_w21 + 1;
		//   } while (unaff_w20 != unaff_w21);
		//   return;
		// }
	}

	// RVA: 0x6E3A4C
	public Texture2D get_image() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$get_image @ 0x6E3A4C
		// // public Texture2D get_image() { }
		//
		// void FUN_006e3a4c(void)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   int unaff_w20;
		//   int unaff_w21;
		//   long unaff_x22;
		//   undefined8 *unaff_x23;
		//   long *unaff_x24;
		//   undefined1 unaff_w25;
		//
		//   while( true ) {
		//     if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar1 = FUN_00bafc40(unaff_x22,unaff_w21,0);
		//     if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar1 = FUN_00880360(lVar1,*unaff_x23);
		//     lVar3 = *unaff_x24;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar3);
		//     }
		//     uVar2 = FUN_00b9c4f4(lVar1,0,0);
		//     if ((uVar2 & 1) == 0) {
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined1 *)(lVar1 + 0x155) = unaff_w25;
		//       *(undefined1 *)(lVar1 + 0x150) = unaff_w25;
		//     }
		//     unaff_w21 = unaff_w21 + 1;
		//     if (unaff_w20 == unaff_w21) break;
		//     unaff_x22 = FUN_00c2a1dc();
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E3A50
	public string get_achievedDescription() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$get_achievedDescription @ 0x6E3A50
		// // public string get_achievedDescription() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E3A58
	public string get_unachievedDescription() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$get_unachievedDescription @ 0x6E3A58
		// // public string get_unachievedDescription() { }
		//
		// void FUN_006e3a58(long param_1)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   int unaff_w20;
		//   int unaff_w21;
		//   undefined8 *unaff_x23;
		//   long *unaff_x24;
		//   undefined1 unaff_w25;
		//
		//   while( true ) {
		//     lVar1 = FUN_00bafc40(param_1,unaff_w21,0);
		//     if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar1 = FUN_00880360(lVar1,*unaff_x23);
		//     lVar3 = *unaff_x24;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar3);
		//     }
		//     uVar2 = FUN_00b9c4f4(lVar1,0,0);
		//     if ((uVar2 & 1) == 0) {
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined1 *)(lVar1 + 0x155) = unaff_w25;
		//       *(undefined1 *)(lVar1 + 0x150) = unaff_w25;
		//     }
		//     unaff_w21 = unaff_w21 + 1;
		//     if (unaff_w20 == unaff_w21) break;
		//     param_1 = FUN_00c2a1dc();
		//     if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E3A60
	public int get_points() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesAchievement$$get_points @ 0x6E3A60
		// // public int get_points() { }
		//
		// void FUN_006e3a60(long param_1,ulong param_2,undefined8 param_3)
		//
		// {
		//   uint uVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   uint unaff_w20;
		//   ulong unaff_x21;
		//   undefined8 *unaff_x23;
		//   long *unaff_x24;
		//   undefined1 unaff_w25;
		//
		//   while( true ) {
		//     lVar2 = FUN_00bafc40(param_1,param_2,param_3);
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar2 = FUN_00880360(lVar2,*unaff_x23);
		//     lVar4 = *unaff_x24;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar4);
		//     }
		//     uVar3 = FUN_00b9c4f4(lVar2,0,0);
		//     if ((uVar3 & 1) == 0) {
		//       if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined1 *)(lVar2 + 0x155) = unaff_w25;
		//       *(undefined1 *)(lVar2 + 0x150) = unaff_w25;
		//     }
		//     uVar1 = (int)unaff_x21 + 1;
		//     param_2 = (ulong)uVar1;
		//     if (unaff_w20 == uVar1) break;
		//     param_1 = FUN_00c2a1dc();
		//     if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     param_3 = 0;
		//     unaff_x21 = param_2;
		//   }
		//   return;
		// }
	}
}
}
