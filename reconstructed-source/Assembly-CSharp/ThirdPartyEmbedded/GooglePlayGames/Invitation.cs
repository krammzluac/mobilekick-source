// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4202 | Namespace: GooglePlayGames.BasicApi.Multiplayer | Type: Invitation
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Multiplayer
{
public class Invitation
{
	// Fields
	private Invitation.InvType mInvitationType; // 0x10
	private string mInvitationId; // 0x18
	private Participant mInviter; // 0x20
	private int mVariant; // 0x28
	private DateTime mCreationTime; // 0x30

	// Properties
	public Invitation.InvType InvitationType { get; }
	public string InvitationId { get; }
	public Participant Inviter { get; }
	public int Variant { get; }
	public DateTime CreationTime { get; }

	// Methods

	// RVA: 0xA24A00
	internal void .ctor(Invitation.InvType invType, string invId, Participant inviter, int variant, DateTime creationTime) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Invitation$$.ctor @ 0xA24A00
		// // internal void .ctor(Invitation.InvType invType, string invId, Participant inviter, int variant, DateTime creationTime) { }
		//
		// void FUN_00a24a00(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA24A58
	public Invitation.InvType get_InvitationType() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Invitation$$get_InvitationType @ 0xA24A58
		// // public Invitation.InvType get_InvitationType() { }
		//
		// long FUN_00a24a58(void)
		//
		// {
		//   uint uVar1;
		//   int iVar2;
		//   uint uVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   undefined1 in_w8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   uint unaff_w21;
		//   ulong uVar6;
		//   long lVar7;
		//   uint uVar8;
		//   ulong uVar9;
		//   long lVar10;
		//   undefined1 auVar11 [16];
		//   uint uStack000000000000000c;
		//
		//   *(undefined1 *)(unaff_x19 + 1) = in_w8;
		//   if (unaff_w21 == 0) {
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//     FUN_00a22700();
		//   }
		//   else {
		//     uVar1 = (int)unaff_w21 >> 5;
		//     uStack000000000000000c = unaff_w21 & 0x1f;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar2 = *(int *)(unaff_x20 + 0x10);
		//     auVar11 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//     lVar5 = auVar11._0_8_;
		//     FUN_00a22574(lVar5,auVar11._8_8_,uVar1 + iVar2 + 1);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = *(uint *)(unaff_x20 + 0x10);
		//     uVar6 = (ulong)uVar8;
		//     if (uStack000000000000000c == 0) {
		//       if (uVar8 == 0) {
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//       }
		//       else {
		//         uVar9 = 0;
		//         do {
		//           if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar10 = *(long *)(unaff_x20 + 0x18);
		//           lVar7 = *(long *)(lVar5 + 0x18);
		//           if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar10 + 0x18) <= uVar9) {
		//             uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar4,0,0);
		//           }
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar7 + 0x18) <= uVar1 + (int)uVar9) {
		//             uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar4,0,0);
		//           }
		//           *(undefined4 *)
		//            (lVar7 + (-(ulong)(uVar1 >> 0x1f) & 0xfffffffc00000000 | (ulong)uVar1 << 2) + 0x20 +
		//            uVar9 * 4) = *(undefined4 *)(lVar10 + uVar9 * 4 + 0x20);
		//           uVar9 = uVar9 + 1;
		//         } while (uVar6 != uVar9);
		//       }
		//     }
		//     else {
		//       if (uVar8 == 0) {
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = 0;
		//         uVar8 = 0;
		//       }
		//       else {
		//         uVar9 = 0;
		//         uVar8 = 0;
		//         do {
		//           lVar7 = *(long *)(unaff_x20 + 0x18);
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar7 + 0x18) <= uVar9) {
		//             uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar4,0,0);
		//           }
		//           uVar3 = *(uint *)(lVar7 + uVar9 * 4 + 0x20);
		//           if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar7 = *(long *)(lVar5 + 0x18);
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar7 + 0x18) <= uVar1 + (int)uVar9) {
		//             uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar4,0,0);
		//           }
		//           *(uint *)(lVar7 + (-(ulong)(uVar1 >> 0x1f) & 0xfffffffc00000000 | (ulong)uVar1 << 2) +
		//                             0x20 + uVar9 * 4) =
		//                uVar3 << (ulong)(uStack000000000000000c & 0x1f) | uVar8;
		//           uVar9 = uVar9 + 1;
		//           uVar8 = uVar3 >> (ulong)(-unaff_w21 & 0x1f);
		//         } while (uVar6 != uVar9);
		//       }
		//       lVar7 = *(long *)(lVar5 + 0x18);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar7 + 0x18) <= (uint)(uVar6 + (long)(int)uVar1)) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       *(uint *)(lVar7 + (uVar6 + (long)(int)uVar1) * 4 + 0x20) = uVar8;
		//     }
		//     FUN_00a22cdc(lVar5);
		//   }
		//   return lVar5;
		// }
	}

	// RVA: 0xA0CE3C
	public string get_InvitationId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Invitation$$get_InvitationId @ 0xA0CE3C
		// // public string get_InvitationId() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a0d1c4) */
		// /* WARNING: Removing unreachable block (ram,0x00a0d168) */
		// /* WARNING: Removing unreachable block (ram,0x00a0d1f0) */
		// /* WARNING: Removing unreachable block (ram,0x00a0cff0) */
		//
		// long FUN_00a0ce3c(long param_1,undefined8 param_2,long param_3)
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
		//   ulong uVar9;
		//   uint *puVar10;
		//   int *piVar11;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x28;
		//   long unaff_x29;
		//
		//   do {
		//     if ((ulong)*(ushort *)(param_1 + 0x11e) != 0) {
		//       uVar9 = 0;
		//       puVar10 = (uint *)(*(long *)(param_1 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar10 + -2) == param_3) {
		//           puVar2 = (undefined8 *)(param_1 + (ulong)*puVar10 * 0x10 + 0x128);
		//           goto LAB_00a0ce88;
		//         }
		//         uVar9 = uVar9 + 1;
		//         puVar10 = puVar10 + 4;
		//       } while (uVar9 < *(ushort *)(param_1 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_00a0ce88:
		//     uVar9 = (*(code *)*puVar2)();
		//     if ((uVar9 & 1) == 0) {
		//       lVar7 = 0;
		//       uVar6 = 0x78;
		//       goto LAB_00a0d080;
		//     }
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* try { // try from 00a0ce9c to 00a0cf0b has its CatchHandler @ 00a0d0bc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar7 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//       uVar9 = 0;
		//       piVar11 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar11 + -2) == *unaff_x19) {
		//           puVar2 = (undefined8 *)(lVar7 + (ulong)(*piVar11 + 1) * 0x10 + 0x128);
		//           goto LAB_00a0cefc;
		//         }
		//         uVar9 = uVar9 + 1;
		//         piVar11 = piVar11 + 4;
		//       } while (uVar9 < *(ushort *)(lVar7 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_00a0cefc:
		//     plVar3 = (long *)(*(code *)*puVar2)();
		//     if (plVar3 == (long *)0x0) {
		//                     /* try { // try from 00a0cf64 to 00a0cfe7 has its CatchHandler @ 00a0d0b8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar7 = *unaff_x28;
		//                     /* try { // try from 00a0cf14 to 00a0cf47 has its CatchHandler @ 00a0d0b4 */
		//     plVar4 = (long *)FUN_0052cb94(plVar3,lVar7);
		//     if (plVar4 == (long *)0x0) {
		//       FUN_005555dc(unaff_x29 + -0x58,*(undefined8 *)(*plVar3 + 0x40),lVar7);
		//                     /* try { // try from 00a0cf4c to 00a0cf4f has its CatchHandler @ 00a0d09c */
		//       uVar5 = FUN_0051f818(*(undefined8 *)(unaff_x29 + -0x58));
		//                     /* try { // try from 00a0cf50 to 00a0cf5b has its CatchHandler @ 00a0d098 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//     lVar7 = *plVar4;
		//     if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//       uVar9 = 0;
		//       puVar10 = (uint *)(*(long *)(lVar7 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar10 + -2) == *unaff_x28) {
		//           puVar2 = (undefined8 *)(lVar7 + (ulong)*puVar10 * 0x10 + 0x128);
		//           goto LAB_00a0cfcc;
		//         }
		//         uVar9 = uVar9 + 1;
		//         puVar10 = puVar10 + 4;
		//       } while (uVar9 < *(ushort *)(lVar7 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(plVar4,*unaff_x28,0);
		// LAB_00a0cfcc:
		//     lVar7 = (*(code *)*puVar2)(plVar4);
		//     if (lVar7 != 0) {
		//       lVar8 = *plVar4;
		//       if ((ulong)*(ushort *)(lVar8 + 0x11e) == 0) goto LAB_00a0d030;
		//       uVar9 = 0;
		//       piVar11 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//       break;
		//     }
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     param_1 = *unaff_x20;
		//     param_3 = *unaff_x19;
		//   } while( true );
		//   while( true ) {
		//     uVar9 = uVar9 + 1;
		//     piVar11 = piVar11 + 4;
		//     if (*(ushort *)(lVar8 + 0x11e) <= uVar9) break;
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

	// RVA: 0xA24A60
	public Participant get_Inviter() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Invitation$$get_Inviter @ 0xA24A60
		// // public Participant get_Inviter() { }
		//
		// long FUN_00a24a60(void)
		//
		// {
		//   uint uVar1;
		//   int iVar2;
		//   uint uVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   long unaff_x20;
		//   uint unaff_w21;
		//   ulong uVar6;
		//   long lVar7;
		//   uint uVar8;
		//   ulong uVar9;
		//   long lVar10;
		//   undefined1 auVar11 [16];
		//   uint uStack000000000000000c;
		//
		//   uVar1 = (int)unaff_w21 >> 5;
		//   uStack000000000000000c = unaff_w21 & 0x1f;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar2 = *(int *)(unaff_x20 + 0x10);
		//   auVar11 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar4 = auVar11._0_8_;
		//   FUN_00a22574(lVar4,auVar11._8_8_,uVar1 + iVar2 + 1);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = *(uint *)(unaff_x20 + 0x10);
		//   uVar6 = (ulong)uVar8;
		//   if (uStack000000000000000c == 0) {
		//     if (uVar8 == 0) {
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//     }
		//     else {
		//       uVar9 = 0;
		//       do {
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar10 = *(long *)(unaff_x20 + 0x18);
		//         lVar7 = *(long *)(lVar4 + 0x18);
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar10 + 0x18) <= uVar9) {
		//           uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar7 + 0x18) <= uVar1 + (int)uVar9) {
		//           uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         *(undefined4 *)
		//          (lVar7 + (-(ulong)(uVar1 >> 0x1f) & 0xfffffffc00000000 | (ulong)uVar1 << 2) + 0x20 +
		//          uVar9 * 4) = *(undefined4 *)(lVar10 + uVar9 * 4 + 0x20);
		//         uVar9 = uVar9 + 1;
		//       } while (uVar6 != uVar9);
		//     }
		//   }
		//   else {
		//     if (uVar8 == 0) {
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = 0;
		//       uVar8 = 0;
		//     }
		//     else {
		//       uVar9 = 0;
		//       uVar8 = 0;
		//       do {
		//         lVar7 = *(long *)(unaff_x20 + 0x18);
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar7 + 0x18) <= uVar9) {
		//           uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         uVar3 = *(uint *)(lVar7 + uVar9 * 4 + 0x20);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar7 = *(long *)(lVar4 + 0x18);
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar7 + 0x18) <= uVar1 + (int)uVar9) {
		//           uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         *(uint *)(lVar7 + (-(ulong)(uVar1 >> 0x1f) & 0xfffffffc00000000 | (ulong)uVar1 << 2) + 0x20
		//                  + uVar9 * 4) = uVar3 << (ulong)(uStack000000000000000c & 0x1f) | uVar8;
		//         uVar9 = uVar9 + 1;
		//         uVar8 = uVar3 >> (ulong)(-unaff_w21 & 0x1f);
		//       } while (uVar6 != uVar9);
		//     }
		//     lVar7 = *(long *)(lVar4 + 0x18);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar7 + 0x18) <= (uint)(uVar6 + (long)(int)uVar1)) {
		//       uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//     *(uint *)(lVar7 + (uVar6 + (long)(int)uVar1) * 4 + 0x20) = uVar8;
		//   }
		//   FUN_00a22cdc(lVar4);
		//   return lVar4;
		// }
	}

	// RVA: 0xA24A68
	public int get_Variant() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Invitation$$get_Variant @ 0xA24A68
		// // public int get_Variant() { }
		//
		// long FUN_00a24a68(void)
		//
		// {
		//   int iVar1;
		//   uint uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   uint in_w8;
		//   long unaff_x20;
		//   int unaff_w21;
		//   ulong uVar5;
		//   int iVar6;
		//   ulong unaff_x23;
		//   long lVar7;
		//   uint uVar8;
		//   ulong uVar9;
		//   long lVar10;
		//   undefined1 auVar11 [16];
		//   uint uStack000000000000000c;
		//
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar1 = *(int *)(unaff_x20 + 0x10);
		//   uStack000000000000000c = in_w8;
		//   auVar11 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar3 = auVar11._0_8_;
		//   iVar6 = (int)unaff_x23;
		//   FUN_00a22574(lVar3,auVar11._8_8_,iVar6 + iVar1 + 1);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = *(uint *)(unaff_x20 + 0x10);
		//   uVar5 = (ulong)uVar8;
		//   if (uStack000000000000000c == 0) {
		//     if (uVar8 == 0) {
		//       if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//     }
		//     else {
		//       uVar9 = 0;
		//       do {
		//         if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar10 = *(long *)(unaff_x20 + 0x18);
		//         lVar7 = *(long *)(lVar3 + 0x18);
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar10 + 0x18) <= uVar9) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar7 + 0x18) <= (uint)(iVar6 + (int)uVar9)) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         *(undefined4 *)
		//          (lVar7 + (-(unaff_x23 >> 0x1f & 1) & 0xfffffffc00000000 | (unaff_x23 & 0xffffffff) << 2) +
		//                   0x20 + uVar9 * 4) = *(undefined4 *)(lVar10 + uVar9 * 4 + 0x20);
		//         uVar9 = uVar9 + 1;
		//       } while (uVar5 != uVar9);
		//     }
		//   }
		//   else {
		//     if (uVar8 == 0) {
		//       if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = 0;
		//       uVar8 = 0;
		//     }
		//     else {
		//       uVar9 = 0;
		//       uVar8 = 0;
		//       do {
		//         lVar7 = *(long *)(unaff_x20 + 0x18);
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar7 + 0x18) <= uVar9) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         uVar2 = *(uint *)(lVar7 + uVar9 * 4 + 0x20);
		//         if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar7 = *(long *)(lVar3 + 0x18);
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar7 + 0x18) <= (uint)(iVar6 + (int)uVar9)) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         *(uint *)(lVar7 + (-(unaff_x23 >> 0x1f & 1) & 0xfffffffc00000000 |
		//                           (unaff_x23 & 0xffffffff) << 2) + 0x20 + uVar9 * 4) =
		//              uVar2 << (ulong)(uStack000000000000000c & 0x1f) | uVar8;
		//         uVar9 = uVar9 + 1;
		//         uVar8 = uVar2 >> (ulong)(-unaff_w21 & 0x1f);
		//       } while (uVar5 != uVar9);
		//     }
		//     lVar7 = *(long *)(lVar3 + 0x18);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar7 + 0x18) <= (uint)(uVar5 + (long)iVar6)) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(uint *)(lVar7 + (uVar5 + (long)iVar6) * 4 + 0x20) = uVar8;
		//   }
		//   FUN_00a22cdc(lVar3);
		//   return lVar3;
		// }
	}

	// RVA: 0xA24A70
	public DateTime get_CreationTime() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Invitation$$get_CreationTime @ 0xA24A70
		// // public DateTime get_CreationTime() { }
		//
		// void FUN_00a24a70(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA24A78
	public override string ToString() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Invitation$$ToString @ 0xA24A78
		// // public override string ToString() { }
		//
		// long FUN_00a24a78(void)
		//
		// {
		//   int iVar1;
		//   uint uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long unaff_x20;
		//   int unaff_w21;
		//   ulong uVar5;
		//   int iVar6;
		//   ulong unaff_x23;
		//   long lVar7;
		//   uint uVar8;
		//   ulong uVar9;
		//   long lVar10;
		//   undefined1 auVar11 [16];
		//   undefined8 in_stack_00000008;
		//
		//   iVar1 = *(int *)(unaff_x20 + 0x10);
		//   auVar11 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar3 = auVar11._0_8_;
		//   iVar6 = (int)unaff_x23;
		//   FUN_00a22574(lVar3,auVar11._8_8_,iVar6 + iVar1 + 1);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = *(uint *)(unaff_x20 + 0x10);
		//   uVar5 = (ulong)uVar8;
		//   if (in_stack_00000008._4_4_ == 0) {
		//     if (uVar8 == 0) {
		//       if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//     }
		//     else {
		//       uVar9 = 0;
		//       do {
		//         if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar10 = *(long *)(unaff_x20 + 0x18);
		//         lVar7 = *(long *)(lVar3 + 0x18);
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar10 + 0x18) <= uVar9) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar7 + 0x18) <= (uint)(iVar6 + (int)uVar9)) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         *(undefined4 *)
		//          (lVar7 + (-(unaff_x23 >> 0x1f & 1) & 0xfffffffc00000000 | (unaff_x23 & 0xffffffff) << 2) +
		//                   0x20 + uVar9 * 4) = *(undefined4 *)(lVar10 + uVar9 * 4 + 0x20);
		//         uVar9 = uVar9 + 1;
		//       } while (uVar5 != uVar9);
		//     }
		//   }
		//   else {
		//     if (uVar8 == 0) {
		//       if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = 0;
		//       uVar8 = 0;
		//     }
		//     else {
		//       uVar9 = 0;
		//       uVar8 = 0;
		//       do {
		//         lVar7 = *(long *)(unaff_x20 + 0x18);
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar7 + 0x18) <= uVar9) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         uVar2 = *(uint *)(lVar7 + uVar9 * 4 + 0x20);
		//         if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar7 = *(long *)(lVar3 + 0x18);
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar7 + 0x18) <= (uint)(iVar6 + (int)uVar9)) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         *(uint *)(lVar7 + (-(unaff_x23 >> 0x1f & 1) & 0xfffffffc00000000 |
		//                           (unaff_x23 & 0xffffffff) << 2) + 0x20 + uVar9 * 4) =
		//              uVar2 << (ulong)(in_stack_00000008._4_4_ & 0x1f) | uVar8;
		//         uVar9 = uVar9 + 1;
		//         uVar8 = uVar2 >> (ulong)(-unaff_w21 & 0x1f);
		//       } while (uVar5 != uVar9);
		//     }
		//     lVar7 = *(long *)(lVar3 + 0x18);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar7 + 0x18) <= (uint)(uVar5 + (long)iVar6)) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(uint *)(lVar7 + (uVar5 + (long)iVar6) * 4 + 0x20) = uVar8;
		//   }
		//   FUN_00a22cdc(lVar3);
		//   return lVar3;
		// }
	}
}
}
