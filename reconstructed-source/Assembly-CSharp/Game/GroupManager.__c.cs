// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3797 | Namespace: (global) | Type: GroupManager.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class GroupManager.<>c
{
	// Fields
	public static readonly GroupManager.<>c <>9; // 0x0
	public static Comparison<DataMatchStats> <>9__22_0; // 0x8
	public static Comparison<DataMatchStats> <>9__22_1; // 0x10

	// Methods

	// RVA: 0x6F0208
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GroupManager.<>c$$.cctor @ 0x6F0208
		// // private static void .cctor() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6F026C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GroupManager.<>c$$.ctor @ 0x6F026C
		// // public void .ctor() { }
		//
		// void FUN_006f026c(undefined8 param_1)
		//
		// {
		//   ulong uVar1;
		//   undefined8 in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//
		//   FUN_00ba33cc(param_1,0);
		//   in_stack_00000018 = 0;
		//   in_stack_00000010 = 0;
		//   FUN_00a935e4(&stack0x00000010,0);
		//   FUN_006ddfd0();
		//   uVar1 = FUN_006e9968();
		//   FUN_00a88190(uVar1 >> 0x20);
		//   FUN_006dd2e8();
		//   return;
		// }
	}

	// RVA: 0x6F0274
	internal int <UpdateStats>b__22_0(DataMatchStats x, DataMatchStats y) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GroupManager.<>c$$<UpdateStats>b__22_0 @ 0x6F0274
		// // internal int <UpdateStats>b__22_0(DataMatchStats x, DataMatchStats y) { }
		//
		// void FUN_006f0274(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uStack0000000000000010;
		//   undefined4 uStack0000000000000018;
		//
		//   uStack0000000000000018 = 0;
		//   uStack0000000000000010 = 0;
		//   FUN_00a935e4(&stack0x00000010,0);
		//   FUN_006ddfd0();
		//   uVar1 = FUN_006e9968();
		//   FUN_00a88190(uVar1 >> 0x20);
		//   FUN_006dd2e8();
		//   return;
		// }
	}

	// RVA: 0x6F02EC
	internal int <UpdateStats>b__22_1(DataMatchStats x, DataMatchStats y) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GroupManager.<>c$$<UpdateStats>b__22_1 @ 0x6F02EC
		// // internal int <UpdateStats>b__22_1(DataMatchStats x, DataMatchStats y) { }
		//
		// void FUN_006f02ec(float param_1)
		//
		// {
		//   long lVar1;
		//   int iVar2;
		//   uint uVar3;
		//   long unaff_x19;
		//   float fVar4;
		//   undefined8 uVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   float unaff_s8;
		//   float unaff_s9;
		//   undefined8 in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//
		//   if (param_1 != unaff_s8) {
		//     iVar2 = *(int *)(unaff_x19 + 0x208);
		//     if (iVar2 == 0) {
		//       uVar3 = *(uint *)(unaff_x19 + 0x324);
		//       uVar6 = FUN_00ba3280();
		//       if ((uVar3 >> 3 & 1) != 0) {
		//         fVar4 = (float)FUN_00ba33bc();
		//         uVar6 = (ulong)(uint)((float)uVar6 - (unaff_s8 - fVar4));
		//       }
		//       uVar3 = *(uint *)(unaff_x19 + 0x324);
		//       uVar7 = FUN_00ba3290();
		//       if ((uVar3 >> 2 & 1) != 0) {
		//         fVar4 = (float)FUN_00ba33cc();
		//         uVar7 = (ulong)(uint)((float)uVar7 - (unaff_s9 - fVar4));
		//       }
		//       in_stack_00000018 = 0;
		//       in_stack_00000010 = 0;
		//       FUN_00a935e4(uVar6,uVar7,&stack0x00000010,0);
		//       FUN_006ddfd0();
		//     }
		//     else if (iVar2 == 2) {
		//       uVar3 = *(uint *)(unaff_x19 + 0x324);
		//       lVar1 = unaff_x19 + 0x2f4;
		//       uVar6 = FUN_00ba3280(lVar1,0);
		//       if ((uVar3 >> 3 & 1) != 0) {
		//         fVar4 = (float)FUN_00ba33bc(lVar1,0);
		//         uVar6 = (ulong)(uint)((float)uVar6 - (unaff_s8 - fVar4));
		//       }
		//       uVar5 = FUN_00ba3290(lVar1,0);
		//       in_stack_00000018 = 0;
		//       in_stack_00000010 = 0;
		//       FUN_00a935e4(uVar6,uVar5,&stack0x00000010,0);
		//       FUN_006ddfd0();
		//       FUN_00ba33cc(lVar1,0);
		//     }
		//     else {
		//       if (iVar2 != 1) {
		//         return;
		//       }
		//       lVar1 = unaff_x19 + 0x2f4;
		//       uVar5 = FUN_00ba3280(lVar1,0);
		//       uVar3 = *(uint *)(unaff_x19 + 0x324);
		//       uVar6 = FUN_00ba3290(lVar1,0);
		//       if ((uVar3 >> 2 & 1) != 0) {
		//         fVar4 = (float)FUN_00ba33cc(lVar1,0);
		//         uVar6 = (ulong)(uint)((float)uVar6 - (unaff_s9 - fVar4));
		//       }
		//       in_stack_00000018 = 0;
		//       in_stack_00000010 = 0;
		//       FUN_00a935e4(uVar5,uVar6,&stack0x00000010,0);
		//       FUN_006ddfd0();
		//       FUN_006e9968();
		//     }
		//     FUN_00a88190();
		//     FUN_006dd2e8();
		//   }
		//   return;
		// }
	}
}
