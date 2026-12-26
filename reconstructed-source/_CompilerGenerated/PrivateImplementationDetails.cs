// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4235 | Namespace: (global) | Type: <PrivateImplementationDetails>
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
internal sealed class <PrivateImplementationDetails>
{
	// Fields
	internal static readonly <PrivateImplementationDetails>.__StaticArrayInitTypeSize=16 02E4414E7DFA0F3AA2387EE8EA7AB31431CB406A /*Metadata offset 0x2408F4*/; // 0x0

	// Methods

	// RVA: 0x718518
	internal static uint ComputeStringHash(string s) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] <PrivateImplementationDetails>$$ComputeStringHash @ 0x718518
		// // uint32_t _PrivateImplementationDetails___ComputeStringHash (System_String_o* s, const MethodInfo* method);
		//
		// void FUN_00718518(long param_1)
		//
		// {
		//   float fVar1;
		//   long *unaff_x27;
		//   float fVar2;
		//   double dVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float fVar6;
		//   double in_stack_00000000;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_00717fbc(*(undefined4 *)(param_1 + 0x10));
		//   FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//   FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x1c),2);
		//   FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//   FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//   fVar2 = (float)func_0x00ba3280(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar2 = -unaff_s9 - fVar2;
		//   dVar3 = (double)modf((double)fVar2);
		//   if (fVar2 < 0.0 == NAN(fVar2)) {
		//     if (dVar3 == 0.5) {
		//       fVar2 = 1.0;
		//       goto code_r0x00718f18;
		//     }
		//     fVar6 = (float)(int)(fVar2 + 0.5);
		//   }
		//   else if (dVar3 == -0.5) {
		//     fVar2 = -1.0;
		// code_r0x00718f18:
		//     fVar6 = (float)in_stack_00000000;
		//     if (((long)in_stack_00000000 & 1U) != 0) {
		//       fVar6 = (float)in_stack_00000000 + fVar2;
		//     }
		//   }
		//   else {
		//     fVar6 = (float)(int)(fVar2 + -0.5);
		//   }
		//   fVar2 = (float)func_0x00ba3290(&stack0x00000020,0);
		//   fVar2 = -unaff_s8 - fVar2;
		//   dVar3 = (double)modf((double)fVar2);
		//   if (fVar2 < 0.0 == NAN(fVar2)) {
		//     if (dVar3 != 0.5) {
		//       uVar5 = (ulong)(uint)(int)(fVar2 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar2 = 1.0;
		//   }
		//   else {
		//     if (dVar3 != -0.5) {
		//       uVar5 = (ulong)(uint)(int)(fVar2 + -0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar2 = -1.0;
		//   }
		//   fVar1 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar1 = (float)in_stack_00000000 + fVar2;
		//   }
		//   uVar5 = (ulong)(uint)fVar1;
		// code_r0x00718fd4:
		//   FUN_0074cc70(fVar6,uVar5);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = FUN_0074cf38(0);
		//   FUN_0071aae8(uStack0000000000000010,uStack0000000000000014,uStack0000000000000018,
		//                uStack000000000000001c,0,0,uVar4,uVar5,0);
		//   return;
		// }
	}
}
