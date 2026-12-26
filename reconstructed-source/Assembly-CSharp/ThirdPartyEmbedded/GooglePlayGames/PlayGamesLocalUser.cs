// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3973 | Namespace: GooglePlayGames | Type: PlayGamesLocalUser
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames
{
public class PlayGamesLocalUser : PlayGamesUserProfile, ILocalUser, IUserProfile
{
	// Fields
	internal PlayGamesPlatform mPlatform; // 0x38
	private string emailAddress; // 0x40
	private PlayerStats mStats; // 0x48

	// Properties
	public IUserProfile[] friends { get; }
	public bool authenticated { get; }
	public bool underage { get; }
	public string userName { get; }
	public string id { get; }
	public bool isFriend { get; }
	public UserState state { get; }
	public string AvatarURL { get; }
	public string Email { get; }

	// Methods

	// RVA: 0x6E4B00
	internal void .ctor(PlayGamesPlatform plaf) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$.ctor @ 0x6E4B00
		// // internal void .ctor(PlayGamesPlatform plaf) { }
		//
		// void FUN_006e4b00(long param_1,undefined1 param_2 [16],undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5,long *param_6)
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
		//   int unaff_w24;
		//   int unaff_w25;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   undefined8 uVar6;
		//   undefined8 uVar7;
		//   undefined8 uVar8;
		//   undefined4 uVar9;
		//   float fVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   float unaff_s8;
		//   float unaff_s9;
		//   ulong unaff_d10;
		//   float unaff_s11;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e4b00:
		//   uVar12 = (undefined4)param_5;
		//   uVar11 = (undefined4)param_4;
		//   uVar9 = (undefined4)param_3;
		//   uStack0000000000000010 = (**(code **)(param_1 + 0x3d8))(param_6,*(undefined8 *)(param_1 + 0x3e0));
		//   uStack0000000000000014 = uVar9;
		//   uStack0000000000000018 = uVar11;
		//   uStack000000000000001c = uVar12;
		//   uVar6 = FUN_00ba33bc(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar9;
		//   uStack0000000000000018 = uVar11;
		//   uStack000000000000001c = uVar12;
		//   uVar7 = FUN_00ba33cc(&stack0x00000010,0);
		//   unaff_d10 = (ulong)(uint)((float)unaff_d10 + (float)unaff_w24);
		//   fVar10 = (unaff_s11 - unaff_s9) + (float)unaff_w25;
		//   param_6 = unaff_x23;
		//   do {
		//     FUN_00ba323c(unaff_d10,fVar10,uVar6,uVar7);
		//     param_3 = 0;
		//     param_4 = 0;
		//     param_5 = 0;
		//     (**(code **)(*param_6 + 1000))(0,param_6,*(undefined8 *)(*param_6 + 0x3f0));
		//     uVar12 = (undefined4)param_5;
		//     uVar11 = (undefined4)param_4;
		//     uVar9 = (undefined4)param_3;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar9;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar6 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar9;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar7 = FUN_00ba3290(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar9;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar8 = FUN_00ba33bc(&stack0x00000010,0);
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
		//         FUN_00ba323c(uVar6,uVar7,uVar8,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4);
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
		//     param_6 = (long *)FUN_00880360(lVar5,*unaff_x26);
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
		//     if (param_6 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_3;
		//     uStack0000000000000018 = (undefined4)param_4;
		//     uStack000000000000001c = (undefined4)param_5;
		//     unaff_d10 = FUN_00ba3280(&stack0x00000010,0);
		//     uVar12 = (undefined4)param_5;
		//     uVar11 = (undefined4)param_4;
		//     uVar9 = (undefined4)param_3;
		//     if (plVar1 == (long *)0x0) break;
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = uVar9;
		//     uStack0000000000000018 = uVar11;
		//     uStack000000000000001c = uVar12;
		//     fVar10 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = uVar9;
		//     uStack0000000000000018 = uVar11;
		//     uStack000000000000001c = uVar12;
		//     uVar6 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = uVar9;
		//     uStack0000000000000018 = uVar11;
		//     uStack000000000000001c = uVar12;
		//     uVar7 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar10 = fVar10 - unaff_s9;
		//   } while( true );
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   unaff_w24 = FUN_00ba3b7c(lVar5,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_3;
		//   uStack0000000000000018 = (undefined4)param_4;
		//   uStack000000000000001c = (undefined4)param_5;
		//   unaff_s11 = (float)FUN_00ba3290(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   unaff_w25 = FUN_00ba3c54(lVar5,0);
		//   param_1 = *param_6;
		//   unaff_x23 = param_6;
		//   goto code_r0x006e4b00;
		// }
	}

	// RVA: 0x6E4BD0
	public void Authenticate(Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$Authenticate @ 0x6E4BD0
		// // public void Authenticate(Action<bool> callback) { }
		//
		// void FUN_006e4bd0(long param_1,undefined8 param_2,undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5,undefined8 param_6)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long lVar3;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   float unaff_s8;
		//   float unaff_s9;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   in_stack_00000010 = (**(code **)(param_1 + 0x3d8))(param_6,*(undefined8 *)(param_1 + 0x3e0));
		//   uStack0000000000000014 = param_3;
		//   in_stack_00000018 = param_4;
		//   uStack000000000000001c = param_5;
		//   uVar4 = FUN_00ba3290(&stack0x00000010,0);
		//   in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   uStack0000000000000014 = param_3;
		//   in_stack_00000018 = param_4;
		//   uStack000000000000001c = param_5;
		//   uVar5 = FUN_00ba33bc(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = FUN_0071e644();
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar1 = FUN_00ba3c54(lVar3,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = FUN_0071e644();
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar2 = FUN_00ba3cc0(lVar3,0);
		//   FUN_00ba323c(param_2,uVar4,uVar5,(unaff_s8 - unaff_s9) + (float)iVar1 + (float)iVar2);
		//   (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6E4C10
	public void Authenticate(Action<bool, string> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$Authenticate @ 0x6E4C10
		// // public void Authenticate(Action<bool, string> callback) { }
		//
		// void FUN_006e4c10(undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
		//                  undefined8 param_5)
		//
		// {
		//   long lVar1;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uStack0000000000000010 = param_1;
		//   uStack0000000000000014 = param_2;
		//   uStack0000000000000018 = param_3;
		//   uStack000000000000001c = param_4;
		//   FUN_00ba33bc(param_5,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar1 = FUN_0071e644();
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_00ba3c54(lVar1,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar1 = FUN_0071e644();
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_00ba3cc0(lVar1,0);
		//   FUN_00ba323c();
		//   (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6E4C50
	public void Authenticate(Action<bool> callback, bool silent) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$Authenticate @ 0x6E4C50
		// // public void Authenticate(Action<bool> callback, bool silent) { }
		//
		// void FUN_006e4c50(void)
		//
		// {
		//   long lVar1;
		//   long *unaff_x19;
		//   long unaff_x20;
		//
		//   FUN_00ba3c54();
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar1 = FUN_0071e644();
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_00ba3cc0(lVar1,0);
		//   FUN_00ba323c();
		//   (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6E4D50
	public void Authenticate(Action<bool, string> callback, bool silent) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$Authenticate @ 0x6E4D50
		// // public void Authenticate(Action<bool, string> callback, bool silent) { }
		//
		// undefined8 FUN_006e4d50(void)
		//
		// {
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   long unaff_x20;
		//
		//   *(undefined1 *)(unaff_x20 + 0xae4) = 1;
		//   if (*(long *)(unaff_x19 + 0x410) != 0) {
		//     uVar1 = FUN_00716afc(*(long *)(unaff_x19 + 0x410),0);
		//     uVar2 = FUN_00bd798c(uVar1,0);
		//     if ((uVar2 & 1) == 0) {
		//       return *(undefined8 *)(unaff_x19 + 0x410);
		//     }
		//   }
		//   uVar2 = FUN_00bd798c(*(undefined8 *)(unaff_x19 + 0x408),0);
		//   if ((uVar2 & 1) == 0) {
		//     lVar3 = FUN_006dc15c();
		//     lVar4 = *(long *)PTR_DAT_0142e218;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar4);
		//     }
		//     uVar2 = FUN_00b9efa4(lVar3,0,0);
		//     if ((uVar2 & 1) != 0) {
		//       if (lVar3 != 0) {
		//         uVar1 = FUN_00723254(lVar3,*(undefined8 *)(unaff_x19 + 0x408),0);
		//         return uVar1;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x6E4E64
	public void LoadFriends(Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$LoadFriends @ 0x6E4E64
		// // public void LoadFriends(Action<bool> callback) { }
		//
		// undefined8 FUN_006e4e64(undefined8 param_1)
		//
		// {
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   long lVar4;
		//   long unaff_x19;
		//
		//   uVar1 = FUN_00716afc(param_1,0);
		//   uVar2 = FUN_00bd798c(uVar1,0);
		//   if ((uVar2 & 1) == 0) {
		//     uVar1 = *(undefined8 *)(unaff_x19 + 0x420);
		//   }
		//   else {
		//     uVar2 = FUN_00bd798c(*(undefined8 *)(unaff_x19 + 0x418),0);
		//     uVar1 = 0;
		//     if ((uVar2 & 1) == 0) {
		//       lVar3 = FUN_006dc15c();
		//       lVar4 = *(long *)PTR_DAT_0142e218;
		//       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar4);
		//       }
		//       uVar2 = FUN_00b9efa4(lVar3,0,0);
		//       uVar1 = 0;
		//       if ((uVar2 & 1) != 0) {
		//         if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar1 = FUN_00723254(lVar3,*(undefined8 *)(unaff_x19 + 0x418),0);
		//         return uVar1;
		//       }
		//     }
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0x6E4FD4
	public IUserProfile[] get_friends() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$get_friends @ 0x6E4FD4
		// // public IUserProfile[] get_friends() { }
		//
		// undefined8 FUN_006e4fd4(void)
		//
		// {
		//   ulong uVar1;
		//   long *plVar2;
		//   int in_w8;
		//   long unaff_x19;
		//
		//   if (in_w8 == 0) {
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00b9c4f4();
		//   if ((uVar1 & 1) != 0) {
		//     plVar2 = (long *)FUN_00870fe4();
		//     *(long **)(unaff_x19 + 0x428) = plVar2;
		//     if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     (**(code **)(*plVar2 + 0x468))(plVar2,*(undefined8 *)(*plVar2 + 0x470));
		//   }
		//   return *(undefined8 *)(unaff_x19 + 0x428);
		// }
	}

	// RVA: 0x6E5110
	public string GetIdToken() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$GetIdToken @ 0x6E5110
		// // public string GetIdToken() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E522C
	public bool get_authenticated() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$get_authenticated @ 0x6E522C
		// // public bool get_authenticated() { }
		//
		// long * FUN_006e522c(undefined1 param_1 [16],undefined1 param_2 [16],undefined4 param_3,
		//                    undefined4 param_4,undefined8 param_5,undefined8 param_6,undefined8 param_7)
		//
		// {
		//   long *plVar1;
		//   long *plVar2;
		//   long unaff_x22;
		//   undefined4 uVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   undefined4 uVar6;
		//   undefined8 in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//
		//   if ((*(byte *)(unaff_x22 + 0xae8) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0144f8f0);
		//     *(undefined1 *)(unaff_x22 + 0xae8) = 1;
		//   }
		//   in_stack_00000020 = 0;
		//   in_stack_00000028 = 0;
		//   if (((*(byte *)(*(long *)PTR_DAT_014422f0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_014422f0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00c219c4(*(undefined8 *)PTR_DAT_014314d8,0);
		//   plVar1 = (long *)FUN_006e4f2c(param_5);
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   plVar1 = (long *)(**(code **)(*plVar1 + 0x388))
		//                              (plVar1,param_6,param_7,*(undefined8 *)(*plVar1 + 0x390));
		//   uVar6 = 0;
		//   in_stack_00000018 = 0;
		//   in_stack_00000010 = 0;
		//   FUN_00a935e4(0,&stack0x00000010,0);
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006ddfd0(plVar1,in_stack_00000010,in_stack_00000018);
		//   plVar2 = (long *)FUN_006e4f2c(param_5);
		//   if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar3 = (**(code **)(*plVar2 + 0x3d8))(plVar2,*(undefined8 *)(*plVar2 + 0x3e0));
		//   in_stack_00000020 = CONCAT44(uVar6,uVar3);
		//   in_stack_00000028 = CONCAT44(param_4,param_3);
		//   uVar4 = FUN_00ba33bc(&stack0x00000020,0);
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = (**(code **)(*plVar1 + 0x3d8))(plVar1,*(undefined8 *)(*plVar1 + 0x3e0));
		//   in_stack_00000020 = CONCAT44(uVar6,uVar3);
		//   in_stack_00000028 = CONCAT44(param_4,param_3);
		//   uVar5 = FUN_00ba33cc(&stack0x00000020,0);
		//   FUN_00a88190(uVar4,uVar5);
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006dd2e8(plVar1,0,0);
		//   return plVar1;
		// }
	}

	// RVA: 0x6E5318
	public bool get_underage() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$get_underage @ 0x6E5318
		// // public bool get_underage() { }
		//
		// void FUN_006e5318(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5,undefined8 param_6)
		//
		// {
		//   long *unaff_x19;
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   undefined4 in_stack_00000020;
		//   undefined4 uStack0000000000000024;
		//   undefined4 in_stack_00000028;
		//   undefined4 uStack000000000000002c;
		//
		//   in_stack_00000020 = (**(code **)(param_1 + 0x3d8))(param_6,*(undefined8 *)(param_1 + 0x3e0));
		//   uStack0000000000000024 = param_3;
		//   in_stack_00000028 = param_4;
		//   uStack000000000000002c = param_5;
		//   uVar1 = FUN_00ba33bc(&stack0x00000020,0);
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   in_stack_00000020 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   uStack0000000000000024 = param_3;
		//   in_stack_00000028 = param_4;
		//   uStack000000000000002c = param_5;
		//   uVar2 = FUN_00ba33cc(&stack0x00000020,0);
		//   FUN_00a88190(uVar1,uVar2);
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006dd2e8();
		//   return;
		// }
	}

	// RVA: 0x6E5320
	public string get_userName() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$get_userName @ 0x6E5320
		// // public string get_userName() { }
		//
		// void FUN_006e5320(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   code *in_x9;
		//   long *unaff_x19;
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   undefined4 in_stack_00000020;
		//   undefined4 uStack0000000000000024;
		//   undefined4 in_stack_00000028;
		//   undefined4 uStack000000000000002c;
		//
		//   in_stack_00000020 = (*in_x9)();
		//   uStack0000000000000024 = param_2;
		//   in_stack_00000028 = param_3;
		//   uStack000000000000002c = param_4;
		//   uVar1 = FUN_00ba33bc(&stack0x00000020,0);
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   in_stack_00000020 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   uStack0000000000000024 = param_2;
		//   in_stack_00000028 = param_3;
		//   uStack000000000000002c = param_4;
		//   uVar2 = FUN_00ba33cc(&stack0x00000020,0);
		//   FUN_00a88190(uVar1,uVar2);
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006dd2e8();
		//   return;
		// }
	}

	// RVA: 0x6E5790
	public string get_id() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$get_id @ 0x6E5790
		// // public string get_id() { }
		//
		// undefined8 FUN_006e5790(void)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long *unaff_x21;
		//
		//   FUN_005013d0();
		//   uVar1 = FUN_00b9efa4();
		//   if ((uVar1 & 1) != 0) {
		//     lVar2 = *unaff_x21;
		//     if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar2 = *unaff_x21;
		//     }
		//     return *(undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x10);
		//   }
		//   plVar3 = (long *)thunk_FUN_005574d0();
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar4 = (**(code **)(*plVar3 + 0x198))(plVar3,*(undefined8 *)(*plVar3 + 0x1a0));
		//   lVar2 = *unaff_x21;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar2);
		//   }
		//   FUN_006b318c(uVar4,0);
		//   uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//   FUN_007c13bc(uVar4,*(undefined8 *)PTR_DAT_0143aa38,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_01422390);
		// }
	}

	// RVA: 0x6E588C
	public bool get_isFriend() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$get_isFriend @ 0x6E588C
		// // public bool get_isFriend() { }
		//
		// void FUN_006e588c(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   FUN_006b318c();
		//   uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//   FUN_007c13bc(uVar1,*(undefined8 *)PTR_DAT_0143aa38,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_01422390);
		// }
	}

	// RVA: 0x6E5894
	public UserState get_state() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$get_state @ 0x6E5894
		// // public UserState get_state() { }
		//
		// void FUN_006e5894(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   FUN_006b318c();
		//   uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//   FUN_007c13bc(uVar1,*(undefined8 *)PTR_DAT_0143aa38,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_01422390);
		// }
	}

	// RVA: 0x6E589C
	public string get_AvatarURL() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$get_AvatarURL @ 0x6E589C
		// // public string get_AvatarURL() { }
		//
		// void FUN_006e589c(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = thunk_FUN_0052cc84(**(undefined8 **)(param_1 + 0x5d8));
		//   FUN_007c13bc(uVar1,*(undefined8 *)PTR_DAT_0143aa38,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_01422390);
		// }
	}

	// RVA: 0x6E5990
	public string get_Email() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$get_Email @ 0x6E5990
		// // public string get_Email() { }
		//
		// void FUN_006e5990(long param_1)
		//
		// {
		//   byte bVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   uint in_w9;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   if (((in_w9 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0(param_1);
		//   }
		//   plVar2 = (long *)FUN_00b9ee48();
		//   if (plVar2 != (long *)0x0) {
		//     lVar4 = *plVar2;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_014273f8 + 0x120);
		//     if ((*(byte *)(lVar4 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar4 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_014273f8)) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar4 + 0x40));
		//                     /* try { // try from 006e59f8 to 006e59fb has its CatchHandler @ 006e5a34 */
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 006e59fc to 006e5a07 has its CatchHandler @ 006e5a30 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//   }
		//   *(long **)(unaff_x19 + 0x178) = plVar2;
		//   return;
		// }
	}

	// RVA: 0x6E5B04
	public void GetStats(Action<CommonStatusCodes, PlayerStats> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLocalUser$$GetStats @ 0x6E5B04
		// // public void GetStats(Action<CommonStatusCodes, PlayerStats> callback) { }
		//
		// void FUN_006e5b04(void)
		//
		// {
		//   int iVar1;
		//   long *unaff_x19;
		//
		//   iVar1 = FUN_00baf96c();
		//   if (iVar1 != 0) {
		//     FUN_006ddddc();
		//     return;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x006e5b44. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*unaff_x19 + 0x1c8))();
		//   return;
		// }
	}
}
}
