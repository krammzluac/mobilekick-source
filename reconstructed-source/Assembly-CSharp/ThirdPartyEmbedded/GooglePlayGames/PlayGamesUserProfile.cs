// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3992 | Namespace: GooglePlayGames | Type: PlayGamesUserProfile
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames
{
public class PlayGamesUserProfile : IUserProfile
{
	// Fields
	private string mDisplayName; // 0x10
	private string mPlayerId; // 0x18
	private string mAvatarUrl; // 0x20
	private bool mImageLoading; // 0x28
	private Texture2D mImage; // 0x30

	// Properties
	public string userName { get; }
	public string id { get; }
	public string gameId { get; }
	public bool isFriend { get; }
	public UserState state { get; }
	public Texture2D image { get; }
	public string AvatarURL { get; }

	// Methods

	// RVA: 0x6E4B80
	internal void .ctor(string displayName, string playerId, string avatarUrl) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile$$.ctor @ 0x6E4B80
		// // internal void .ctor(string displayName, string playerId, string avatarUrl) { }
		//
		// void FUN_006e4b80(long param_1,undefined8 param_2,undefined4 param_3)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   ulong uVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   float unaff_s8;
		//   float unaff_s9;
		//   undefined8 in_stack_00000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   do {
		//     uVar11 = (undefined4)in_stack_00000008;
		//     uVar12 = (undefined4)((ulong)in_stack_00000008 >> 0x20);
		//     (**(code **)(param_1 + 1000))(param_2,unaff_x23,*(undefined8 *)(param_1 + 0x3f0));
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = param_3;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = param_3;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = param_3;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar10 = FUN_00ba33bc(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3c54(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3cc0(lVar5,0);
		//         FUN_00ba323c(uVar8,uVar9,uVar10,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e498c:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e498c;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = param_3;
		//     uStack0000000000000018 = uVar11;
		//     uStack000000000000001c = uVar12;
		//     uVar7 = FUN_00ba3280(&stack0x00000010,0);
		//     if (plVar1 == (long *)0x0) {
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//       uStack0000000000000014 = param_3;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       fVar6 = (float)FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar4 = FUN_00ba3c54(lVar5,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//       uStack0000000000000014 = param_3;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar8 = FUN_00ba33bc(&stack0x00000010,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//       uStack0000000000000014 = param_3;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//       uVar7 = (ulong)(uint)((float)uVar7 + (float)iVar3);
		//       fVar6 = (fVar6 - unaff_s9) + (float)iVar4;
		//     }
		//     else {
		//       uStack0000000000000010 =
		//            (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//       uStack0000000000000014 = param_3;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       fVar6 = (float)FUN_00ba3290(&stack0x00000010,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//       uStack0000000000000014 = param_3;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar8 = FUN_00ba33bc(&stack0x00000010,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//       uStack0000000000000014 = param_3;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//       fVar6 = fVar6 - unaff_s9;
		//     }
		//     in_stack_00000008 = 0;
		//     FUN_00ba323c(uVar7,fVar6,uVar8,uVar9);
		//     param_1 = *unaff_x23;
		//     param_2 = 0;
		//     param_3 = 0;
		//   } while( true );
		// }
	}

	// RVA: 0x6E5740
	protected void ResetIdentity(string displayName, string playerId, string avatarUrl) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile$$ResetIdentity @ 0x6E5740
		// // protected void ResetIdentity(string displayName, string playerId, string avatarUrl) { }
		//
		// void FUN_006e5740(long param_1,long param_2)
		//
		// {
		//   bool in_CY;
		//   ulong uVar1;
		//   long *plVar2;
		//   long lVar3;
		//   long in_x9;
		//   undefined8 uVar4;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//
		//   if ((!in_CY) || (*(long *)(*(long *)(param_1 + 200) + in_x9 * 8 + -8) != param_2)) {
		//     if (((*(byte *)(param_2 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       param_2 = *unaff_x21;
		//     }
		//     lVar3 = *unaff_x22;
		//     uVar4 = *(undefined8 *)(*(long *)(param_2 + 0xb8) + 0x10);
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar3);
		//     }
		//     uVar1 = FUN_00b9efa4(uVar4,0,0);
		//     if ((uVar1 & 1) == 0) {
		//       plVar2 = (long *)thunk_FUN_005574d0();
		//       if (plVar2 != (long *)0x0) {
		//         uVar4 = (**(code **)(*plVar2 + 0x198))(plVar2,*(undefined8 *)(*plVar2 + 0x1a0));
		//         lVar3 = *unaff_x21;
		//         if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar3);
		//         }
		//         FUN_006b318c(uVar4,0);
		//         uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//         FUN_007c13bc(uVar4,*(undefined8 *)PTR_DAT_0143aa38,0);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_01422390);
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if (((*(byte *)(*unaff_x21 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x21 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E5528
	public string get_userName() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile$$get_userName @ 0x6E5528
		// // public string get_userName() { }
		//
		// void FUN_006e5528(float param_1,float param_2)
		//
		// {
		//   undefined *puVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long *unaff_x19;
		//   long lVar5;
		//
		//   puVar1 = PTR_DAT_0142e218;
		//   if (param_1 < param_2 != (NAN(param_1) || NAN(param_2))) {
		//     lVar5 = unaff_x19[0x80];
		//     if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_00b9efa4(lVar5,0,0);
		//     if ((uVar2 & 1) != 0) {
		//       if (unaff_x19[0x80] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = FUN_006e5a4c(unaff_x19[0x80]);
		//       if ((uVar2 & 1) == 0) goto LAB_006e561c;
		//       if (unaff_x19[0x80] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = FUN_006de400(unaff_x19[0x80]);
		//       lVar5 = *(long *)puVar1;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar5);
		//       }
		//       uVar2 = FUN_00b9efa4(uVar3,0,0);
		//       if ((uVar2 & 1) != 0) {
		//         if (unaff_x19[0x80] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         plVar4 = (long *)FUN_006de400(unaff_x19[0x80]);
		//         if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar2 = (**(code **)(*plVar4 + 0x1b8))(plVar4,*(undefined8 *)(*plVar4 + 0x1c0));
		//         if ((uVar2 & 1) == 0) goto LAB_006e561c;
		//       }
		//     }
		//     FUN_006de0d4();
		//     return;
		//   }
		// LAB_006e561c:
		//   uVar2 = (**(code **)(*unaff_x19 + 0x1b8))();
		//   if ((uVar2 & 1) != 0) {
		//     (**(code **)(*unaff_x19 + 0x1c8))();
		//     unaff_x19[0x86] = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E5884
	public string get_id() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile$$get_id @ 0x6E5884
		// // public string get_id() { }
		//
		// void FUN_006e5884(undefined8 param_1)
		//
		// {
		//   undefined8 uVar1;
		//
		//   FUN_005013d0(param_1);
		//   FUN_006b318c();
		//   uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//   FUN_007c13bc(uVar1,*(undefined8 *)PTR_DAT_0143aa38,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_01422390);
		// }
	}

	// RVA: 0x6EB9FC
	public string get_gameId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile$$get_gameId @ 0x6EB9FC
		// // public string get_gameId() { }
		//
		// void FUN_006eb9fc(void)
		//
		// {
		//   FUN_00c955e4();
		//   return;
		// }
	}

	// RVA: 0x6EBA04
	public bool get_isFriend() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile$$get_isFriend @ 0x6EBA04
		// // public bool get_isFriend() { }
		//
		// void FUN_006eba04(void)
		//
		// {
		//   FUN_00c955e4();
		//   return;
		// }
	}

	// RVA: 0x6EBA0C
	public UserState get_state() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile$$get_state @ 0x6EBA0C
		// // public UserState get_state() { }
		//
		// void FUN_006eba0c(void)
		//
		// {
		//   FUN_00c955e4();
		//   return;
		// }
	}

	// RVA: 0x6EBA14
	public Texture2D get_image() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile$$get_image @ 0x6EBA14
		// // public Texture2D get_image() { }
		//
		// void FUN_006eba14(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   undefined8 unaff_x22;
		//   undefined8 unaff_x23;
		//   long unaff_x24;
		//   undefined4 in_stack_000000b0;
		//
		//   if (*(char *)(unaff_x20 + 0x54) != '\0') {
		//     lVar1 = *unaff_x21;
		//     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar1 = *unaff_x21;
		//     }
		//     lVar1 = *(long *)(*(long *)(lVar1 + 0xb8) + 0x18);
		//     if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_01436638;
		//     *(undefined8 *)(unaff_x24 + 4) = unaff_x23;
		//     *(undefined8 *)(unaff_x24 + 0xc) = unaff_x22;
		//     FUN_00c97994(lVar1,&stack0x000000b0,uVar2);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EBB3C
	public string get_AvatarURL() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile$$get_AvatarURL @ 0x6EBB3C
		// // public string get_AvatarURL() { }
		//
		// void FUN_006ebb3c(void)
		//
		// {
		//   return;
		// }
	}

	[IteratorStateMachineAttribute]
	// RVA: 0x6EBB44
	internal IEnumerator LoadImage() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile$$LoadImage @ 0x6EBB44
		// // internal IEnumerator LoadImage() { }
		//
		// void FUN_006ebb44(undefined8 param_1,undefined8 *param_2,undefined8 *param_3)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   undefined1 auStack_88 [24];
		//   undefined8 local_70;
		//   undefined8 uStack_68;
		//   undefined8 local_60;
		//   undefined8 local_58;
		//   undefined8 uStack_50;
		//   undefined8 local_48;
		//
		//   lVar2 = FUN_0070ed34(0);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar1 = FUN_0070e3d4(lVar2,0);
		//   if (iVar1 == 2) {
		//     memcpy(auStack_88,param_2,0x58);
		//     param_3[2] = local_60;
		//     param_3[1] = uStack_68;
		//     *param_3 = local_70;
		//   }
		//   else if (iVar1 == 1) {
		//     memcpy(auStack_88,param_2,0x58);
		//     param_3[2] = local_48;
		//     param_3[1] = uStack_50;
		//     *param_3 = local_58;
		//   }
		//   else if (iVar1 == 0) {
		//     uVar4 = param_2[1];
		//     uVar3 = *param_2;
		//     param_3[2] = param_2[2];
		//     param_3[1] = uVar4;
		//     *param_3 = uVar3;
		//   }
		//   else {
		//     param_3[1] = 0;
		//     param_3[2] = 0;
		//     *param_3 = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EBBE4
	public override bool Equals(object obj) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile$$Equals @ 0x6EBBE4
		// // public override bool Equals(object obj) { }
		//
		// void FUN_006ebbe4(void)
		//
		// {
		//   undefined8 *unaff_x19;
		//   undefined8 in_stack_00000038;
		//   undefined8 in_stack_00000040;
		//
		//   unaff_x19[1] = in_stack_00000040;
		//   *unaff_x19 = in_stack_00000038;
		//   return;
		// }
	}

	// RVA: 0x6EBCF0
	public override int GetHashCode() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile$$GetHashCode @ 0x6EBCF0
		// // public override int GetHashCode() { }
		//
		// void FUN_006ebcf0(undefined1 param_1 [16])
		//
		// {
		//   long unaff_x19;
		//   undefined8 in_stack_00000030;
		//
		//   *(undefined8 *)(unaff_x19 + 0x28) = in_stack_00000030;
		//   *(long *)(unaff_x19 + 0x20) = param_1._8_8_;
		//   *(long *)(unaff_x19 + 0x18) = param_1._0_8_;
		//   return;
		// }
	}

	// RVA: 0x6EBDAC
	public override string ToString() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile$$ToString @ 0x6EBDAC
		// // public override string ToString() { }
		//
		// undefined1 FUN_006ebdac(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   ulong uVar1;
		//   long unaff_x19;
		//
		//   uVar1 = FUN_00b9c4f4(param_1,param_2,0);
		//   if (((uVar1 & 1) == 0) && (unaff_x19 = FUN_006e5bb8(), unaff_x19 == 0)) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   return *(undefined1 *)(unaff_x19 + 0x225);
		// }
	}

	// RVA: 0x6EB930
	private void setAvatarUrl(string avatarUrl) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile$$setAvatarUrl @ 0x6EB930
		// // private void setAvatarUrl(string avatarUrl) { }
		//
		// void FUN_006eb930(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   undefined *puVar3;
		//   undefined4 uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   void *unaff_x20;
		//   undefined8 uVar7;
		//   long unaff_x29;
		//   undefined4 in_stack_000000b0;
		//   undefined8 uStack00000000000000b4;
		//   undefined8 uStack00000000000000bc;
		//   undefined8 uStack000000000000010c;
		//   undefined8 uStack0000000000000114;
		//
		//   uVar4 = FUN_00aa5ad0();
		//   uVar1 = *(undefined8 *)(unaff_x19 + 0x78);
		//   uVar2 = *(undefined8 *)(unaff_x19 + 0x80);
		//   memcpy(&stack0x000000b0,unaff_x20,0x58);
		//   puVar3 = PTR_DAT_01438a40;
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   memcpy(&stack0x00000058,&stack0x000000b0,0x58);
		//   uVar5 = FUN_006ebe14(&stack0x00000058);
		//   if ((uVar5 & 1) == 0) {
		//     if (*(char *)((long)unaff_x20 + 0x54) != '\0') {
		//       lVar6 = *(long *)puVar3;
		//       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar6 = *(long *)puVar3;
		//       }
		//       lVar6 = *(long *)(*(long *)(lVar6 + 0xb8) + 0x18);
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_000000b0 = uVar4;
		//       uStack00000000000000b4 = uVar1;
		//       uStack00000000000000bc = uVar2;
		//       FUN_00c97994(lVar6,&stack0x000000b0,*(undefined8 *)PTR_DAT_01436638);
		//     }
		//   }
		//   else {
		//     lVar6 = *(long *)puVar3;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar6 = *(long *)puVar3;
		//     }
		//     lVar6 = *(long *)(*(long *)(lVar6 + 0xb8) + 0x18);
		//     memcpy(&stack0x00000000,unaff_x20,0x58);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = *(undefined8 *)PTR_DAT_01441048;
		//     *(undefined4 *)(unaff_x29 + -0x58) = uVar4;
		//     uStack000000000000010c = uVar1;
		//     uStack0000000000000114 = uVar2;
		//     memcpy(&stack0x000000b0,&stack0x00000000,0x58);
		//     FUN_00c955e4(lVar6,unaff_x29 + -0x58,&stack0x000000b0,uVar7);
		//   }
		//   return;
		// }
	}
}
}
