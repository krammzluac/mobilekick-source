// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3943 | Namespace: (global) | Type: Menu_Oyuncular
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_Oyuncular : BaseGUIMenu
{
	// Fields
	public static Menu_Oyuncular current; // 0x0
	public BitControl moveIcon; // 0x50
	public GridController grid1; // 0x58
	public GridController grid2; // 0x60
	public GridController gridPlayers; // 0x68
	private BitControl _selRowControl; // 0x70
	private BitControl _targetRowControl; // 0x78

	// Methods

	// RVA: 0x546DCC
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyuncular$$OnAwake @ 0x546DCC
		// // void Menu_Oyuncular__OnAwake (Menu_Oyuncular_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// undefined8 FUN_00546dcc(undefined8 param_1,undefined8 param_2,long param_3)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   int in_w8;
		//   long in_x9;
		//   long unaff_x19;
		//   long unaff_x20;
		//
		//   lVar1 = 0;
		//   if (in_w8 != 0) {
		//     lVar1 = param_3;
		//   }
		//   *(long *)(unaff_x19 + 0x28) = lVar1 + in_x9;
		//   uVar4 = FUN_005459cc();
		//   uVar3 = _UNK_00f7b638;
		//   uVar2 = _UNK_00f7b630;
		//   if ((int)uVar4 == 0) {
		//     *(undefined8 *)(unaff_x19 + 0x30) = 0;
		//     *(undefined8 *)(unaff_x19 + 0x28) = uVar3;
		//     *(undefined8 *)(unaff_x19 + 0x20) = uVar2;
		//     *(byte *)(unaff_x19 + 0x19) = *(byte *)(unaff_x19 + 0x19) | 0x20;
		//   }
		//   else {
		//     lVar1 = 0;
		//     if ((*(byte *)(unaff_x19 + 0x19) & 0x20) == 0) {
		//       lVar1 = unaff_x20;
		//     }
		//     *(undefined8 *)(unaff_x19 + 0x30) = *(undefined8 *)(lVar1 * 8 + 0x150c918);
		//     FUN_0054c5d0();
		//     uVar4 = 1;
		//     *(short *)(unaff_x19 + 0x1a) = (short)uRam00000000014caac8;
		//   }
		//   return uVar4;
		// }
	}

	// RVA: 0x546E28
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyuncular$$OnStart @ 0x546E28
		// // void Menu_Oyuncular__OnStart (Menu_Oyuncular_o* __this, const MethodInfo* method);
		//
		// void FUN_00546e28(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x547030
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyuncular$$OnShow @ 0x547030
		// // void Menu_Oyuncular__OnShow (Menu_Oyuncular_o* __this, const MethodInfo* method);
		//
		// void FUN_00547030(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   long *plVar5;
		//   long unaff_x20;
		//   undefined8 unaff_x21;
		//   ulong *unaff_x22;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//
		//   FUN_00545dcc();
		//   unaff_x22[4] = unaff_x22[4] + *(long *)(unaff_x25 + 0x20);
		//   *(short *)((long)unaff_x22 + 0x1a) = (short)*(undefined8 *)(unaff_x26 + 0xac8);
		//   FUN_005452a4();
		//   *(long *)(unaff_x24 + 0x20) = *(long *)(unaff_x24 + 0x20) + unaff_x20;
		//   uVar3 = unaff_x22[4] >> 0xc;
		//   if (0x20 < uVar3) {
		//     if (unaff_x22[4] >> 0x14 == 0) {
		//       iVar1 = (int)uVar3 + -0x20;
		//       iVar2 = (int)uVar3 + -0x19;
		//       if (-1 < iVar1) {
		//         iVar2 = iVar1;
		//       }
		//       uVar3 = (ulong)((iVar2 >> 3) + 0x20);
		//     }
		//     else {
		//       uVar3 = 0x3c;
		//     }
		//   }
		//   iVar2 = (int)uVar3;
		//   uVar3 = *(ulong *)((long)iVar2 * 8 + 0x14caad8);
		//   *(undefined8 *)((long)iVar2 * 8 + 0x14caad8) = unaff_x21;
		//   *(ulong *)((long)iVar2 * 8 + 0x14cacc0) = *(long *)((long)iVar2 * 8 + 0x14cacc0) + unaff_x22[4];
		//   *unaff_x22 = uVar3;
		//   unaff_x22[1] = 0;
		//   if (uVar3 != 0) {
		//     plVar5 = (long *)((uVar3 >> 0x16 & 0x7ff) * 8 + 0x1715d20);
		//     do {
		//       lVar4 = *plVar5;
		//       if (*(ulong *)(lVar4 + 0x2010) == uVar3 >> 0x16) break;
		//       plVar5 = (long *)(lVar4 + 0x2018);
		//     } while (lVar4 != lRam00000000015078e8);
		//     *(undefined8 *)(*(long *)(lVar4 + (uVar3 >> 0xc & 0x3ff) * 8) + 8) = unaff_x21;
		//   }
		//   *(byte *)((long)unaff_x22 + 0x19) = *(byte *)((long)unaff_x22 + 0x19) | 4;
		//   return;
		// }
	}

	// RVA: 0x547CA8
	private void OpenList_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyuncular$$OpenList_Click @ 0x547CA8
		// // void Menu_Oyuncular__OpenList_Click (Menu_Oyuncular_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_00547ca8(void)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   undefined8 in_x3;
		//   undefined8 in_x4;
		//   undefined8 in_x5;
		//   undefined8 in_x6;
		//   undefined8 in_x7;
		//   int iVar7;
		//   int in_w8;
		//   long in_x9;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   undefined8 *unaff_x24;
		//   long unaff_x25;
		//   ulong uVar8;
		//   char cStack000000000000001c;
		//   undefined1 auStack_470 [8];
		//   ulong uStack_468;
		//   ulong uStack_460;
		//   undefined8 uStack_458;
		//   undefined8 uStack_450;
		//   undefined8 uStack_448;
		//   undefined8 uStack_440;
		//   undefined8 uStack_438;
		//   undefined1 *puStack_430;
		//   undefined1 **ppuStack_428;
		//   undefined1 *puStack_420;
		//   undefined8 uStack_418;
		//   undefined1 *puStack_408;
		//   undefined1 **ppuStack_400;
		//   undefined1 *puStack_3f8;
		//   undefined4 uStack_3f0;
		//   undefined4 uStack_3ec;
		//   undefined1 auStack_3e4 [996];
		//
		//   if (in_w8 == 0) {
		//     uVar8 = in_x9 - lRam00000000014caef0;
		//     uVar5 = FUN_005471c0();
		//     uRam00000000014caee8 = (uint)(uVar5 < uVar8);
		//   }
		//   else {
		//     uRam00000000014caee8 = 0;
		//     lRam00000000014caef0 = in_x9;
		//   }
		//   if (*(int *)(unaff_x21 + 0xa78) == 2) {
		//     in_x3 = unaff_x24[0x14];
		//     FUN_00543d70("Immediately reclaimed %ld bytes, heapsize: %lu bytes (%lu unmapped)\n",
		//                  *(undefined8 *)(unaff_x23 + 0xf60),*unaff_x24);
		//   }
		//   uRam00000000014caf18 = uRam00000000014caed0;
		//   lVar6 = unaff_x24[7];
		//   lVar2 = unaff_x24[8];
		//   uRam00000000014caf08 = 0;
		//   *(undefined4 *)(unaff_x25 + 0xf38) = 0;
		//   unaff_x24[8] = 0;
		//   unaff_x24[9] = 0;
		//   unaff_x24[7] = lVar6 + lVar2;
		//   unaff_x24[0xb] = 0;
		//   unaff_x24[0xc] = 0;
		//   FUN_005460e8();
		//   if (*(code **)(unaff_x22 + 0xf40) != (code *)0x0) {
		//     (**(code **)(unaff_x22 + 0xf40))(4);
		//   }
		//   if (*(int *)(unaff_x21 + 0xa78) == 0) {
		//     return;
		//   }
		//   lVar6 = clock();
		//   FUN_00548e98();
		//   uStack_468 = (ulong)(unaff_x20 - unaff_x19) / 1000;
		//   uStack_460 = (ulong)(lVar6 - unaff_x20) / 1000;
		//   puStack_430 = &stack0x00000060;
		//   uStack_3ec = 0xffffff80;
		//   uStack_3f0 = 0xffffffc8;
		//   puStack_420 = auStack_470;
		//   ppuStack_428 = &puStack_430;
		//   uStack_418 = 0xffffff80ffffffc8;
		//   cStack000000000000001c = '\x15';
		//   uStack_458 = in_x3;
		//   uStack_450 = in_x4;
		//   uStack_448 = in_x5;
		//   uStack_440 = in_x6;
		//   uStack_438 = in_x7;
		//   puStack_408 = puStack_430;
		//   ppuStack_400 = ppuStack_428;
		//   puStack_3f8 = puStack_420;
		//   vsnprintf(auStack_3e4,0x400,"Finalize plus initiate sweep took %lu + %lu msecs\n",&puStack_430);
		//   uVar3 = uRam0000000001462a48;
		//   if (cStack000000000000001c != '\x15') {
		//     (*pcRam0000000001462778)("GC_printf clobbered stack");
		//                     /* WARNING: Subroutine does not return */
		//     abort();
		//   }
		//   uVar5 = strlen(auStack_3e4);
		//   iVar7 = 0;
		//   do {
		//     if (uVar5 <= (ulong)(long)iVar7) {
		//       if (-1 < iVar7) {
		//         return;
		//       }
		//       break;
		//     }
		//     iVar4 = write(uVar3,auStack_3e4 + iVar7,uVar5 - (long)iVar7);
		//     iVar1 = 0;
		//     if (iVar4 != -1) {
		//       iVar1 = iVar4;
		//     }
		//     iVar7 = iVar1 + iVar7;
		//   } while (iVar4 != -1);
		//   (*pcRam0000000001462778)("write to GC log failed");
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x547204
	public void LoadPlayers(GridAnim anim) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyuncular$$LoadPlayers @ 0x547204
		// // void Menu_Oyuncular__LoadPlayers (Menu_Oyuncular_o* __this, int32_t anim, const MethodInfo* method);
		//
		// ulong FUN_00547204(long param_1)
		//
		// {
		//   ulong uVar1;
		//   long in_x9;
		//
		//   uVar1 = 0;
		//   if (uRam00000000014629b8 != 0) {
		//     uVar1 = (lRam00000000014cb108 + (*(ulong *)(in_x9 + 0x8d8) >> 2) +
		//             (*(long *)(in_x9 + 0x8d0) + param_1) * 2) / uRam00000000014629b8;
		//   }
		//   uVar1 = uVar1 >> (iRam00000000014caaa0 != 0);
		//   if (uVar1 <= uRam00000000014629d0) {
		//     uVar1 = uRam00000000014629d0;
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0x5478B8
	public void LoadSquadPlayers(GridAnim anim) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyuncular$$LoadSquadPlayers @ 0x5478B8
		// // void Menu_Oyuncular__LoadSquadPlayers (Menu_Oyuncular_o* __this, int32_t anim, const MethodInfo* method);
		//
		// undefined8 FUN_005478b8(code *param_1)
		//
		// {
		//   undefined4 unaff_w21;
		//   long unaff_x23;
		//
		//   uRam00000000014caf48 = unaff_w21;
		//   if (param_1 != (code *)0x0) {
		//     (*param_1)(8);
		//   }
		//   FUN_005484fc();
		//   if (*(code **)(unaff_x23 + 0xf40) != (code *)0x0) {
		//     (**(code **)(unaff_x23 + 0xf40))(9);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x547DC8
	private bool IsSquadPlayer(Player p) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyuncular$$IsSquadPlayer @ 0x547DC8
		// // bool Menu_Oyuncular__IsSquadPlayer (Menu_Oyuncular_o* __this, Player_o* p, const MethodInfo* method);
		//
		// void FUN_00547dc8(void)
		//
		// {
		//   int iVar1;
		//   undefined4 uVar2;
		//   int iVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   ulong in_x3;
		//   undefined8 in_x4;
		//   undefined8 in_x5;
		//   undefined8 in_x6;
		//   undefined8 in_x7;
		//   int iVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   char cStack000000000000001c;
		//   undefined1 auStack_470 [8];
		//   ulong uStack_468;
		//   ulong uStack_460;
		//   ulong uStack_458;
		//   undefined8 uStack_450;
		//   undefined8 uStack_448;
		//   undefined8 uStack_440;
		//   undefined8 uStack_438;
		//   undefined1 *puStack_430;
		//   undefined1 **ppuStack_428;
		//   undefined1 *puStack_420;
		//   undefined8 uStack_418;
		//   undefined1 *puStack_408;
		//   undefined1 **ppuStack_400;
		//   undefined1 *puStack_3f8;
		//   undefined4 uStack_3f0;
		//   undefined4 uStack_3ec;
		//   undefined1 auStack_3e4 [996];
		//
		//   FUN_00543d70();
		//   FUN_00548830(0);
		//   if (*(int *)(unaff_x21 + 0xa78) != 0) {
		//     uVar7 = lRam00000000015078d8 + lRam00000000015078d0;
		//     uVar8 = lRam0000000001507840 - uRam00000000015078e0;
		//     if (uVar7 < uVar8) {
		//       if (uVar7 < 0x28f5c28f5c28f5c) {
		//         uVar7 = uVar7 * 100;
		//       }
		//       else {
		//         uVar8 = uVar8 / 100;
		//       }
		//       uVar5 = 0;
		//       if (uVar8 != 0) {
		//         uVar5 = uVar7 / uVar8;
		//       }
		//     }
		//     else {
		//       uVar5 = 0;
		//     }
		//     in_x3 = lRam00000000015078d8 + 0x1ffU >> 10;
		//     FUN_00543d70("In-use heap: %d%% (%lu KiB pointers + %lu KiB other)\n",uVar5,
		//                  lRam00000000015078d0 + 0x1ffU >> 10);
		//   }
		//   if (iRam00000000014caf38 == 0) {
		//     uVar8 = (lRam0000000001507840 - lRam0000000001507860) - lRam00000000014caef0;
		//     uVar7 = FUN_005471c0();
		//     uRam00000000014caee8 = (uint)(uVar7 < uVar8);
		//   }
		//   else {
		//     uRam00000000014caee8 = 0;
		//     lRam00000000014caef0 = lRam0000000001507840 - lRam0000000001507860;
		//   }
		//   if (*(int *)(unaff_x21 + 0xa78) == 2) {
		//     in_x3 = uRam00000000015078e0;
		//     FUN_00543d70("Immediately reclaimed %ld bytes, heapsize: %lu bytes (%lu unmapped)\n",
		//                  *(undefined8 *)(unaff_x23 + 0xf60),lRam0000000001507840);
		//   }
		//   uRam00000000014caf08 = 0;
		//   lRam0000000001507878 = lRam0000000001507878 + lRam0000000001507880;
		//   iRam00000000014caf38 = 0;
		//   lRam0000000001507880 = 0;
		//   uRam0000000001507888 = 0;
		//   uRam00000000014caf18 = uRam00000000014caed0;
		//   uRam0000000001507898 = 0;
		//   uRam00000000015078a0 = 0;
		//   FUN_005460e8();
		//   if (*(code **)(unaff_x22 + 0xf40) != (code *)0x0) {
		//     (**(code **)(unaff_x22 + 0xf40))(4);
		//   }
		//   if (*(int *)(unaff_x21 + 0xa78) == 0) {
		//     return;
		//   }
		//   lVar4 = clock();
		//   FUN_00548e98();
		//   uStack_468 = (ulong)(unaff_x20 - unaff_x19) / 1000;
		//   uStack_460 = (ulong)(lVar4 - unaff_x20) / 1000;
		//   puStack_430 = &stack0x00000060;
		//   uStack_3ec = 0xffffff80;
		//   uStack_3f0 = 0xffffffc8;
		//   puStack_420 = auStack_470;
		//   ppuStack_428 = &puStack_430;
		//   uStack_418 = 0xffffff80ffffffc8;
		//   cStack000000000000001c = '\x15';
		//   uStack_458 = in_x3;
		//   uStack_450 = in_x4;
		//   uStack_448 = in_x5;
		//   uStack_440 = in_x6;
		//   uStack_438 = in_x7;
		//   puStack_408 = puStack_430;
		//   ppuStack_400 = ppuStack_428;
		//   puStack_3f8 = puStack_420;
		//   vsnprintf(auStack_3e4,0x400,"Finalize plus initiate sweep took %lu + %lu msecs\n",&puStack_430);
		//   uVar2 = uRam0000000001462a48;
		//   if (cStack000000000000001c != '\x15') {
		//     (*pcRam0000000001462778)("GC_printf clobbered stack");
		//                     /* WARNING: Subroutine does not return */
		//     abort();
		//   }
		//   uVar7 = strlen(auStack_3e4);
		//   iVar6 = 0;
		//   do {
		//     if (uVar7 <= (ulong)(long)iVar6) {
		//       if (-1 < iVar6) {
		//         return;
		//       }
		//       break;
		//     }
		//     iVar3 = write(uVar2,auStack_3e4 + iVar6,uVar7 - (long)iVar6);
		//     iVar1 = 0;
		//     if (iVar3 != -1) {
		//       iVar1 = iVar3;
		//     }
		//     iVar6 = iVar1 + iVar6;
		//   } while (iVar3 != -1);
		//   (*pcRam0000000001462778)("write to GC log failed");
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x547EEC
	private void NewRowAdded(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyuncular$$NewRowAdded @ 0x547EEC
		// // void Menu_Oyuncular__NewRowAdded (Menu_Oyuncular_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_00547eec(void)
		//
		// {
		//   uint uVar1;
		//   int iVar2;
		//   long unaff_x19;
		//   int unaff_w20;
		//   long unaff_x21;
		//
		//   if ((*(int *)(unaff_x21 + 0xf08) < iRam00000000014629e4) && (lRam00000000014629c0 != 999999)) {
		//     uRam00000000014caf00 = clock();
		//     iVar2 = FUN_005477f8(FUN_0054711c);
		//     if (iVar2 == 0) {
		//       *(int *)(unaff_x21 + 0xf08) = *(int *)(unaff_x21 + 0xf08) + 1;
		//       goto code_r0x00547f54;
		//     }
		//   }
		//   else {
		//     FUN_005477f8(FUN_00547114);
		//   }
		//   FUN_00547a6c();
		// code_r0x00547f54:
		//   if (0 < *(int *)(unaff_x19 + 0xf48)) {
		//     uVar1 = *(int *)(unaff_x19 + 0xf48) - unaff_w20;
		//     *(uint *)(unaff_x19 + 0xf48) = uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU);
		//   }
		//   return;
		// }
	}

	// RVA: 0x5482D0
	private void NewRowAdded2(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyuncular$$NewRowAdded2 @ 0x5482D0
		// // void Menu_Oyuncular__NewRowAdded2 (Menu_Oyuncular_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_005482d0(void)
		//
		// {
		//   long lVar1;
		//   uint uVar2;
		//   bool bVar3;
		//   int iVar4;
		//   ulong uVar5;
		//   int iVar6;
		//   int iVar7;
		//
		//   if (0 < iRam00000000014cb0a0) {
		//     iVar7 = 0;
		//     bVar3 = false;
		//     iVar6 = 0;
		//     do {
		//       uVar5 = *(ulong *)(uRam00000000014cb098 + (long)iVar7 * 8);
		//       uVar5 = -(uVar5 & 1) ^ uVar5;
		//       if ((uVar5 != 0) && (iVar4 = (*pcRam00000000014cb090)(uVar5), iVar4 != 0)) {
		//         if (iVar4 == 2) {
		//           *(ulong *)(uRam00000000014cb098 + (long)iVar6 * 8) = ~uVar5;
		//           iVar6 = iVar6 + 1;
		//         }
		//         else {
		//           if (iVar4 != 1) {
		//             (*pcRam0000000001462778)("Bad toggle-ref status returned by callback");
		//                     /* WARNING: Subroutine does not return */
		//             abort();
		//           }
		//           bVar3 = true;
		//           *(ulong *)(uRam00000000014cb098 + (long)iVar6 * 8) = uVar5;
		//           iVar6 = iVar6 + 1;
		//         }
		//       }
		//       iVar7 = iVar7 + 1;
		//     } while (iVar7 < iRam00000000014cb0a0);
		//     uVar2 = iRam00000000014cb0a0 - iVar6;
		//     if (uVar2 != 0 && iVar6 <= iRam00000000014cb0a0) {
		//       memset(uRam00000000014cb098 + (long)iVar6 * 8,0,
		//              -(ulong)(uVar2 >> 0x1f) & 0xfffffff800000000 | (ulong)uVar2 << 3);
		//       iRam00000000014cb0a0 = iVar6;
		//     }
		//     if ((bVar3) && (iRam00000000014caaa0 != 0)) {
		//       lVar1 = (uRam00000000014cb098 >> 0x12 & 0x7fff) * 8;
		//       *(ulong *)(lVar1 + 0x154dd20) =
		//            1L << (uRam00000000014cb098 >> 0xc & 0x3f) | *(ulong *)(lVar1 + 0x154dd20);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x548470
	private void Row_MouseDown(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyuncular$$Row_MouseDown @ 0x548470
		// // void Menu_Oyuncular__Row_MouseDown (Menu_Oyuncular_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_00548470(void)
		//
		// {
		//   long unaff_x19;
		//   int unaff_w20;
		//
		//   memcpy(0x150dd20,0x154dd20,0x40000);
		//   memset(0x154dd20,0,0x40000);
		//   uRam00000000014cb0e8 = 0;
		//   if (unaff_w20 != 5) {
		//     if (unaff_w20 != 0) {
		//       (*pcRam0000000001462778)("Unexpected state");
		//                     /* WARNING: Subroutine does not return */
		//       abort();
		//     }
		//     *(undefined4 *)(unaff_x19 + 0xd0) = 1;
		//   }
		//   uRam00000000014cb0f8 = 0;
		//   return;
		// }
	}

	// RVA: 0x5485FC
	private void Control_MouseMove(object sender, Vector2 pos) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyuncular$$Control_MouseMove @ 0x5485FC
		// // void Menu_Oyuncular__Control_MouseMove (Menu_Oyuncular_o* __this, Il2CppObject* sender, UnityEngine_Vector2_o pos, const MethodInfo* method);
		//
		// void FUN_005485fc(long param_1,ulong *param_2)
		//
		// {
		//   ulong *puVar1;
		//   ulong in_x9;
		//   long in_x10;
		//   long in_x11;
		//   long in_x12;
		//   long in_x13;
		//   long lVar2;
		//   ulong in_x14;
		//   ulong uVar3;
		//   ulong uVar4;
		//   long *plVar5;
		//
		//   do {
		//     if (in_x14 != in_x9) {
		//       plVar5 = (long *)(param_1 + ((ulong)param_2 >> 0x16 & 0x7ff) * 8 + in_x11);
		//       do {
		//         lVar2 = *plVar5;
		//         plVar5 = (long *)(lVar2 + in_x12);
		//         if (lVar2 == *(long *)(param_1 + 0xa8)) break;
		//       } while (*(ulong *)(lVar2 + 0x2010) != (ulong)param_2 >> 0x16);
		//       in_x13 = *(long *)(lVar2 + (in_x9 >> 0xc & 0x3ff) * 8);
		//       in_x14 = in_x9;
		//     }
		//     puVar1 = (ulong *)(in_x13 + ((long)param_2 - in_x14 >> 7 & 0x1fffffffffffff8) + 0x40);
		//     uVar3 = *puVar1;
		//     uVar4 = in_x10 << ((long)param_2 - in_x14 >> 4 & 0x3f);
		//     if ((uVar4 & uVar3) == 0) {
		//       *puVar1 = uVar4 | uVar3;
		//       *(long *)(in_x13 + 0x38) = *(long *)(in_x13 + 0x38) + 1;
		//     }
		//     param_2 = (ulong *)*param_2;
		//     if (param_2 == (ulong *)0x0) {
		//       return;
		//     }
		//     in_x9 = (ulong)param_2 & 0xfffffffffffff000;
		//   } while( true );
		// }
	}

	// RVA: 0x5487E0
	private void Row_MouseUp(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyuncular$$Row_MouseUp @ 0x5487E0
		// // void Menu_Oyuncular__Row_MouseUp (Menu_Oyuncular_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_005487e0(long param_1)
		//
		// {
		//   undefined8 in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//
		//   FUN_00545c8c(param_1 + 0x9a);
		//   FUN_00545c8c("\n***Static roots:\n");
		//   FUN_0054d7c8();
		//   FUN_00545c8c("\n***Heap sections:\n");
		//   FUN_00549478();
		//   FUN_00545c8c("\n***Free blocks:\n");
		//   FUN_00545b1c();
		//   FUN_00545c8c("\n***Blocks in use:\n");
		//   FUN_00545c8c("kind(0=ptrfree,1=normal,2=unc.),size_in_bytes,#_marks_set,#objs\n");
		//   in_stack_00000000 = 0;
		//   in_stack_00000008 = 0;
		//   FUN_00545374(FUN_0054e0dc,&stack0x00000000);
		//   FUN_00545c8c("blocks= %lu, bytes= %lu\n",in_stack_00000000,in_stack_00000008);
		//   return;
		// }
	}

	// RVA: 0x548A14
	private void Row_MouseEnter(object sender, Vector2 pos) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyuncular$$Row_MouseEnter @ 0x548A14
		// // void Menu_Oyuncular__Row_MouseEnter (Menu_Oyuncular_o* __this, Il2CppObject* sender, UnityEngine_Vector2_o pos, const MethodInfo* method);
		//
		// void FUN_00548a14(code *param_1)
		//
		// {
		//   ulong *puVar1;
		//   uint uVar2;
		//   ulong *puVar3;
		//   int iVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   ulong *puVar7;
		//   code *pcVar8;
		//   undefined8 *puVar9;
		//   ulong uVar10;
		//   long unaff_x21;
		//   ulong *puVar11;
		//   ulong unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   ulong uVar12;
		//   long unaff_x26;
		//   ulong *puVar13;
		//   ulong *unaff_x27;
		//   ulong unaff_x28;
		//   int iStack0000000000000014;
		//
		//   do {
		//     (*param_1)();
		//     do {
		//       do {
		//         unaff_x27 = (ulong *)unaff_x27[1];
		//         while (unaff_x27 == (ulong *)0x0) {
		//           unaff_x22 = unaff_x22 + 1;
		//           if (unaff_x28 <= unaff_x22) {
		//             *(undefined8 *)(unaff_x24 + 0x50) = 0;
		//             if (unaff_x21 != -1) {
		//               uVar12 = 0;
		//               iStack0000000000000014 = 0;
		//               goto code_r0x00548a58;
		//             }
		//             iStack0000000000000014 = 0;
		//             goto code_r0x00548bb8;
		//           }
		//           unaff_x27 = *(ulong **)(uRam00000000014cb080 + unaff_x22 * 8);
		//         }
		//         uVar12 = ~*unaff_x27;
		//         iVar4 = FUN_00549c14(uVar12);
		//       } while (iVar4 != 0);
		//       (*(code *)unaff_x27[5])(uVar12);
		//       uVar10 = *(ulong *)(unaff_x24 + 0x88);
		//       uVar6 = *(ulong *)(unaff_x24 + 0x78);
		//       if (uVar6 <= uVar10) {
		//         do {
		//           uVar10 = FUN_0054b364(uVar10,uVar6,uVar6 + *(long *)(unaff_x26 + 0xb0) * 0x10);
		//           uVar6 = *(ulong *)(unaff_x24 + 0x78);
		//           *(ulong *)(unaff_x24 + 0x88) = uVar10;
		//         } while (uVar6 <= uVar10);
		//       }
		//       if (*(int *)(unaff_x23 + 0xd0) != 0) {
		//         FUN_0054a140(uVar12);
		//         do {
		//           iVar4 = FUN_00547f70(0);
		//         } while (iVar4 == 0);
		//       }
		//       iVar4 = FUN_00549c14(uVar12);
		//     } while (iVar4 == 0);
		//     param_1 = *(code **)(unaff_x25 + 0x788);
		//   } while( true );
		// code_r0x00548a58:
		//   do {
		//     puVar7 = *(ulong **)(uRam00000000014cb080 + uVar12 * 8);
		//     if (puVar7 != (ulong *)0x0) {
		//       puVar13 = (ulong *)0x0;
		//       do {
		//         puVar1 = (ulong *)(unaff_x24 + ((ulong)puVar13 >> 0x12 & 0x7fff) * 8 + 0x464e0);
		//         puVar11 = puVar7;
		//         while( true ) {
		//           uVar10 = ~*puVar11;
		//           iVar4 = FUN_00549c14(uVar10);
		//           if (iVar4 != 0) break;
		//           if (iRam0000000001462a30 == 0) {
		//             FUN_0054a140(uVar10);
		//           }
		//           puVar7 = (ulong *)puVar11[1];
		//           if (puVar13 == (ulong *)0x0) {
		//             *(ulong **)(uRam00000000014cb080 + uVar12 * 8) = puVar7;
		//             iStack0000000000000014 = 1;
		//           }
		//           else {
		//             puVar13[1] = (ulong)puVar7;
		//             if (iRam00000000014caaa0 != 0) {
		//               *puVar1 = *puVar1 | 1L << ((ulong)puVar13 >> 0xc & 0x3f);
		//             }
		//           }
		//           lRam00000000014cafb8 = lRam00000000014cafb8 + -1;
		//           if (pcRam00000000014cb0a8 != (code *)0x0) {
		//             (*pcRam00000000014cb0a8)(uVar10);
		//           }
		//           puVar11[1] = (ulong)puRam00000000014cb088;
		//           if (iRam00000000014caaa0 != 0) {
		//             lVar5 = unaff_x24 + ((ulong)puVar11 >> 0x12 & 0x7fff) * 8;
		//             *(ulong *)(lVar5 + 0x464e0) =
		//                  *(ulong *)(lVar5 + 0x464e0) | 1L << ((ulong)puVar11 >> 0xc & 0x3f);
		//           }
		//           puRam00000000014cb088 = puVar11;
		//           *puVar11 = ~*puVar11;
		//           *(ulong *)(unaff_x24 + 0x50) = puVar11[4] + *(long *)(unaff_x24 + 0x50) + 0x30;
		//           puVar11 = puVar7;
		//           if (puVar7 == (ulong *)0x0) goto code_r0x00548b8c;
		//         }
		//         puVar7 = (ulong *)puVar11[1];
		//         puVar13 = puVar11;
		//       } while (puVar7 != (ulong *)0x0);
		//     }
		// code_r0x00548b8c:
		//     uVar12 = uVar12 + 1;
		//   } while (uVar12 < unaff_x28);
		// code_r0x00548bb8:
		//   puVar7 = puRam00000000014cb088;
		//   puVar13 = puRam00000000014cb088;
		//   if (iRam0000000001462a30 != 0) {
		//     for (; puRam00000000014cb088 = puVar13, puVar7 != (ulong *)0x0; puVar7 = (ulong *)puVar7[1]) {
		//       uVar12 = *puVar7;
		//       iVar4 = FUN_00549c14(uVar12);
		//       if (iVar4 == 0) {
		//         pcVar8 = (code *)puVar7[5];
		//         if (pcVar8 == FUN_0054acf4) {
		//           FUN_0054a9e0(uVar12);
		//           if (uRam00000000015078b8 <= uRam00000000015078c8) {
		//             do {
		//               uRam00000000015078c8 =
		//                    FUN_0054b364(uRam00000000015078c8,uRam00000000015078b8,
		//                                 uRam00000000015078b8 + lRam00000000014cb0b0 * 0x10);
		//             } while (uRam00000000015078b8 <= uRam00000000015078c8);
		//           }
		//           if (iRam00000000014cb0d0 != 0) {
		//             FUN_0054a140(uVar12);
		//             do {
		//               iVar4 = FUN_00547f70(0);
		//             } while (iVar4 == 0);
		//           }
		//           pcVar8 = (code *)puVar7[5];
		//         }
		//         if (pcVar8 != FUN_0054acf8) {
		//           FUN_0054a140(uVar12);
		//         }
		//       }
		//       puVar13 = puRam00000000014cb088;
		//     }
		//     if ((cRam00000000014cb0b8 == '\x01') && (puVar13 != (ulong *)0x0)) {
		//       puVar7 = (ulong *)0x0;
		//       do {
		//         puVar1 = (ulong *)(((ulong)puVar7 >> 0x12 & 0x7fff) * 8 + 0x154dd20);
		//         puVar11 = puVar13;
		//         while (puVar13 = (ulong *)puVar11[1], (code *)puVar11[5] == FUN_0054acf8) {
		//           uVar12 = *puVar11;
		//           iVar4 = FUN_00549c14(uVar12);
		//           if (iVar4 == 0) {
		//             FUN_0054a140(uVar12);
		//             break;
		//           }
		//           iVar4 = iRam00000000014caaa0;
		//           puVar3 = puVar13;
		//           if ((puVar7 != (ulong *)0x0) &&
		//              (puVar7[1] = (ulong)puVar13, iVar4 = iRam00000000014caaa0,
		//              puVar3 = puRam00000000014cb088, iRam00000000014caaa0 != 0)) {
		//             *puVar1 = *puVar1 | 1L << ((ulong)puVar7 >> 0xc & 0x3f);
		//             puVar3 = puRam00000000014cb088;
		//           }
		//           puRam00000000014cb088 = puVar3;
		//           *puVar11 = ~*puVar11;
		//           uVar10 = uRam00000000014cb080;
		//           lRam0000000001507890 = (-0x30 - puVar11[4]) + lRam0000000001507890;
		//           uVar12 = (uVar12 >> (uRam0000000001462a28 + 3 & 0x3f) ^ uVar12 >> 3) &
		//                    (1L << (uRam0000000001462a28 & 0x3f)) - 1U;
		//           puVar11[1] = *(ulong *)(uRam00000000014cb080 + uVar12 * 8);
		//           if (iVar4 != 0) {
		//             lVar5 = ((ulong)puVar11 >> 0x12 & 0x7fff) * 8;
		//             *(ulong *)(lVar5 + 0x154dd20) =
		//                  *(ulong *)(lVar5 + 0x154dd20) | 1L << ((ulong)puVar11 >> 0xc & 0x3f);
		//           }
		//           lRam00000000014cafb8 = lRam00000000014cafb8 + 1;
		//           *(ulong **)(uVar10 + uVar12 * 8) = puVar11;
		//           iStack0000000000000014 = 1;
		//           puVar11 = puVar13;
		//           if (puVar13 == (ulong *)0x0) goto code_r0x00548dd8;
		//         }
		//         puVar7 = puVar11;
		//       } while (puVar13 != (ulong *)0x0);
		//     }
		//   }
		// code_r0x00548dd8:
		//   if ((iStack0000000000000014 != 0) && (iRam00000000014caaa0 != 0)) {
		//     lVar5 = (uRam00000000014cb080 >> 0x12 & 0x7fff) * 8;
		//     *(ulong *)(lVar5 + 0x154dd20) =
		//          1L << (uRam00000000014cb080 >> 0xc & 0x3f) | *(ulong *)(lVar5 + 0x154dd20);
		//   }
		//   FUN_0054ba2c(0x14629f8);
		//   FUN_0054a980();
		//   FUN_0054b204(0x1462a10);
		//   FUN_0054ba2c(0x1462a10);
		//   if (iRam00000000014caec8 != 0) {
		//     lVar5 = pthread_self();
		//     uVar2 = (uint)((ulong)lVar5 >> 8) ^ (uint)lVar5;
		//     for (puVar9 = *(undefined8 **)(((ulong)(uVar2 ^ uVar2 >> 0x10) & 0xff) * 8 + 0x14cb318);
		//         puVar9[1] != lVar5; puVar9 = (undefined8 *)*puVar9) {
		//     }
		//     *(undefined1 *)((long)puVar9 + 0x24) = 0;
		//     return;
		//   }
		//   return;
		// }
	}

	// RVA: 0x548B20
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyuncular$$.ctor @ 0x548B20
		// // void Menu_Oyuncular___ctor (Menu_Oyuncular_o* __this, const MethodInfo* method);
		//
		// void FUN_00548b20(void)
		//
		// {
		//   ulong *puVar1;
		//   uint uVar2;
		//   ulong uVar3;
		//   ulong *puVar4;
		//   int iVar5;
		//   long lVar6;
		//   ulong *puVar7;
		//   code *pcVar8;
		//   undefined8 *puVar9;
		//   ulong uVar10;
		//   long unaff_x20;
		//   long unaff_x21;
		//   ulong *puVar11;
		//   ulong *unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   ulong unaff_x25;
		//   ulong *unaff_x26;
		//   ulong *puVar12;
		//   ulong *unaff_x27;
		//   ulong *unaff_x28;
		//   ulong in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   ulong in_stack_00000018;
		//
		// code_r0x00548b20:
		//   if (*(int *)(unaff_x20 + 0xaa0) != 0) {
		//     lVar6 = unaff_x24 + ((ulong)unaff_x28 >> 0x12 & 0x7fff) * 8;
		//     *(ulong *)(lVar6 + 0x464e0) =
		//          *(ulong *)(lVar6 + 0x464e0) | 1L << ((ulong)unaff_x28 >> 0xc & 0x3f);
		//   }
		//   *(ulong **)(unaff_x23 + 8) = unaff_x28;
		//   *unaff_x28 = ~*unaff_x28;
		//   *(ulong *)(unaff_x24 + 0x50) = unaff_x28[4] + *(long *)(unaff_x24 + 0x50) + 0x30;
		//   unaff_x28 = unaff_x27;
		//   if (unaff_x27 != (ulong *)0x0) goto code_r0x00548a94;
		//   while (unaff_x25 = unaff_x25 + 1, unaff_x25 < in_stack_00000008) {
		//     puVar7 = *(ulong **)(uRam00000000014cb080 + unaff_x25 * 8);
		//     if (puVar7 != (ulong *)0x0) {
		//       unaff_x28 = (ulong *)0x0;
		//       do {
		//         in_stack_00000018 = 1L << ((ulong)unaff_x28 >> 0xc & 0x3f);
		//         unaff_x22 = (ulong *)(unaff_x24 + ((ulong)unaff_x28 >> 0x12 & 0x7fff) * 8 + 0x464e0);
		//         unaff_x26 = unaff_x28;
		//         unaff_x28 = puVar7;
		// code_r0x00548a94:
		//         uVar10 = ~*unaff_x28;
		//         iVar5 = FUN_00549c14(uVar10);
		//         if (iVar5 == 0) {
		//           if (iRam0000000001462a30 == 0) {
		//             FUN_0054a140(uVar10);
		//           }
		//           unaff_x27 = (ulong *)unaff_x28[1];
		//           if (unaff_x26 == (ulong *)0x0) {
		//             *(ulong **)(uRam00000000014cb080 + unaff_x25 * 8) = unaff_x27;
		//             in_stack_00000010._4_4_ = 1;
		//           }
		//           else {
		//             unaff_x26[1] = (ulong)unaff_x27;
		//             if (*(int *)(unaff_x20 + 0xaa0) != 0) {
		//               *unaff_x22 = *unaff_x22 | in_stack_00000018;
		//             }
		//           }
		//           pcVar8 = pcRam00000000014cb0a8;
		//           *(long *)(unaff_x21 + 0xfb8) = *(long *)(unaff_x21 + 0xfb8) + -1;
		//           if (pcVar8 != (code *)0x0) {
		//             (*pcVar8)(uVar10);
		//           }
		//           unaff_x28[1] = *(ulong *)(unaff_x23 + 8);
		//           goto code_r0x00548b20;
		//         }
		//         puVar7 = (ulong *)unaff_x28[1];
		//       } while (puVar7 != (ulong *)0x0);
		//     }
		//   }
		//   puVar7 = puRam00000000014cb088;
		//   puVar12 = puRam00000000014cb088;
		//   if (iRam0000000001462a30 != 0) {
		//     for (; puRam00000000014cb088 = puVar12, puVar7 != (ulong *)0x0; puVar7 = (ulong *)puVar7[1]) {
		//       uVar10 = *puVar7;
		//       iVar5 = FUN_00549c14(uVar10);
		//       if (iVar5 == 0) {
		//         pcVar8 = (code *)puVar7[5];
		//         if (pcVar8 == FUN_0054acf4) {
		//           FUN_0054a9e0(uVar10);
		//           if (uRam00000000015078b8 <= uRam00000000015078c8) {
		//             do {
		//               uRam00000000015078c8 =
		//                    FUN_0054b364(uRam00000000015078c8,uRam00000000015078b8,
		//                                 uRam00000000015078b8 + lRam00000000014cb0b0 * 0x10);
		//             } while (uRam00000000015078b8 <= uRam00000000015078c8);
		//           }
		//           if (iRam00000000014cb0d0 != 0) {
		//             FUN_0054a140(uVar10);
		//             do {
		//               iVar5 = FUN_00547f70(0);
		//             } while (iVar5 == 0);
		//           }
		//           pcVar8 = (code *)puVar7[5];
		//         }
		//         if (pcVar8 != FUN_0054acf8) {
		//           FUN_0054a140(uVar10);
		//         }
		//       }
		//       puVar12 = puRam00000000014cb088;
		//     }
		//     if ((cRam00000000014cb0b8 == '\x01') && (puVar12 != (ulong *)0x0)) {
		//       puVar7 = (ulong *)0x0;
		//       do {
		//         puVar1 = (ulong *)(((ulong)puVar7 >> 0x12 & 0x7fff) * 8 + 0x154dd20);
		//         puVar11 = puVar12;
		//         while (puVar12 = (ulong *)puVar11[1], (code *)puVar11[5] == FUN_0054acf8) {
		//           uVar10 = *puVar11;
		//           iVar5 = FUN_00549c14(uVar10);
		//           if (iVar5 == 0) {
		//             FUN_0054a140(uVar10);
		//             break;
		//           }
		//           iVar5 = iRam00000000014caaa0;
		//           puVar4 = puVar12;
		//           if ((puVar7 != (ulong *)0x0) &&
		//              (puVar7[1] = (ulong)puVar12, iVar5 = iRam00000000014caaa0,
		//              puVar4 = puRam00000000014cb088, iRam00000000014caaa0 != 0)) {
		//             *puVar1 = *puVar1 | 1L << ((ulong)puVar7 >> 0xc & 0x3f);
		//             puVar4 = puRam00000000014cb088;
		//           }
		//           puRam00000000014cb088 = puVar4;
		//           *puVar11 = ~*puVar11;
		//           uVar3 = uRam00000000014cb080;
		//           lRam0000000001507890 = (-0x30 - puVar11[4]) + lRam0000000001507890;
		//           uVar10 = (uVar10 >> (uRam0000000001462a28 + 3 & 0x3f) ^ uVar10 >> 3) &
		//                    (1L << (uRam0000000001462a28 & 0x3f)) - 1U;
		//           puVar11[1] = *(ulong *)(uRam00000000014cb080 + uVar10 * 8);
		//           if (iVar5 != 0) {
		//             lVar6 = ((ulong)puVar11 >> 0x12 & 0x7fff) * 8;
		//             *(ulong *)(lVar6 + 0x154dd20) =
		//                  *(ulong *)(lVar6 + 0x154dd20) | 1L << ((ulong)puVar11 >> 0xc & 0x3f);
		//           }
		//           lRam00000000014cafb8 = lRam00000000014cafb8 + 1;
		//           *(ulong **)(uVar3 + uVar10 * 8) = puVar11;
		//           in_stack_00000010._4_4_ = 1;
		//           puVar11 = puVar12;
		//           if (puVar12 == (ulong *)0x0) goto code_r0x00548dd8;
		//         }
		//         puVar7 = puVar11;
		//       } while (puVar12 != (ulong *)0x0);
		//     }
		//   }
		// code_r0x00548dd8:
		//   if ((in_stack_00000010._4_4_ != 0) && (iRam00000000014caaa0 != 0)) {
		//     lVar6 = (uRam00000000014cb080 >> 0x12 & 0x7fff) * 8;
		//     *(ulong *)(lVar6 + 0x154dd20) =
		//          1L << (uRam00000000014cb080 >> 0xc & 0x3f) | *(ulong *)(lVar6 + 0x154dd20);
		//   }
		//   FUN_0054ba2c(0x14629f8);
		//   FUN_0054a980();
		//   FUN_0054b204(0x1462a10);
		//   FUN_0054ba2c(0x1462a10);
		//   if (iRam00000000014caec8 == 0) {
		//     return;
		//   }
		//   lVar6 = pthread_self();
		//   uVar2 = (uint)((ulong)lVar6 >> 8) ^ (uint)lVar6;
		//   for (puVar9 = *(undefined8 **)(((ulong)(uVar2 ^ uVar2 >> 0x10) & 0xff) * 8 + 0x14cb318);
		//       puVar9[1] != lVar6; puVar9 = (undefined8 *)*puVar9) {
		//   }
		//   *(undefined1 *)((long)puVar9 + 0x24) = 0;
		//   return;
		// }
	}
}
