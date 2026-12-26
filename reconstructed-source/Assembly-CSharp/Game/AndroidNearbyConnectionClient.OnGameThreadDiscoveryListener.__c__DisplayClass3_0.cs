// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4051 | Namespace: (global) | Type: AndroidNearbyConnectionClient.OnGameThreadDiscoveryListener.<>c__DisplayClass3_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidNearbyConnectionClient.OnGameThreadDiscoveryListener.<>c__DisplayClass3_0
{
	// Fields
	public AndroidNearbyConnectionClient.OnGameThreadDiscoveryListener <>4__this; // 0x10
	public string lostEndpointId; // 0x18

	// Methods

	// RVA: 0x758B4C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient.OnGameThreadDiscoveryListener.<>c__DisplayClass3_0$$.ctor @ 0x758B4C
		// // public void .ctor() { }
		//
		// void FUN_00758b4c(void)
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
		//   undefined *puVar10;
		//   undefined *puVar11;
		//   bool in_CY;
		//   undefined8 uVar12;
		//   long unaff_x19;
		//   long lVar13;
		//   long lVar14;
		//   long lVar15;
		//   long lVar16;
		//   long lVar17;
		//   long lVar18;
		//   long lVar19;
		//   long lVar20;
		//   long lVar21;
		//   long lVar22;
		//   undefined4 *puVar23;
		//   long unaff_x20;
		//   uint uVar24;
		//   long unaff_x21;
		//   ulong uVar25;
		//   long lVar26;
		//   uint unaff_w22;
		//   long *unaff_x23;
		//   long lVar27;
		//   uint unaff_w24;
		//   long lVar28;
		//   uint unaff_w25;
		//   uint uVar29;
		//   long lVar30;
		//   uint unaff_w26;
		//   long lVar31;
		//   long lVar32;
		//   uint unaff_w27;
		//   uint uVar33;
		//   ulong unaff_x28;
		//   long in_stack_00000008;
		//   uint uStack0000000000000014;
		//   uint uStack000000000000001c;
		//   uint uStack0000000000000024;
		//   uint uStack0000000000000028;
		//   uint uStack000000000000002c;
		//   uint uStack0000000000000030;
		//   uint uStack0000000000000034;
		//   uint uStack0000000000000038;
		//   uint uStack000000000000003c;
		//   uint uStack0000000000000040;
		//   uint uStack0000000000000044;
		//   uint uStack0000000000000048;
		//   uint uStack000000000000004c;
		//   uint uStack0000000000000050;
		//   long in_stack_00000058;
		//
		//   puVar10 = PTR_DAT_0143e410;
		//   if (in_CY) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(unaff_x19 + unaff_x21 * 4 + 0x20);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= (unaff_w24 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar13 + (ulong)(unaff_w24 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(unaff_x20 + 0x18) < 0x1f) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar25 = unaff_x28 >> 0x18 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= (uint)uVar25) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar29 = unaff_w22 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar29) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar24 = unaff_w24 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar24) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= (unaff_w26 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 0x18) < 0x20) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000044 =
		//        unaff_w25 ^ uStack000000000000004c ^ uStack0000000000000048 ^ unaff_w27 ^
		//        uStack0000000000000044;
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uStack0000000000000044 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000034 =
		//        uStack000000000000003c ^ uStack0000000000000040 ^ uStack0000000000000038 ^
		//        uStack0000000000000030 ^ uStack0000000000000034;
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar33 = uStack0000000000000034 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar31 + 0x18) <= uVar33) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar2 = uStack0000000000000028 ^ uStack000000000000002c ^ uStack0000000000000024 ^
		//           uStack000000000000001c ^ *(uint *)(unaff_x20 + 0x98);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar26 + 0x18) <= uVar3) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar29 = *(uint *)(lVar14 + (ulong)uVar29 * 4 + 0x20) ^ *(uint *)(lVar13 + uVar25 * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)uVar24 * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)(unaff_w26 & 0xff) * 4 + 0x20) ^ *(uint *)(unaff_x20 + 0x9c);
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x21) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= uStack0000000000000034 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar24 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar24) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar27 + 0x18) <= uVar4) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uStack0000000000000044 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x22) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar2 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack0000000000000024 = *(uint *)(lVar18 + (ulong)uVar5 * 4 + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uStack0000000000000044 >> 8 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= (uStack0000000000000034 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x23) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack000000000000001c = *(uint *)(in_stack_00000058 + 0xa8);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= uVar29 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000014 = *(uint *)(lVar20 + (ulong)(uVar29 >> 0x18) * 4 + 0x20);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uStack0000000000000044 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uStack0000000000000034 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x24) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar29 = *(uint *)(lVar31 + (ulong)uVar33 * 4 + 0x20) ^
		//            *(uint *)(lVar30 + (ulong)(uStack0000000000000044 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar26 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa0);
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= uVar29 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar24 = *(uint *)(lVar15 + (ulong)uVar24 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uStack0000000000000034 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)uVar4 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uStack0000000000000044 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa4);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar33 = uVar24 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar33) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar3 = uStack0000000000000024 ^ *(uint *)(lVar17 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar19 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar18 + (ulong)(uStack0000000000000034 & 0xff) * 4 + 0x20) ^
		//           uStack000000000000001c;
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar4) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uVar2 = *(uint *)(lVar21 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000014 ^
		//           *(uint *)(lVar20 + (ulong)uVar7 * 4 + 0x20) ^
		//           *(uint *)(lVar22 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xac)
		//   ;
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x25) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar27 + 0x18) <= uVar24 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar31 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar26 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x26) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar3 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000024 = *(uint *)(lVar17 + (ulong)(uVar3 >> 0x18) * 4 + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack000000000000001c = *(uint *)(lVar17 + (ulong)uVar8 * 4 + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar24 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x27) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xb8);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar2 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar24 >> 8 & 0xff;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar9) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x28) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000004c =
		//        *(uint *)(lVar30 + (ulong)uVar33 * 4 + 0x20) ^
		//        *(uint *)(lVar13 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//        *(uint *)(lVar14 + (ulong)uVar4 * 4 + 0x20) ^
		//        *(uint *)(lVar15 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xb0);
		//   uVar29 = *(uint *)(lVar31 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar27 + (ulong)(uVar24 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar26 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xb4);
		//   uVar24 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^ uStack0000000000000024 ^
		//            uStack000000000000001c ^ *(uint *)(lVar19 + (ulong)(uVar24 & 0xff) * 4 + 0x20) ^
		//            uStack0000000000000014;
		//   uVar33 = *(uint *)(lVar20 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xbc);
		//   if (*(int *)(_uStack0000000000000050 + 100) < 0xb) {
		//     lVar13 = 0x28;
		//     uStack0000000000000050 = uVar24;
		//   }
		//   else {
		//     lVar13 = *(long *)PTR_DAT_0143e410;
		//     if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar13 = *(long *)puVar10;
		//     }
		//     puVar11 = PTR_DAT_0143e410;
		//     lVar13 = *(long *)(*(long *)(lVar13 + 0xb8) + 0x18);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= uStack000000000000004c >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar29 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar24 >> 8 & 0xff;
		//     if (*(uint *)(lVar15 + 0x18) <= uVar3) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar27 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//     if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar27 + 0x18) <= (uVar33 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x29) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar30 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//     if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar30 + 0x18) <= uVar29 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar31 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//     if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar24 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar31 + 0x18) <= uVar4) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar26 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//     if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar33 >> 8 & 0xff;
		//     if (*(uint *)(lVar26 + 0x18) <= uVar5) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar16 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2a) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar17 + 0x18) <= uVar24 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar33 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar18 + 0x18) <= uVar6) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//     uStack0000000000000024 = *(uint *)(lVar18 + (ulong)uVar6 * 4 + 0x20);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uStack000000000000004c >> 8 & 0xff;
		//     if (*(uint *)(lVar19 + 0x18) <= uVar6) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= (uVar29 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2b) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar20 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//     uStack000000000000001c = *(uint *)(in_stack_00000058 + 200);
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar20 + 0x18) <= uVar33 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar21 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//     uStack0000000000000014 = *(uint *)(lVar20 + (ulong)(uVar33 >> 0x18) * 4 + 0x20);
		//     if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uStack000000000000004c >> 0x10 & 0xff;
		//     if (*(uint *)(lVar21 + 0x18) <= uVar7) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar20 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uVar29 >> 8 & 0xff;
		//     if (*(uint *)(lVar20 + 0x18) <= uVar8) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar22 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar22 + 0x18) <= (uVar24 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2c) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uVar33 = *(uint *)(lVar14 + (ulong)uVar2 * 4 + 0x20) ^
		//              *(uint *)(lVar13 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar15 + (ulong)uVar3 * 4 + 0x20) ^
		//              *(uint *)(lVar27 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xc0);
		//     if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar32 + 0x18) <= uVar33 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uVar2 = *(uint *)(lVar31 + (ulong)uVar4 * 4 + 0x20) ^
		//             *(uint *)(lVar30 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//             *(uint *)(lVar26 + (ulong)uVar5 * 4 + 0x20) ^
		//             *(uint *)(lVar16 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20) ^
		//             *(uint *)(in_stack_00000058 + 0xc4);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar2 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uVar4 = uStack0000000000000024 ^ *(uint *)(lVar17 + (ulong)(uVar24 >> 0x18) * 4 + 0x20) ^
		//             *(uint *)(lVar19 + (ulong)uVar6 * 4 + 0x20) ^
		//             *(uint *)(lVar18 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^ uStack000000000000001c;
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar29 = uVar4 >> 8 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar29) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     uVar24 = *(uint *)(lVar21 + (ulong)uVar7 * 4 + 0x20) ^ uStack0000000000000014 ^
		//              *(uint *)(lVar20 + (ulong)uVar8 * 4 + 0x20) ^
		//              *(uint *)(lVar22 + (ulong)(uVar24 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xcc);
		//     lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar15 + 0x18) <= (uVar24 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2d) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar27 + 0x18) <= uVar2 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar4 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar30 + 0x18) <= uVar5) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar24 >> 8 & 0xff;
		//     if (*(uint *)(lVar31 + 0x18) <= uVar6) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar26 + 0x18) <= (uVar33 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2e) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar16 + 0x18) <= uVar4 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uStack0000000000000024 = *(uint *)(lVar16 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar24 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uVar33 >> 8 & 0xff;
		//     if (*(uint *)(lVar16 + 0x18) <= uVar8) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     uStack000000000000001c = *(uint *)(lVar16 + (ulong)uVar8 * 4 + 0x20);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= (uVar2 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2f) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xd8);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar16 + 0x18) <= uVar24 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uVar33 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar9 = uVar2 >> 8 & 0xff;
		//     if (*(uint *)(lVar20 + 0x18) <= uVar9) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar21 + 0x18) <= (uVar4 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x30) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     uStack000000000000004c =
		//          *(uint *)(lVar13 + (ulong)uVar3 * 4 + 0x20) ^
		//          *(uint *)(lVar32 + (ulong)(uVar33 >> 0x18) * 4 + 0x20) ^
		//          *(uint *)(lVar14 + (ulong)uVar29 * 4 + 0x20) ^
		//          *(uint *)(lVar15 + (ulong)(uVar24 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xd0)
		//     ;
		//     piVar1 = (int *)(_uStack0000000000000050 + 100);
		//     uVar29 = *(uint *)(lVar30 + (ulong)uVar5 * 4 + 0x20) ^
		//              *(uint *)(lVar27 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar31 + (ulong)uVar6 * 4 + 0x20) ^
		//              *(uint *)(lVar26 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xd4);
		//     uStack0000000000000050 =
		//          *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20) ^ uStack0000000000000024 ^
		//          uStack000000000000001c ^ *(uint *)(lVar18 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//          uStack0000000000000014;
		//     uVar33 = *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//              *(uint *)(lVar16 + (ulong)(uVar24 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar20 + (ulong)uVar9 * 4 + 0x20) ^
		//              *(uint *)(lVar21 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xdc);
		//     if (*piVar1 < 0xd) {
		//       lVar13 = 0x30;
		//     }
		//     else {
		//       lVar13 = *(long *)PTR_DAT_0143e410;
		//       if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar13 = *(long *)puVar11;
		//       }
		//       lVar13 = *(long *)(*(long *)(lVar13 + 0xb8) + 0x18);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar13 + 0x18) <= uStack000000000000004c >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar24 = uVar29 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar24) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar2) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar27 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar27 + 0x18) <= (uVar33 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x31) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//       if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar30 + 0x18) <= uVar29 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar31 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//       if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar31 + 0x18) <= uVar3) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar26 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//       if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uVar33 >> 8 & 0xff;
		//       if (*(uint *)(lVar26 + 0x18) <= uVar4) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x32) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar33 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar5) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uStack000000000000004c >> 8 & 0xff;
		//       if (*(uint *)(lVar19 + 0x18) <= uVar6) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar20 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar20 + 0x18) <= (uVar29 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x33) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar21 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//       uStack0000000000000024 = *(uint *)(in_stack_00000058 + 0xe8);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar21 + 0x18) <= uVar33 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//       uStack000000000000001c = *(uint *)(lVar21 + (ulong)(uVar33 >> 0x18) * 4 + 0x20);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uStack000000000000004c >> 0x10 & 0xff;
		//       if (*(uint *)(lVar22 + 0x18) <= uVar7) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar21 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar29 >> 8 & 0xff;
		//       if (*(uint *)(lVar21 + 0x18) <= uVar8) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//       if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar32 + 0x18) <= (uStack0000000000000050 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x34) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uVar24 = *(uint *)(lVar14 + (ulong)uVar24 * 4 + 0x20) ^
		//                *(uint *)(lVar13 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar15 + (ulong)uVar2 * 4 + 0x20) ^
		//                *(uint *)(lVar27 + (ulong)(uVar33 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xe0);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar28 + 0x18) <= uVar24 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uVar33 = *(uint *)(lVar31 + (ulong)uVar3 * 4 + 0x20) ^
		//                *(uint *)(lVar30 + (ulong)(uVar29 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar26 + (ulong)uVar4 * 4 + 0x20) ^
		//                *(uint *)(lVar16 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xe4);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uVar33 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uVar3 = *(uint *)(lVar18 + (ulong)uVar5 * 4 + 0x20) ^
		//               *(uint *)(lVar17 + (ulong)(uStack0000000000000050 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar19 + (ulong)uVar6 * 4 + 0x20) ^
		//               *(uint *)(lVar20 + (ulong)(uVar29 & 0xff) * 4 + 0x20) ^ uStack0000000000000024;
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar29 = uVar3 >> 8 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar29) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uVar4 = *(uint *)(lVar22 + (ulong)uVar7 * 4 + 0x20) ^ uStack000000000000001c ^
		//               *(uint *)(lVar21 + (ulong)uVar8 * 4 + 0x20) ^
		//               *(uint *)(lVar32 + (ulong)(uStack0000000000000050 & 0xff) * 4 + 0x20) ^
		//               *(uint *)(in_stack_00000058 + 0xec);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar15 + 0x18) <= (uVar4 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x35) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar27 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar27 + 0x18) <= uVar33 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar3 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar30 + 0x18) <= uVar5) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar31 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar31 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar4 >> 8 & 0xff;
		//       if (*(uint *)(lVar31 + 0x18) <= uVar6) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar26 + 0x18) <= (uVar24 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x36) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= uVar3 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar4 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar24 >> 8 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uStack0000000000000024 = *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar19 + 0x18) <= (uVar33 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       uStack000000000000001c = *(uint *)(lVar19 + (ulong)(uVar33 & 0xff) * 4 + 0x20);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x37) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar18 + 0x18) <= uVar4 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar24 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = uVar33 >> 8 & 0xff;
		//       if (*(uint *)(lVar20 + 0x18) <= uVar9) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar21 + 0x18) <= (uVar3 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       uStack000000000000004c =
		//            *(uint *)(lVar13 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar28 + (ulong)(uVar24 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)uVar29 * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xf0);
		//       uVar29 = *(uint *)(lVar30 + (ulong)uVar5 * 4 + 0x20) ^
		//                *(uint *)(lVar27 + (ulong)(uVar33 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar31 + (ulong)uVar6 * 4 + 0x20) ^
		//                *(uint *)(lVar26 + (ulong)(uVar24 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xf4);
		//       uStack0000000000000050 =
		//            *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^ uStack0000000000000024 ^
		//            uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0xf8);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x38) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar13 = 0x38;
		//       uVar33 = *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//                *(uint *)(lVar18 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar20 + (ulong)uVar9 * 4 + 0x20) ^
		//                *(uint *)(lVar21 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xfc);
		//     }
		//   }
		//   puVar10 = PTR_DAT_0143e410;
		//   lVar14 = *(long *)PTR_DAT_0143e410;
		//   if (((*(byte *)(lVar14 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar14 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar14 = *(long *)puVar10;
		//   }
		//   lVar14 = *(long *)(*(long *)(lVar14 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= uStack000000000000004c >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar24 = (uint)lVar13;
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar24) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = in_stack_00000058 + lVar13 * 4;
		//   puVar23 = (undefined4 *)(lVar13 + 0x20);
		//   if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(in_stack_00000008 + 0x18) == 0) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x20) =
		//        *(byte *)(lVar14 + (ulong)(uStack000000000000004c >> 0x18) + 0x20) ^
		//        (byte)((uint)*puVar23 >> 0x18);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar29 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar24) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x21) =
		//        (byte)*(undefined2 *)(lVar13 + 0x22) ^ *(byte *)(lVar14 + (ulong)uVar2 + 0x20);
		//   lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar24) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 3) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x22) =
		//        *(byte *)(lVar13 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*puVar23 >> 8);
		//   lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= (uVar33 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar24) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 4) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x23) =
		//        (byte)*puVar23 ^ *(byte *)(lVar13 + (ulong)(uVar33 & 0xff) + 0x20);
		//   uVar2 = uVar24 | 1;
		//   lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= uVar29 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = in_stack_00000058 + (ulong)uVar2 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x24) =
		//        *(byte *)(lVar14 + 0x23) ^ *(byte *)(lVar13 + (ulong)(uVar29 >> 0x18) + 0x20);
		//   lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x25) =
		//        (byte)*(undefined2 *)(lVar14 + 0x22) ^ *(byte *)(lVar13 + (ulong)uVar3 + 0x20);
		//   lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar33 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x26) =
		//        *(byte *)(lVar13 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar14 + 0x20) >> 8);
		//   lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x27) =
		//        (byte)*(undefined4 *)(lVar14 + 0x20) ^
		//        *(byte *)(lVar13 + (ulong)(uStack000000000000004c & 0xff) + 0x20);
		//   uVar2 = uVar2 + 1;
		//   lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = in_stack_00000058 + (ulong)uVar2 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 9) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x28) =
		//        *(byte *)(lVar14 + 0x23) ^ *(byte *)(lVar13 + (ulong)(uStack0000000000000050 >> 0x18) + 0x20)
		//   ;
		//   lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar33 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 10) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x29) =
		//        (byte)*(undefined2 *)(lVar14 + 0x22) ^ *(byte *)(lVar13 + (ulong)uVar3 + 0x20);
		//   lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uStack000000000000004c >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xb) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2a) =
		//        *(byte *)(lVar13 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar14 + 0x20) >> 8);
		//   lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= (uVar29 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xc) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2b) =
		//        (byte)*(undefined4 *)(lVar14 + 0x20) ^ *(byte *)(lVar13 + (ulong)(uVar29 & 0xff) + 0x20);
		//   uVar24 = uVar24 | 3;
		//   lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= uVar33 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar24) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = in_stack_00000058 + (ulong)uVar24 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xd) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2c) =
		//        *(byte *)(lVar14 + 0x23) ^ *(byte *)(lVar13 + (ulong)(uVar33 >> 0x18) + 0x20);
		//   lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar33 = uStack000000000000004c >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar33) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar24) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xe) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2d) =
		//        (byte)*(undefined2 *)(lVar14 + 0x22) ^ *(byte *)(lVar13 + (ulong)uVar33 + 0x20);
		//   lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar29 = uVar29 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar29) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar24) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xf) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2e) =
		//        *(byte *)(lVar13 + (ulong)uVar29 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar14 + 0x20) >> 8);
		//   lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uStack0000000000000050 & 0xff) < *(uint *)(lVar13 + 0x18)) {
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar24) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (0xf < *(uint *)(in_stack_00000008 + 0x18)) {
		//       *(byte *)(in_stack_00000008 + 0x2f) =
		//            (byte)*(undefined4 *)(lVar14 + 0x20) ^
		//            *(byte *)(lVar13 + (ulong)(uStack0000000000000050 & 0xff) + 0x20);
		//       return;
		//     }
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar12,0,0);
		// }
	}

	// RVA: 0x758C5C
	internal void <OnEndpointLost>b__0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient.OnGameThreadDiscoveryListener.<>c__DisplayClass3_0$$<OnEndpointLost>b__0 @ 0x758C5C
		// // internal void <OnEndpointLost>b__0() { }
		//
		// void FUN_00758c5c(long param_1)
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
		//   undefined4 *puVar26;
		//   long unaff_x20;
		//   uint unaff_w21;
		//   uint uVar27;
		//   long lVar28;
		//   long *unaff_x23;
		//   long lVar29;
		//   uint unaff_w24;
		//   long lVar30;
		//   uint unaff_w25;
		//   uint uVar31;
		//   long lVar32;
		//   uint unaff_w26;
		//   long lVar33;
		//   uint unaff_w27;
		//   uint uVar34;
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
		//   uint uStack0000000000000038;
		//   uint uStack000000000000003c;
		//   uint uStack0000000000000040;
		//   uint uStack0000000000000044;
		//   uint uStack0000000000000048;
		//   uint uStack000000000000004c;
		//   uint uStack0000000000000050;
		//   long in_stack_00000058;
		//
		//   puVar11 = PTR_DAT_0143e410;
		//   lVar14 = *(long *)(param_1 + 0x28);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar31 = unaff_w24 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar31) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar29 + 0x18) <= (unaff_w26 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 0x18) < 0x20) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000044 =
		//        unaff_w25 ^ uStack000000000000004c ^ uStack0000000000000048 ^ unaff_w27 ^
		//        uStack0000000000000044;
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar32 + 0x18) <= uStack0000000000000044 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000034 =
		//        uStack000000000000003c ^ uStack0000000000000040 ^ uStack0000000000000038 ^
		//        uStack0000000000000030 ^ uStack0000000000000034;
		//   if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar27 = uStack0000000000000034 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar33 + 0x18) <= uVar27) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack0000000000000020 =
		//        uStack0000000000000028 ^ uStack000000000000002c ^ uStack0000000000000024 ^
		//        in_stack_00000018._4_4_ ^ uStack0000000000000020;
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar34 = uStack0000000000000020 >> 8 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar34) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar31 = unaff_w21 ^ unaff_w28 ^ *(uint *)(lVar14 + (ulong)uVar31 * 4 + 0x20) ^
		//            *(uint *)(lVar29 + (ulong)(unaff_w26 & 0xff) * 4 + 0x20) ^ *(uint *)(unaff_x20 + 0x9c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar31 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x21) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar29 + 0x18) <= uStack0000000000000034 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uStack0000000000000020 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar31 >> 8 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= (uStack0000000000000044 & 0xff)) {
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
		//   uVar4 = uVar31 >> 0x10 & 0xff;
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
		//   uVar5 = uStack0000000000000044 >> 8 & 0xff;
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
		//   if (*(uint *)(lVar22 + 0x18) <= uVar31 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000014 = *(uint *)(lVar22 + (ulong)(uVar31 >> 0x18) * 4 + 0x20);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uStack0000000000000044 >> 0x10 & 0xff;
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
		//   uVar31 = *(uint *)(lVar33 + (ulong)uVar27 * 4 + 0x20) ^
		//            *(uint *)(lVar32 + (ulong)(uStack0000000000000044 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar28 + (ulong)uVar34 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa0);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= uVar31 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar27 = *(uint *)(lVar15 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar29 + (ulong)(uStack0000000000000034 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uStack0000000000000044 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa4);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar34 = uVar27 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar34) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar2 = *(uint *)(lVar19 + (ulong)uVar4 * 4 + 0x20) ^
		//           *(uint *)(lVar18 + (ulong)(uStack0000000000000020 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar20 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar21 + (ulong)(uStack0000000000000034 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0xa8);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar29 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uVar4 = *(uint *)(lVar23 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000014 ^
		//           *(uint *)(lVar22 + (ulong)uVar7 * 4 + 0x20) ^
		//           *(uint *)(lVar24 + (ulong)(uStack0000000000000020 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0xac);
		//   if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar33 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x25) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= uVar27 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar2 >> 0x10 & 0xff;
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
		//   if (*(uint *)(lVar18 + 0x18) <= uVar2 >> 0x18) {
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
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar27 & 0xff)) {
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
		//   uVar10 = uVar27 >> 8 & 0xff;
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
		//   if (*(uint *)(lVar25 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x28) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uStack000000000000004c =
		//        *(uint *)(lVar32 + (ulong)uVar34 * 4 + 0x20) ^
		//        *(uint *)(lVar14 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^
		//        *(uint *)(lVar29 + (ulong)uVar3 * 4 + 0x20) ^
		//        *(uint *)(lVar33 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xb0);
		//   uVar31 = *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar28 + (ulong)(uVar27 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xb4);
		//   uVar27 = *(uint *)(lVar19 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^ uStack0000000000000014;
		//   uVar34 = *(uint *)(lVar23 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)uVar10 * 4 + 0x20) ^
		//            *(uint *)(lVar25 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xbc);
		//   if (*(int *)(_uStack0000000000000050 + 100) < 0xb) {
		//     lVar14 = 0x28;
		//     uStack0000000000000050 = uVar27;
		//   }
		//   else {
		//     lVar14 = *(long *)PTR_DAT_0143e410;
		//     if (((*(byte *)(lVar14 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar14 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar14 = *(long *)puVar11;
		//     }
		//     puVar12 = PTR_DAT_0143e410;
		//     lVar14 = *(long *)(*(long *)(lVar14 + 0xb8) + 0x18);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar14 + 0x18) <= uStack000000000000004c >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar29 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar31 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar29 + 0x18) <= uVar2) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//     if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar27 >> 8 & 0xff;
		//     if (*(uint *)(lVar32 + 0x18) <= uVar3) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar33 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//     if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar33 + 0x18) <= (uVar34 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x29) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar28 + 0x18) <= uVar31 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar27 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar15 + 0x18) <= uVar4) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar34 >> 8 & 0xff;
		//     if (*(uint *)(lVar16 + 0x18) <= uVar5) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar17 + 0x18) <= (uStack000000000000004c & 0xff)) {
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
		//     if (*(uint *)(lVar18 + 0x18) <= uVar27 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar34 >> 0x10 & 0xff;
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
		//     uVar7 = uStack000000000000004c >> 8 & 0xff;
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
		//     if (*(uint *)(lVar22 + 0x18) <= uVar34 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar23 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     uStack0000000000000014 = *(uint *)(lVar22 + (ulong)(uVar34 >> 0x18) * 4 + 0x20);
		//     if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uStack000000000000004c >> 0x10 & 0xff;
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
		//     if (*(uint *)(lVar24 + 0x18) <= (uVar27 & 0xff)) {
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
		//     uVar34 = *(uint *)(lVar29 + (ulong)uVar2 * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar32 + (ulong)uVar3 * 4 + 0x20) ^
		//              *(uint *)(lVar33 + (ulong)(uVar34 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xc0);
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar25 + 0x18) <= uVar34 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uVar2 = *(uint *)(lVar15 + (ulong)uVar4 * 4 + 0x20) ^
		//             *(uint *)(lVar28 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^
		//             *(uint *)(lVar16 + (ulong)uVar5 * 4 + 0x20) ^
		//             *(uint *)(lVar17 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20) ^
		//             *(uint *)(in_stack_00000058 + 0xc4);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar2 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar3) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uVar4 = *(uint *)(lVar19 + (ulong)uVar6 * 4 + 0x20) ^
		//             *(uint *)(lVar18 + (ulong)(uVar27 >> 0x18) * 4 + 0x20) ^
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
		//     uVar27 = *(uint *)(lVar23 + (ulong)uVar8 * 4 + 0x20) ^ uStack0000000000000014 ^
		//              *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//              *(uint *)(lVar24 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xcc);
		//     lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar32 + 0x18) <= (uVar27 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2d) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar33 + 0x18) <= uVar2 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar4 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar28 + 0x18) <= uVar5) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar27 >> 8 & 0xff;
		//     if (*(uint *)(lVar15 + 0x18) <= uVar6) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar16 + 0x18) <= (uVar34 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2e) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar17 + 0x18) <= uVar4 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar27 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uVar34 >> 8 & 0xff;
		//     if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar20 + 0x18) <= (uVar2 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2f) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xd8);
		//     if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar21 + 0x18) <= uVar27 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar9 = uVar34 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar22 + 0x18) <= uVar9) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = uVar2 >> 8 & 0xff;
		//     if (*(uint *)(lVar23 + 0x18) <= uVar10) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar24 + 0x18) <= (uVar4 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x30) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     uStack000000000000004c =
		//          *(uint *)(lVar14 + (ulong)uVar3 * 4 + 0x20) ^
		//          *(uint *)(lVar25 + (ulong)(uVar34 >> 0x18) * 4 + 0x20) ^
		//          *(uint *)(lVar29 + (ulong)uVar31 * 4 + 0x20) ^
		//          *(uint *)(lVar32 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xd0)
		//     ;
		//     piVar1 = (int *)(_uStack0000000000000050 + 100);
		//     uVar31 = *(uint *)(lVar28 + (ulong)uVar5 * 4 + 0x20) ^
		//              *(uint *)(lVar33 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20) ^
		//              *(uint *)(lVar16 + (ulong)(uVar34 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xd4);
		//     uStack0000000000000050 =
		//          *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//          *(uint *)(lVar17 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//          *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//          *(uint *)(lVar20 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ uStack0000000000000014;
		//     uVar34 = *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//              *(uint *)(lVar21 + (ulong)(uVar27 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar23 + (ulong)uVar10 * 4 + 0x20) ^
		//              *(uint *)(lVar24 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xdc);
		//     if (*piVar1 < 0xd) {
		//       lVar14 = 0x30;
		//     }
		//     else {
		//       lVar14 = *(long *)PTR_DAT_0143e410;
		//       if (((*(byte *)(lVar14 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar14 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar14 = *(long *)puVar12;
		//       }
		//       lVar14 = *(long *)(*(long *)(lVar14 + 0xb8) + 0x18);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= uStack000000000000004c >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar29 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//       if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar27 = uVar31 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar29 + 0x18) <= uVar27) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar32 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//       if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//       if (*(uint *)(lVar32 + 0x18) <= uVar2) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar33 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//       if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar33 + 0x18) <= (uVar34 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x31) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x18);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar28 + 0x18) <= uVar31 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar3) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uVar34 >> 8 & 0xff;
		//       if (*(uint *)(lVar16 + 0x18) <= uVar4) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= (uStack000000000000004c & 0xff)) {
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
		//       lVar19 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar34 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar19 + 0x18) <= uVar5) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar20 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uStack000000000000004c >> 8 & 0xff;
		//       if (*(uint *)(lVar20 + 0x18) <= uVar6) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar21 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar21 + 0x18) <= (uVar31 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x33) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x18);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar22 + 0x18) <= uVar34 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uStack000000000000004c >> 0x10 & 0xff;
		//       if (*(uint *)(lVar23 + 0x18) <= uVar7) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar31 >> 8 & 0xff;
		//       if (*(uint *)(lVar24 + 0x18) <= uVar8) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar25 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//       if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar25 + 0x18) <= (uStack0000000000000050 & 0xff)) {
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
		//       uVar27 = *(uint *)(lVar29 + (ulong)uVar27 * 4 + 0x20) ^
		//                *(uint *)(lVar14 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar32 + (ulong)uVar2 * 4 + 0x20) ^
		//                *(uint *)(lVar33 + (ulong)(uVar34 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xe0);
		//       if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar30 + 0x18) <= uVar27 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uVar2 = *(uint *)(lVar15 + (ulong)uVar3 * 4 + 0x20) ^
		//               *(uint *)(lVar28 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar16 + (ulong)uVar4 * 4 + 0x20) ^
		//               *(uint *)(lVar17 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20) ^
		//               *(uint *)(in_stack_00000058 + 0xe4);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar2 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar3) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uVar4 = *(uint *)(lVar19 + (ulong)uVar5 * 4 + 0x20) ^
		//               *(uint *)(lVar18 + (ulong)(uStack0000000000000050 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar20 + (ulong)uVar6 * 4 + 0x20) ^
		//               *(uint *)(lVar21 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
		//               *(uint *)(in_stack_00000058 + 0xe8);
		//       if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar31 = uVar4 >> 8 & 0xff;
		//       if (*(uint *)(lVar29 + 0x18) <= uVar31) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uVar34 = *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20) ^
		//                *(uint *)(lVar22 + (ulong)(uVar34 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar24 + (ulong)uVar8 * 4 + 0x20) ^
		//                *(uint *)(lVar25 + (ulong)(uStack0000000000000050 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xec);
		//       if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar32 + 0x18) <= (uVar34 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x35) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar33 + 0x18) <= uVar2 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar4 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar28 + 0x18) <= uVar5) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar34 >> 8 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar6) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= (uVar27 & 0xff)) {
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
		//       if (*(uint *)(lVar17 + 0x18) <= uVar4 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar34 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar27 >> 8 & 0xff;
		//       if (*(uint *)(lVar19 + 0x18) <= uVar8) {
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
		//       if (*(uint *)(lVar21 + 0x18) <= uVar34 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = uVar27 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar22 + 0x18) <= uVar9) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar10 = uVar2 >> 8 & 0xff;
		//       if (*(uint *)(lVar23 + 0x18) <= uVar10) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar24 + 0x18) <= (uVar4 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       uStack000000000000004c =
		//            *(uint *)(lVar14 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar30 + (ulong)(uVar27 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar29 + (ulong)uVar31 * 4 + 0x20) ^
		//            *(uint *)(lVar32 + (ulong)(uVar34 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xf0);
		//       uVar31 = *(uint *)(lVar28 + (ulong)uVar5 * 4 + 0x20) ^
		//                *(uint *)(lVar33 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20) ^
		//                *(uint *)(lVar16 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xf4);
		//       uStack0000000000000050 =
		//            *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xf8);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x38) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar14 = 0x38;
		//       uVar34 = *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//                *(uint *)(lVar21 + (ulong)(uVar34 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar23 + (ulong)uVar10 * 4 + 0x20) ^
		//                *(uint *)(lVar24 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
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
		//   uVar27 = (uint)lVar14;
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar27) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar14 = in_stack_00000058 + lVar14 * 4;
		//   puVar26 = (undefined4 *)(lVar14 + 0x20);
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
		//        (byte)((uint)*puVar26 >> 0x18);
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
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar27) {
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
		//        (byte)*(undefined2 *)(lVar14 + 0x22) ^ *(byte *)(lVar29 + (ulong)uVar2 + 0x20);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar27) {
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
		//        *(byte *)(lVar14 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*puVar26 >> 8);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar34 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar27) {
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
		//        (byte)*puVar26 ^ *(byte *)(lVar14 + (ulong)(uVar34 & 0xff) + 0x20);
		//   uVar2 = uVar27 | 1;
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= uVar31 >> 0x18) {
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
		//        *(byte *)(lVar29 + 0x23) ^ *(byte *)(lVar14 + (ulong)(uVar31 >> 0x18) + 0x20);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar3) {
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
		//        (byte)*(undefined2 *)(lVar29 + 0x22) ^ *(byte *)(lVar14 + (ulong)uVar3 + 0x20);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar34 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar3) {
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
		//        *(byte *)(lVar14 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar29 + 0x20) >> 8);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uStack000000000000004c & 0xff)) {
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
		//        *(byte *)(lVar14 + (ulong)(uStack000000000000004c & 0xff) + 0x20);
		//   uVar2 = uVar2 + 1;
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= uStack0000000000000050 >> 0x18) {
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
		//        *(byte *)(lVar29 + 0x23) ^ *(byte *)(lVar14 + (ulong)(uStack0000000000000050 >> 0x18) + 0x20)
		//   ;
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar34 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar3) {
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
		//        (byte)*(undefined2 *)(lVar29 + 0x22) ^ *(byte *)(lVar14 + (ulong)uVar3 + 0x20);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uStack000000000000004c >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar3) {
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
		//        *(byte *)(lVar14 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar29 + 0x20) >> 8);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar31 & 0xff)) {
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
		//        (byte)*(undefined4 *)(lVar29 + 0x20) ^ *(byte *)(lVar14 + (ulong)(uVar31 & 0xff) + 0x20);
		//   uVar27 = uVar27 | 3;
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= uVar34 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar27) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = in_stack_00000058 + (ulong)uVar27 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xd) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2c) =
		//        *(byte *)(lVar29 + 0x23) ^ *(byte *)(lVar14 + (ulong)(uVar34 >> 0x18) + 0x20);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar34 = uStack000000000000004c >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar34) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar27) {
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
		//        (byte)*(undefined2 *)(lVar29 + 0x22) ^ *(byte *)(lVar14 + (ulong)uVar34 + 0x20);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar31 = uVar31 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar31) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar27) {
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
		//        *(byte *)(lVar14 + (ulong)uVar31 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar29 + 0x20) >> 8);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uStack0000000000000050 & 0xff) < *(uint *)(lVar14 + 0x18)) {
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar27) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (0xf < *(uint *)(in_stack_00000008 + 0x18)) {
		//       *(byte *)(in_stack_00000008 + 0x2f) =
		//            (byte)*(undefined4 *)(lVar29 + 0x20) ^
		//            *(byte *)(lVar14 + (ulong)(uStack0000000000000050 & 0xff) + 0x20);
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
}
