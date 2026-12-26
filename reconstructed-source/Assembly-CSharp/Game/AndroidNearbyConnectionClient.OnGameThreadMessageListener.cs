// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4046 | Namespace: (global) | Type: AndroidNearbyConnectionClient.OnGameThreadMessageListener
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

private class AndroidNearbyConnectionClient.OnGameThreadMessageListener : IMessageListener
{
	// Fields
	private readonly IMessageListener mListener; // 0x10

	// Methods

	// RVA: 0x755F1C
	public void .ctor(IMessageListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient.OnGameThreadMessageListener$$.ctor @ 0x755F1C
		// // public void .ctor(IMessageListener listener) { }
		//
		// void FUN_00755f1c(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long in_x9;
		//   undefined8 uVar2;
		//
		//   uVar2 = **(undefined8 **)(param_1 + 0x550);
		//   uVar1 = thunk_FUN_0052cc84(**(undefined8 **)(in_x9 + 0x3a8));
		//   FUN_009e2b00(uVar1,uVar2,*(undefined8 *)PTR_DAT_0144ecb8,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_0143c9d8);
		// }
	}

	// RVA: 0x758D2C
	public void OnMessageReceived(string remoteEndpointId, byte[] data, bool isReliableMessage) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient.OnGameThreadMessageListener$$OnMessageReceived @ 0x758D2C
		// // public void OnMessageReceived(string remoteEndpointId, byte[] data, bool isReliableMessage) { }
		//
		// void FUN_00758d2c(void)
		//
		// {
		//   int *piVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   uint uVar7;
		//   uint uVar8;
		//   uint uVar9;
		//   uint uVar10;
		//   undefined *puVar11;
		//   undefined *puVar12;
		//   undefined8 uVar13;
		//   uint unaff_w19;
		//   long lVar14;
		//   long lVar15;
		//   long lVar16;
		//   long lVar17;
		//   long lVar18;
		//   long lVar19;
		//   long lVar20;
		//   long lVar21;
		//   long lVar22;
		//   long lVar23;
		//   long lVar24;
		//   long lVar25;
		//   long lVar26;
		//   undefined4 *puVar27;
		//   uint unaff_w21;
		//   uint uVar28;
		//   long lVar29;
		//   uint unaff_w22;
		//   uint unaff_w23;
		//   uint unaff_w24;
		//   long lVar30;
		//   uint uVar31;
		//   long unaff_x25;
		//   long lVar32;
		//   uint unaff_w27;
		//   uint uVar33;
		//   uint unaff_w28;
		//   long in_stack_00000008;
		//   uint uStack0000000000000014;
		//   undefined8 in_stack_00000018;
		//   uint uStack0000000000000020;
		//   uint uStack0000000000000024;
		//   uint uStack0000000000000028;
		//   uint uStack000000000000002c;
		//   uint uStack0000000000000030;
		//   uint uStack0000000000000034;
		//   uint uStack000000000000003c;
		//   undefined8 in_stack_00000040;
		//   uint uStack000000000000004c;
		//   uint uStack0000000000000050;
		//   long in_stack_00000058;
		//
		//   puVar11 = PTR_DAT_0143e410;
		//   in_stack_00000040._4_4_ = unaff_w22 ^ in_stack_00000040._4_4_;
		//   if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(unaff_x25 + 0x18) <= in_stack_00000040._4_4_ >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000004c =
		//        *(uint *)(unaff_x25 + (ulong)(in_stack_00000040._4_4_ >> 0x18) * 4 + 0x20);
		//   uStack0000000000000034 = unaff_w24 ^ uStack0000000000000030 ^ uStack0000000000000034;
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar31 = uStack0000000000000034 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar31) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack0000000000000020 =
		//        uStack0000000000000028 ^ uStack000000000000002c ^ uStack0000000000000024 ^
		//        in_stack_00000018._4_4_ ^ uStack0000000000000020;
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar28 = uStack0000000000000020 >> 8 & 0xff;
		//   if (*(uint *)(lVar29 + 0x18) <= uVar28) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar2 = unaff_w21 ^ unaff_w28 ^ unaff_w19 ^ unaff_w23 ^ unaff_w27;
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x21) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uStack0000000000000034 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000003c = *(uint *)(lVar15 + (ulong)(uStack0000000000000034 >> 0x18) * 4 + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar33 = uStack0000000000000020 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar33) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= (in_stack_00000040._4_4_ & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x22) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= uStack0000000000000020 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar4) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = in_stack_00000040._4_4_ >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uStack0000000000000034 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x23) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= uVar2 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000014 = *(uint *)(lVar22 + (ulong)(uVar2 >> 0x18) * 4 + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = in_stack_00000040._4_4_ >> 0x10 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uStack0000000000000034 >> 8 & 0xff;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= (uStack0000000000000020 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x24) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar31 = *(uint *)(lVar32 + (ulong)uVar31 * 4 + 0x20) ^ uStack000000000000004c ^
		//            *(uint *)(lVar29 + (ulong)uVar28 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa0);
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar32 + 0x18) <= uVar31 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000004c = *(uint *)(lVar32 + (ulong)(uVar31 >> 0x18) * 4 + 0x20);
		//   uVar28 = *(uint *)(lVar16 + (ulong)uVar33 * 4 + 0x20) ^ uStack000000000000003c ^
		//            *(uint *)(lVar15 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(in_stack_00000040._4_4_ & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa4);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar28 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar29 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar33 = *(uint *)(lVar19 + (ulong)uVar4 * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)(uStack0000000000000020 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uStack0000000000000034 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar33 >> 8 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uVar4 = *(uint *)(lVar23 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000014 ^
		//           *(uint *)(lVar22 + (ulong)uVar7 * 4 + 0x20) ^
		//           *(uint *)(lVar24 + (ulong)(uStack0000000000000020 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0xac);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uStack000000000000003c = *(uint *)(lVar14 + (ulong)(uVar4 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x25) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= uVar28 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar33 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= (uVar31 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= uVar33 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar31 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar28 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x27) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xb8);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= uVar4 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar31 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar10 = uVar28 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar25 + 0x18) <= (uVar33 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x28) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar2 = *(uint *)(lVar29 + (ulong)uVar2 * 4 + 0x20) ^ uStack000000000000004c ^
		//           *(uint *)(lVar32 + (ulong)uVar3 * 4 + 0x20) ^ uStack000000000000003c ^
		//           *(uint *)(in_stack_00000058 + 0xb0);
		//   uVar31 = *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uVar28 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xb4);
		//   uVar28 = *(uint *)(lVar19 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)(uVar33 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar28 & 0xff) * 4 + 0x20) ^ uStack0000000000000014;
		//   uVar33 = *(uint *)(lVar23 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)uVar10 * 4 + 0x20) ^
		//            *(uint *)(lVar25 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xbc);
		//   if (*(int *)(_uStack0000000000000050 + 100) < 0xb) {
		//     lVar32 = 0x28;
		//     uStack000000000000004c = uVar2;
		//     uStack0000000000000050 = uVar28;
		//   }
		//   else {
		//     lVar32 = *(long *)PTR_DAT_0143e410;
		//     if (((*(byte *)(lVar32 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar32 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar32 = *(long *)puVar11;
		//     }
		//     puVar12 = PTR_DAT_0143e410;
		//     lVar32 = *(long *)(*(long *)(lVar32 + 0xb8) + 0x18);
		//     if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar32 + 0x18) <= uVar2 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar29 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar31 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar29 + 0x18) <= uVar3) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar28 >> 8 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar4) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//     uStack000000000000004c = *(uint *)(lVar14 + (ulong)uVar4 * 4 + 0x20);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar15 + 0x18) <= (uVar33 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x29) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar14 + 0x18) <= uVar31 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     uStack000000000000003c = *(uint *)(lVar14 + (ulong)(uVar31 >> 0x18) * 4 + 0x20);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar28 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar16 + 0x18) <= uVar4) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar33 >> 8 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar17 + 0x18) <= (uVar2 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2a) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= uVar28 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar33 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar19 + 0x18) <= uVar6) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar20 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar2 >> 8 & 0xff;
		//     if (*(uint *)(lVar20 + 0x18) <= uVar7) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar21 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//     if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar21 + 0x18) <= (uVar31 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2b) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar22 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar22 + 0x18) <= uVar33 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar23 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     uStack0000000000000014 = *(uint *)(lVar22 + (ulong)(uVar33 >> 0x18) * 4 + 0x20);
		//     if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uVar2 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar23 + 0x18) <= uVar8) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar22 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar9 = uVar31 >> 8 & 0xff;
		//     if (*(uint *)(lVar22 + 0x18) <= uVar9) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar24 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar24 + 0x18) <= (uVar28 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2c) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uVar33 = *(uint *)(lVar29 + (ulong)uVar3 * 4 + 0x20) ^
		//              *(uint *)(lVar32 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^ uStack000000000000004c ^
		//              *(uint *)(lVar15 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xc0);
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar25 + 0x18) <= uVar33 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uStack000000000000004c = *(uint *)(lVar25 + (ulong)(uVar33 >> 0x18) * 4 + 0x20);
		//     uVar2 = *(uint *)(lVar16 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000003c ^
		//             *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//             *(uint *)(lVar17 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//             *(uint *)(in_stack_00000058 + 0xc4);
		//     if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar2 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar32 + 0x18) <= uVar3) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uVar4 = *(uint *)(lVar19 + (ulong)uVar6 * 4 + 0x20) ^
		//             *(uint *)(lVar18 + (ulong)(uVar28 >> 0x18) * 4 + 0x20) ^
		//             *(uint *)(lVar20 + (ulong)uVar7 * 4 + 0x20) ^
		//             *(uint *)(lVar21 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
		//             *(uint *)(in_stack_00000058 + 200);
		//     if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar31 = uVar4 >> 8 & 0xff;
		//     if (*(uint *)(lVar29 + 0x18) <= uVar31) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     uVar28 = *(uint *)(lVar23 + (ulong)uVar8 * 4 + 0x20) ^ uStack0000000000000014 ^
		//              *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//              *(uint *)(lVar24 + (ulong)(uVar28 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xcc);
		//     lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar14 + 0x18) <= (uVar28 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     uStack000000000000003c = *(uint *)(lVar14 + (ulong)(uVar28 & 0xff) * 4 + 0x20);
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2d) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar14 + 0x18) <= uVar2 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar4 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar15 + 0x18) <= uVar5) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar28 >> 8 & 0xff;
		//     if (*(uint *)(lVar16 + 0x18) <= uVar6) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar17 + 0x18) <= (uVar33 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2e) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= uVar4 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar28 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar19 + 0x18) <= uVar7) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uVar33 >> 8 & 0xff;
		//     if (*(uint *)(lVar20 + 0x18) <= uVar8) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar21 + 0x18) <= (uVar2 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2f) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xd8);
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar22 + 0x18) <= uVar28 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar9 = uVar33 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar23 + 0x18) <= uVar9) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = uVar2 >> 8 & 0xff;
		//     if (*(uint *)(lVar24 + 0x18) <= uVar10) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar25 + 0x18) <= (uVar4 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x30) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     uVar3 = *(uint *)(lVar32 + (ulong)uVar3 * 4 + 0x20) ^ uStack000000000000004c ^
		//             *(uint *)(lVar29 + (ulong)uVar31 * 4 + 0x20) ^ uStack000000000000003c ^
		//             *(uint *)(in_stack_00000058 + 0xd0);
		//     piVar1 = (int *)(_uStack0000000000000050 + 100);
		//     uVar31 = *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar16 + (ulong)uVar6 * 4 + 0x20) ^
		//              *(uint *)(lVar17 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xd4);
		//     uStack0000000000000050 =
		//          *(uint *)(lVar19 + (ulong)uVar7 * 4 + 0x20) ^
		//          *(uint *)(lVar18 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//          *(uint *)(lVar20 + (ulong)uVar8 * 4 + 0x20) ^
		//          *(uint *)(lVar21 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ uStack0000000000000014;
		//     uVar33 = *(uint *)(lVar23 + (ulong)uVar9 * 4 + 0x20) ^
		//              *(uint *)(lVar22 + (ulong)(uVar28 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar24 + (ulong)uVar10 * 4 + 0x20) ^
		//              *(uint *)(lVar25 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xdc);
		//     if (*piVar1 < 0xd) {
		//       lVar32 = 0x30;
		//       uStack000000000000004c = uVar3;
		//     }
		//     else {
		//       lVar32 = *(long *)PTR_DAT_0143e410;
		//       if (((*(byte *)(lVar32 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar32 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar32 = *(long *)puVar12;
		//       }
		//       lVar32 = *(long *)(*(long *)(lVar32 + 0xb8) + 0x18);
		//       if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar32 + 0x18) <= uVar3 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar29 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//       if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar28 = uVar31 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar29 + 0x18) <= uVar28) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar15 + 0x18) <= (uVar33 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x31) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x18);
		//       uStack000000000000004c = *(uint *)(in_stack_00000058 + 0xe0);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= uVar31 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uStack0000000000000050 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar4) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar33 >> 8 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar5) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//       uStack000000000000003c = *(uint *)(lVar18 + (ulong)uVar5 * 4 + 0x20);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar19 + 0x18) <= (uVar3 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x32) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x18);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar18 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar20 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar33 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar20 + 0x18) <= uVar5) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar21 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar3 >> 8 & 0xff;
		//       if (*(uint *)(lVar21 + 0x18) <= uVar6) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar22 + 0x18) <= (uVar31 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x33) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x18);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar23 + 0x18) <= uVar33 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar3 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar24 + 0x18) <= uVar7) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar25 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//       if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar31 >> 8 & 0xff;
		//       if (*(uint *)(lVar25 + 0x18) <= uVar8) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar26 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//       if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar26 + 0x18) <= (uStack0000000000000050 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x34) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uVar28 = *(uint *)(lVar29 + (ulong)uVar28 * 4 + 0x20) ^
		//                *(uint *)(lVar32 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar14 + (ulong)uVar2 * 4 + 0x20) ^
		//                *(uint *)(lVar15 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^ uStack000000000000004c;
		//       if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar30 + 0x18) <= uVar28 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uVar2 = *(uint *)(lVar17 + (ulong)uVar4 * 4 + 0x20) ^
		//               *(uint *)(lVar16 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^ uStack000000000000003c ^
		//               *(uint *)(lVar19 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//               *(uint *)(in_stack_00000058 + 0xe4);
		//       if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar2 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar32 + 0x18) <= uVar3) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uStack000000000000004c = *(uint *)(lVar32 + (ulong)uVar3 * 4 + 0x20);
		//       uVar3 = *(uint *)(lVar20 + (ulong)uVar5 * 4 + 0x20) ^
		//               *(uint *)(lVar18 + (ulong)(uStack0000000000000050 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar21 + (ulong)uVar6 * 4 + 0x20) ^
		//               *(uint *)(lVar22 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
		//               *(uint *)(in_stack_00000058 + 0xe8);
		//       if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar31 = uVar3 >> 8 & 0xff;
		//       if (*(uint *)(lVar29 + 0x18) <= uVar31) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uVar33 = *(uint *)(lVar24 + (ulong)uVar7 * 4 + 0x20) ^
		//                *(uint *)(lVar23 + (ulong)(uVar33 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar25 + (ulong)uVar8 * 4 + 0x20) ^
		//                *(uint *)(lVar26 + (ulong)(uStack0000000000000050 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xec);
		//       if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar32 + 0x18) <= (uVar33 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x35) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= uVar2 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uStack000000000000003c = *(uint *)(lVar14 + (ulong)(uVar2 >> 0x18) * 4 + 0x20);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uVar3 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar4) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar33 >> 8 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= (uVar28 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x36) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= uVar3 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar33 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar6) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar28 >> 8 & 0xff;
		//       if (*(uint *)(lVar19 + 0x18) <= uVar7) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar20 + 0x18) <= (uVar2 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x37) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar21 + 0x18) <= uVar33 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar28 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar22 + 0x18) <= uVar8) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = uVar2 >> 8 & 0xff;
		//       if (*(uint *)(lVar23 + 0x18) <= uVar9) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar24 + 0x18) <= (uVar3 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       uStack000000000000004c =
		//            uStack000000000000004c ^ *(uint *)(lVar30 + (ulong)(uVar28 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar29 + (ulong)uVar31 * 4 + 0x20) ^
		//            *(uint *)(lVar32 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xf0);
		//       uVar31 = *(uint *)(lVar15 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000003c ^
		//                *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//                *(uint *)(lVar16 + (ulong)(uVar28 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xf4);
		//       uStack0000000000000050 =
		//            *(uint *)(lVar18 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xf8);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x38) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar32 = 0x38;
		//       uVar33 = *(uint *)(lVar22 + (ulong)uVar8 * 4 + 0x20) ^
		//                *(uint *)(lVar21 + (ulong)(uVar33 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar23 + (ulong)uVar9 * 4 + 0x20) ^
		//                *(uint *)(lVar24 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xfc);
		//     }
		//   }
		//   puVar11 = PTR_DAT_0143e410;
		//   lVar29 = *(long *)PTR_DAT_0143e410;
		//   if (((*(byte *)(lVar29 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar29 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar29 = *(long *)puVar11;
		//   }
		//   lVar29 = *(long *)(*(long *)(lVar29 + 0xb8) + 8);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar29 + 0x18) <= uStack000000000000004c >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar28 = (uint)lVar32;
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar28) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = in_stack_00000058 + lVar32 * 4;
		//   puVar27 = (undefined4 *)(lVar32 + 0x20);
		//   if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(in_stack_00000008 + 0x18) == 0) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x20) =
		//        *(byte *)(lVar29 + (ulong)(uStack000000000000004c >> 0x18) + 0x20) ^
		//        (byte)((uint)*puVar27 >> 0x18);
		//   lVar29 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar31 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar29 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar28) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x21) =
		//        (byte)*(undefined2 *)(lVar32 + 0x22) ^ *(byte *)(lVar29 + (ulong)uVar2 + 0x20);
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar28) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x22) =
		//        *(byte *)(lVar32 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*puVar27 >> 8);
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar32 + 0x18) <= (uVar33 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar28) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 4) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x23) =
		//        (byte)*puVar27 ^ *(byte *)(lVar32 + (ulong)(uVar33 & 0xff) + 0x20);
		//   uVar2 = uVar28 | 1;
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar32 + 0x18) <= uVar31 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = in_stack_00000058 + (ulong)uVar2 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x24) =
		//        *(byte *)(lVar29 + 0x23) ^ *(byte *)(lVar32 + (ulong)(uVar31 >> 0x18) + 0x20);
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x25) =
		//        (byte)*(undefined2 *)(lVar29 + 0x22) ^ *(byte *)(lVar32 + (ulong)uVar3 + 0x20);
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar33 >> 8 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x26) =
		//        *(byte *)(lVar32 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar29 + 0x20) >> 8);
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar32 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x27) =
		//        (byte)*(undefined4 *)(lVar29 + 0x20) ^
		//        *(byte *)(lVar32 + (ulong)(uStack000000000000004c & 0xff) + 0x20);
		//   uVar2 = uVar2 + 1;
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar32 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = in_stack_00000058 + (ulong)uVar2 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x28) =
		//        *(byte *)(lVar29 + 0x23) ^ *(byte *)(lVar32 + (ulong)(uStack0000000000000050 >> 0x18) + 0x20)
		//   ;
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar33 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x29) =
		//        (byte)*(undefined2 *)(lVar29 + 0x22) ^ *(byte *)(lVar32 + (ulong)uVar3 + 0x20);
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uStack000000000000004c >> 8 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xb) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2a) =
		//        *(byte *)(lVar32 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar29 + 0x20) >> 8);
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar32 + 0x18) <= (uVar31 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xc) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2b) =
		//        (byte)*(undefined4 *)(lVar29 + 0x20) ^ *(byte *)(lVar32 + (ulong)(uVar31 & 0xff) + 0x20);
		//   uVar28 = uVar28 | 3;
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar32 + 0x18) <= uVar33 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar28) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = in_stack_00000058 + (ulong)uVar28 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xd) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2c) =
		//        *(byte *)(lVar29 + 0x23) ^ *(byte *)(lVar32 + (ulong)(uVar33 >> 0x18) + 0x20);
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uStack000000000000004c >> 0x10 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar28) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xe) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2d) =
		//        (byte)*(undefined2 *)(lVar29 + 0x22) ^ *(byte *)(lVar32 + (ulong)uVar2 + 0x20);
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar31 = uVar31 >> 8 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar31) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar28) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xf) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2e) =
		//        *(byte *)(lVar32 + (ulong)uVar31 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar29 + 0x20) >> 8);
		//   lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uStack0000000000000050 & 0xff) < *(uint *)(lVar32 + 0x18)) {
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar28) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (0xf < *(uint *)(in_stack_00000008 + 0x18)) {
		//       *(byte *)(in_stack_00000008 + 0x2f) =
		//            (byte)*(undefined4 *)(lVar29 + 0x20) ^
		//            *(byte *)(lVar32 + (ulong)(uStack0000000000000050 & 0xff) + 0x20);
		//       return;
		//     }
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar13,0,0);
		// }
	}

	// RVA: 0x758E50
	public void OnRemoteEndpointDisconnected(string remoteEndpointId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient.OnGameThreadMessageListener$$OnRemoteEndpointDisconnected @ 0x758E50
		// // public void OnRemoteEndpointDisconnected(string remoteEndpointId) { }
		//
		// void FUN_00758e50(void)
		//
		// {
		//   int *piVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   uint uVar7;
		//   undefined *puVar8;
		//   undefined *puVar9;
		//   undefined8 uVar10;
		//   long in_x9;
		//   long lVar11;
		//   long lVar12;
		//   long lVar13;
		//   long lVar14;
		//   long lVar15;
		//   long lVar16;
		//   long lVar17;
		//   long lVar18;
		//   long lVar19;
		//   long lVar20;
		//   undefined4 *puVar21;
		//   uint unaff_w20;
		//   uint uVar22;
		//   ulong uVar23;
		//   long *unaff_x23;
		//   ulong unaff_x24;
		//   uint uVar24;
		//   uint unaff_w26;
		//   long lVar25;
		//   uint uVar26;
		//   long lVar27;
		//   uint unaff_w28;
		//   long in_stack_00000008;
		//   uint uStack0000000000000014;
		//   uint uStack000000000000001c;
		//   uint uStack0000000000000024;
		//   uint uStack000000000000002c;
		//   uint uStack0000000000000034;
		//   uint uStack000000000000003c;
		//   uint uStack0000000000000044;
		//   uint uStack0000000000000048;
		//   uint uStack000000000000004c;
		//   uint uStack0000000000000050;
		//   long in_stack_00000058;
		//
		//   puVar8 = PTR_DAT_0143e410;
		//   lVar11 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   uStack0000000000000044 = *(uint *)(in_x9 + 0x20);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= (unaff_w28 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x21) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar23 = unaff_x24 >> 0x18 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= (uint)uVar23) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   uStack000000000000003c = *(uint *)(lVar12 + uVar23 * 4 + 0x20);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar22 = unaff_w26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar22) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar26 = unaff_w28 >> 8 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar26) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   uStack0000000000000034 = *(uint *)(lVar12 + (ulong)uVar26 * 4 + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (unaff_w20 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uStack000000000000002c = *(uint *)(lVar14 + (ulong)(unaff_w20 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x22) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar12 + 0x18) <= unaff_w26 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar26 = unaff_w28 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar26) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   uStack0000000000000024 = *(uint *)(lVar14 + (ulong)uVar26 * 4 + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar26 = unaff_w20 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar26) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = (uint)unaff_x24 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x23) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   uStack000000000000001c = *(uint *)(in_stack_00000058 + 0xa8);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= unaff_w28 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   uStack0000000000000014 = *(uint *)(lVar16 + (ulong)(unaff_w28 >> 0x18) * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar24 = unaff_w20 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar24) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = (uint)unaff_x24 >> 8 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= (unaff_w26 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x24) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uVar3 = uStack0000000000000048 ^ uStack000000000000004c ^ uStack0000000000000044 ^
		//           *(uint *)(lVar11 + (ulong)(unaff_w28 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0xa0);
		//   lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= uVar3 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar22 = *(uint *)(lVar13 + (ulong)uVar22 * 4 + 0x20) ^ uStack000000000000003c ^
		//            uStack0000000000000034 ^ uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xa4);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar22 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar27 + 0x18) <= uVar5) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar26 = uStack0000000000000024 ^ *(uint *)(lVar12 + (ulong)(unaff_w26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)uVar26 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)uVar2 * 4 + 0x20) ^ uStack000000000000001c;
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000044 = *(uint *)(lVar13 + (ulong)uVar2 * 4 + 0x20);
		//   uVar2 = *(uint *)(lVar17 + (ulong)uVar24 * 4 + 0x20) ^ uStack0000000000000014 ^
		//           *(uint *)(lVar16 + (ulong)uVar4 * 4 + 0x20) ^
		//           *(uint *)(lVar18 + (ulong)(unaff_w26 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0xac);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar12 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uStack000000000000003c = *(uint *)(lVar12 + (ulong)(uVar2 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x25) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar12 + 0x18) <= uVar22 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar24 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar24) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack0000000000000034 = *(uint *)(lVar13 + (ulong)uVar24 * 4 + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar24 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar24) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uStack000000000000002c = *(uint *)(lVar13 + (ulong)(uVar3 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x26) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= uVar26 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000024 = *(uint *)(lVar13 + (ulong)(uVar26 >> 0x18) * 4 + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar6) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack000000000000001c = *(uint *)(lVar13 + (ulong)uVar6 * 4 + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar22 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x27) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xb8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= uVar2 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar6) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar22 >> 8 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x28) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uStack000000000000004c =
		//        *(uint *)(lVar27 + (ulong)uVar5 * 4 + 0x20) ^
		//        *(uint *)(lVar11 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^ uStack0000000000000044 ^
		//        uStack000000000000003c ^ *(uint *)(in_stack_00000058 + 0xb0);
		//   uVar24 = uStack0000000000000034 ^ *(uint *)(lVar12 + (ulong)(uVar22 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)uVar24 * 4 + 0x20) ^ uStack000000000000002c ^
		//            *(uint *)(in_stack_00000058 + 0xb4);
		//   uVar22 = *(uint *)(lVar15 + (ulong)uVar4 * 4 + 0x20) ^ uStack0000000000000024 ^
		//            uStack000000000000001c ^ *(uint *)(lVar16 + (ulong)(uVar22 & 0xff) * 4 + 0x20) ^
		//            uStack0000000000000014;
		//   uVar26 = *(uint *)(lVar17 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xbc);
		//   if (*(int *)(_uStack0000000000000050 + 100) < 0xb) {
		//     lVar11 = 0x28;
		//     uStack0000000000000050 = uVar22;
		//   }
		//   else {
		//     lVar11 = *(long *)PTR_DAT_0143e410;
		//     if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar11 = *(long *)puVar8;
		//     }
		//     puVar9 = PTR_DAT_0143e410;
		//     lVar11 = *(long *)(*(long *)(lVar11 + 0xb8) + 0x18);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar11 + 0x18) <= uStack000000000000004c >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x20);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar24 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar2) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x28);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar22 >> 8 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar4) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x30);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar14 + 0x18) <= (uVar26 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x29) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x18);
		//     uStack0000000000000044 = *(uint *)(in_stack_00000058 + 0xc0);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar15 + 0x18) <= uVar24 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x20);
		//     uStack000000000000003c = *(uint *)(lVar15 + (ulong)(uVar24 >> 0x18) * 4 + 0x20);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar22 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar16 + 0x18) <= uVar3) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x28);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar26 >> 8 & 0xff;
		//     if (*(uint *)(lVar15 + 0x18) <= uVar5) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x30);
		//     uStack0000000000000034 = *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar17 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     uStack000000000000002c = *(uint *)(lVar17 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20);
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2a) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x18);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar15 + 0x18) <= uVar22 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x20);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar26 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar17 + 0x18) <= uVar5) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x28);
		//     uStack0000000000000024 = *(uint *)(lVar17 + (ulong)uVar5 * 4 + 0x20);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uStack000000000000004c >> 8 & 0xff;
		//     if (*(uint *)(lVar18 + 0x18) <= uVar5) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x30);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar17 + 0x18) <= (uVar24 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2b) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar27 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x18);
		//     uStack000000000000001c = *(uint *)(in_stack_00000058 + 200);
		//     if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar27 + 0x18) <= uVar26 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x20);
		//     uStack0000000000000014 = *(uint *)(lVar27 + (ulong)(uVar26 >> 0x18) * 4 + 0x20);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uStack000000000000004c >> 0x10 & 0xff;
		//     if (*(uint *)(lVar19 + 0x18) <= uVar6) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar27 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x28);
		//     if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar24 >> 8 & 0xff;
		//     if (*(uint *)(lVar27 + 0x18) <= uVar7) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar20 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x30);
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar20 + 0x18) <= (uVar22 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2c) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uVar26 = *(uint *)(lVar12 + (ulong)uVar2 * 4 + 0x20) ^
		//              *(uint *)(lVar11 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar13 + (ulong)uVar4 * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^ uStack0000000000000044;
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar25 + 0x18) <= uVar26 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uVar2 = *(uint *)(lVar16 + (ulong)uVar3 * 4 + 0x20) ^ uStack000000000000003c ^
		//             uStack0000000000000034 ^ uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xc4);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar2 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar11 + 0x18) <= uVar4) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uVar3 = uStack0000000000000024 ^ *(uint *)(lVar15 + (ulong)(uVar22 >> 0x18) * 4 + 0x20) ^
		//             *(uint *)(lVar18 + (ulong)uVar5 * 4 + 0x20) ^
		//             *(uint *)(lVar17 + (ulong)(uVar24 & 0xff) * 4 + 0x20) ^ uStack000000000000001c;
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar24 = uVar3 >> 8 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar24) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     uVar22 = *(uint *)(lVar19 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000014 ^
		//              *(uint *)(lVar27 + (ulong)uVar7 * 4 + 0x20) ^
		//              *(uint *)(lVar20 + (ulong)(uVar22 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xcc);
		//     lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     uStack0000000000000044 = *(uint *)(lVar12 + (ulong)uVar24 * 4 + 0x20);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= (uVar22 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     uStack000000000000003c = *(uint *)(lVar13 + (ulong)(uVar22 & 0xff) * 4 + 0x20);
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2d) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= uVar2 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar24 = uVar3 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar24) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uStack0000000000000034 = *(uint *)(lVar13 + (ulong)uVar24 * 4 + 0x20);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar24 = uVar22 >> 8 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar24) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= (uVar26 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     uStack000000000000002c = *(uint *)(lVar13 + (ulong)(uVar26 & 0xff) * 4 + 0x20);
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2e) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= uVar3 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uStack0000000000000024 = *(uint *)(lVar13 + (ulong)(uVar3 >> 0x18) * 4 + 0x20);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar22 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar15 + 0x18) <= uVar5) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar26 >> 8 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar6) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     uStack000000000000001c = *(uint *)(lVar13 + (ulong)uVar6 * 4 + 0x20);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar16 + 0x18) <= (uVar2 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2f) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xd8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= uVar22 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar26 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar17 + 0x18) <= uVar6) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar2 >> 8 & 0xff;
		//     if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar27 + 0x18) <= (uVar3 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x30) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     uStack000000000000004c =
		//          *(uint *)(lVar11 + (ulong)uVar4 * 4 + 0x20) ^
		//          *(uint *)(lVar25 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^ uStack0000000000000044 ^
		//          uStack000000000000003c ^ *(uint *)(in_stack_00000058 + 0xd0);
		//     piVar1 = (int *)(_uStack0000000000000050 + 100);
		//     uVar24 = uStack0000000000000034 ^ *(uint *)(lVar12 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)uVar24 * 4 + 0x20) ^ uStack000000000000002c ^
		//              *(uint *)(in_stack_00000058 + 0xd4);
		//     uStack0000000000000050 =
		//          *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20) ^ uStack0000000000000024 ^
		//          uStack000000000000001c ^ *(uint *)(lVar16 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//          uStack0000000000000014;
		//     uVar26 = *(uint *)(lVar17 + (ulong)uVar6 * 4 + 0x20) ^
		//              *(uint *)(lVar13 + (ulong)(uVar22 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//              *(uint *)(lVar27 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xdc);
		//     if (*piVar1 < 0xd) {
		//       lVar11 = 0x30;
		//     }
		//     else {
		//       lVar11 = *(long *)PTR_DAT_0143e410;
		//       if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar11 = *(long *)puVar9;
		//       }
		//       lVar11 = *(long *)(*(long *)(lVar11 + 0xb8) + 0x18);
		//       if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar11 + 0x18) <= uStack000000000000004c >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar22 = uVar24 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar12 + 0x18) <= uVar22) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//       if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= (uVar26 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x31) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x18);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar15 + 0x18) <= uVar24 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       uStack0000000000000044 = *(uint *)(lVar15 + (ulong)(uVar24 >> 0x18) * 4 + 0x20);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uStack0000000000000050 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar16 + 0x18) <= uVar4) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar26 >> 8 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar3) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       uStack000000000000003c = *(uint *)(lVar15 + (ulong)uVar3 * 4 + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uStack0000000000000034 = *(uint *)(lVar17 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20)
		//       ;
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x32) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x18);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar15 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar26 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar3) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       uStack000000000000002c = *(uint *)(lVar17 + (ulong)uVar3 * 4 + 0x20);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uStack000000000000004c >> 8 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar3) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= (uVar24 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x33) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar27 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x18);
		//       uStack0000000000000024 = *(uint *)(in_stack_00000058 + 0xe8);
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar27 + 0x18) <= uVar26 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       uStack000000000000001c = *(uint *)(lVar27 + (ulong)(uVar26 >> 0x18) * 4 + 0x20);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uStack000000000000004c >> 0x10 & 0xff;
		//       if (*(uint *)(lVar19 + 0x18) <= uVar5) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar27 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar24 >> 8 & 0xff;
		//       if (*(uint *)(lVar27 + 0x18) <= uVar6) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar20 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar20 + 0x18) <= (uStack0000000000000050 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uVar4 = *(uint *)(lVar16 + (ulong)uVar4 * 4 + 0x20) ^ uStack0000000000000044;
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x34) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uStack0000000000000044 = *(uint *)(in_stack_00000058 + 0xec);
		//       uVar22 = *(uint *)(lVar12 + (ulong)uVar22 * 4 + 0x20) ^
		//                *(uint *)(lVar11 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar13 + (ulong)uVar2 * 4 + 0x20) ^
		//                *(uint *)(lVar14 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xe0);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= uVar22 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uVar26 = uVar4 ^ uStack000000000000003c ^ uStack0000000000000034 ^
		//                *(uint *)(in_stack_00000058 + 0xe4);
		//       if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uVar26 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar11 + 0x18) <= uVar2) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uVar4 = uStack000000000000002c ^
		//               *(uint *)(lVar15 + (ulong)(uStack0000000000000050 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar18 + (ulong)uVar3 * 4 + 0x20) ^
		//               *(uint *)(lVar17 + (ulong)(uVar24 & 0xff) * 4 + 0x20) ^ uStack0000000000000024;
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar24 = uVar4 >> 8 & 0xff;
		//       if (*(uint *)(lVar12 + 0x18) <= uVar24) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uVar3 = *(uint *)(lVar19 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000001c ^
		//               *(uint *)(lVar27 + (ulong)uVar6 * 4 + 0x20) ^
		//               *(uint *)(lVar20 + (ulong)(uStack0000000000000050 & 0xff) * 4 + 0x20) ^
		//               uStack0000000000000044;
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar13 + 0x18) <= (uVar3 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uStack0000000000000044 = *(uint *)(lVar13 + (ulong)(uVar3 & 0xff) * 4 + 0x20);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x35) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar13 + 0x18) <= uVar26 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uStack000000000000003c = *(uint *)(lVar13 + (ulong)(uVar26 >> 0x18) * 4 + 0x20);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar4 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar3 >> 8 & 0xff;
		//       if (*(uint *)(lVar13 + 0x18) <= uVar6) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uStack0000000000000034 = *(uint *)(lVar13 + (ulong)uVar6 * 4 + 0x20);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar15 + 0x18) <= (uVar22 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uStack000000000000002c = *(uint *)(lVar15 + (ulong)(uVar22 & 0xff) * 4 + 0x20);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x36) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar13 + 0x18) <= uVar4 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar3 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar6) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar22 >> 8 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uStack0000000000000024 = *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar18 + 0x18) <= (uVar26 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uStack000000000000001c = *(uint *)(lVar18 + (ulong)(uVar26 & 0xff) * 4 + 0x20);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x37) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= uVar3 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar22 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar26 = uVar26 >> 8 & 0xff;
		//       if (*(uint *)(lVar27 + 0x18) <= uVar26) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar19 + 0x18) <= (uVar4 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uStack000000000000004c =
		//            *(uint *)(lVar11 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar22 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar12 + (ulong)uVar24 * 4 + 0x20) ^ uStack0000000000000044 ^
		//            *(uint *)(in_stack_00000058 + 0xf0);
		//       uVar24 = *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000003c ^
		//                uStack0000000000000034 ^ uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xf4)
		//       ;
		//       uStack0000000000000050 =
		//            *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^ uStack0000000000000024 ^
		//            uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0xf8);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x38) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar11 = 0x38;
		//       uVar26 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//                *(uint *)(lVar17 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar27 + (ulong)uVar26 * 4 + 0x20) ^
		//                *(uint *)(lVar19 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xfc);
		//     }
		//   }
		//   puVar8 = PTR_DAT_0143e410;
		//   lVar12 = *(long *)PTR_DAT_0143e410;
		//   if (((*(byte *)(lVar12 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar12 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar12 = *(long *)puVar8;
		//   }
		//   lVar12 = *(long *)(*(long *)(lVar12 + 0xb8) + 8);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar12 + 0x18) <= uStack000000000000004c >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uVar22 = (uint)lVar11;
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar11 = in_stack_00000058 + lVar11 * 4;
		//   puVar21 = (undefined4 *)(lVar11 + 0x20);
		//   if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(in_stack_00000008 + 0x18) == 0) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x20) =
		//        *(byte *)(lVar12 + (ulong)(uStack000000000000004c >> 0x18) + 0x20) ^
		//        (byte)((uint)*puVar21 >> 0x18);
		//   lVar12 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar24 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x21) =
		//        (byte)*(undefined2 *)(lVar11 + 0x22) ^ *(byte *)(lVar12 + (ulong)uVar2 + 0x20);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 3) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x22) =
		//        *(byte *)(lVar11 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*puVar21 >> 8);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x23) =
		//        (byte)*puVar21 ^ *(byte *)(lVar11 + (ulong)(uVar26 & 0xff) + 0x20);
		//   uVar2 = uVar22 | 1;
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= uVar24 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = in_stack_00000058 + (ulong)uVar2 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 5) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x24) =
		//        *(byte *)(lVar12 + 0x23) ^ *(byte *)(lVar11 + (ulong)(uVar24 >> 0x18) + 0x20);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uStack0000000000000050 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 6) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x25) =
		//        (byte)*(undefined2 *)(lVar12 + 0x22) ^ *(byte *)(lVar11 + (ulong)uVar4 + 0x20);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 7) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x26) =
		//        *(byte *)(lVar11 + (ulong)uVar4 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar12 + 0x20) >> 8);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 8) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x27) =
		//        (byte)*(undefined4 *)(lVar12 + 0x20) ^
		//        *(byte *)(lVar11 + (ulong)(uStack000000000000004c & 0xff) + 0x20);
		//   uVar2 = uVar2 + 1;
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = in_stack_00000058 + (ulong)uVar2 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 9) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x28) =
		//        *(byte *)(lVar12 + 0x23) ^ *(byte *)(lVar11 + (ulong)(uStack0000000000000050 >> 0x18) + 0x20)
		//   ;
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 10) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x29) =
		//        (byte)*(undefined2 *)(lVar12 + 0x22) ^ *(byte *)(lVar11 + (ulong)uVar4 + 0x20);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uStack000000000000004c >> 8 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xb) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2a) =
		//        *(byte *)(lVar11 + (ulong)uVar4 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar12 + 0x20) >> 8);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= (uVar24 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xc) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2b) =
		//        (byte)*(undefined4 *)(lVar12 + 0x20) ^ *(byte *)(lVar11 + (ulong)(uVar24 & 0xff) + 0x20);
		//   uVar22 = uVar22 | 3;
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= uVar26 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = in_stack_00000058 + (ulong)uVar22 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xd) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2c) =
		//        *(byte *)(lVar12 + 0x23) ^ *(byte *)(lVar11 + (ulong)(uVar26 >> 0x18) + 0x20);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar26 = uStack000000000000004c >> 0x10 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar26) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xe) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2d) =
		//        (byte)*(undefined2 *)(lVar12 + 0x22) ^ *(byte *)(lVar11 + (ulong)uVar26 + 0x20);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar26 = uVar24 >> 8 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar26) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xf) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2e) =
		//        *(byte *)(lVar11 + (ulong)uVar26 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar12 + 0x20) >> 8);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uStack0000000000000050 & 0xff) < *(uint *)(lVar11 + 0x18)) {
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar22) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (0xf < *(uint *)(in_stack_00000008 + 0x18)) {
		//       *(byte *)(in_stack_00000008 + 0x2f) =
		//            (byte)*(undefined4 *)(lVar12 + 0x20) ^
		//            *(byte *)(lVar11 + (ulong)(uStack0000000000000050 & 0xff) + 0x20);
		//       return;
		//     }
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar10,0,0);
		// }
	}
}
