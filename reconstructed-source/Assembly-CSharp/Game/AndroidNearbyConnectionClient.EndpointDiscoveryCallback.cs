// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4045 | Namespace: (global) | Type: AndroidNearbyConnectionClient.EndpointDiscoveryCallback
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

private class AndroidNearbyConnectionClient.EndpointDiscoveryCallback : AndroidJavaProxy
{
	// Fields
	private IDiscoveryListener mListener; // 0x20

	// Methods

	// RVA: 0x756A38
	public void .ctor(IDiscoveryListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient.EndpointDiscoveryCallback$$.ctor @ 0x756A38
		// // public void .ctor(IDiscoveryListener listener) { }
		//
		// void FUN_00756a38(long param_1)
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
		//   undefined4 *puVar22;
		//   long unaff_x20;
		//   uint uVar23;
		//   long unaff_x21;
		//   ulong uVar24;
		//   uint unaff_w22;
		//   long *unaff_x23;
		//   long lVar25;
		//   long lVar26;
		//   uint unaff_w24;
		//   uint unaff_w25;
		//   uint uVar27;
		//   long lVar28;
		//   long lVar29;
		//   ulong unaff_x26;
		//   long lVar30;
		//   uint unaff_w27;
		//   uint uVar31;
		//   uint unaff_w28;
		//   long in_stack_00000008;
		//   uint uStack0000000000000014;
		//   uint uStack000000000000001c;
		//   uint uStack0000000000000024;
		//   uint uStack000000000000002c;
		//   uint uStack0000000000000034;
		//   undefined8 in_stack_00000038;
		//   uint uStack0000000000000040;
		//   uint uStack0000000000000044;
		//   uint uStack0000000000000048;
		//   uint uStack000000000000004c;
		//   uint uStack0000000000000050;
		//   long in_stack_00000058;
		//
		//   puVar10 = PTR_DAT_0143e410;
		//   lVar13 = *(long *)(*(long *)(param_1 + 0xb8) + 0x30);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= (unaff_w22 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 0x18) < 6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(unaff_x20 + 0x34);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar24 = unaff_x26 >> 0x18 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= (uint)uVar24) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar14 + uVar24 * 4 + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar27 = unaff_w28 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar27) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar31 = unaff_w22 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar31) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar14 + (ulong)uVar31 * 4 + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (unaff_w25 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar16 + (ulong)(unaff_w25 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(unaff_x20 + 0x18) < 7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= unaff_w28 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar31 = unaff_w22 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar31) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar23 = unaff_w25 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar23) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = (uint)unaff_x26 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 0x18) < 8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000048 =
		//        unaff_w24 ^ uStack000000000000004c ^ unaff_w27 ^ uStack0000000000000044 ^
		//        uStack0000000000000048;
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= uStack0000000000000048 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar3 = in_stack_00000038._4_4_ ^ uStack0000000000000040 ^
		//           *(uint *)(unaff_x19 + unaff_x21 * 4 + 0x20) ^
		//           *(uint *)(lVar13 + (ulong)(unaff_w22 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar4) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar27 = *(uint *)(lVar15 + (ulong)uVar27 * 4 + 0x20) ^ uStack000000000000002c ^
		//            uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(unaff_x20 + 0x38);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar27 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar31 = *(uint *)(lVar16 + (ulong)uVar31 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(unaff_w28 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar23 * 4 + 0x20) ^
		//            *(uint *)(lVar25 + (ulong)uVar2 * 4 + 0x20) ^ *(uint *)(unaff_x20 + 0x3c);
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar31 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 9) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar3 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar23 = uVar27 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar23) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar31 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar25 + 0x18) <= (uStack0000000000000048 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 10) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x44);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= uVar27 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar18 + (ulong)(uVar27 >> 0x18) * 4 + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar31 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uStack0000000000000048 >> 8 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar20 + (ulong)(uVar3 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xb) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= uVar31 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uStack0000000000000048 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar26 + 0x18) <= (uVar27 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xc) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar4 = *(uint *)(lVar30 + (ulong)uVar4 * 4 + 0x20) ^
		//           *(uint *)(lVar28 + (ulong)(uStack0000000000000048 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar13 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x40);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar29 + 0x18) <= uVar4 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar23 = *(uint *)(lVar16 + (ulong)uVar23 * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar25 + (ulong)(uStack0000000000000048 & 0xff) * 4 + 0x20) ^
		//            uStack0000000000000034;
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar23 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar3 = *(uint *)(lVar19 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x48);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar27 = *(uint *)(lVar20 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar26 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x4c);
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar27 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xd) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= uVar23 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar31 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar31) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar27 >> 8 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xe) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x54);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar3 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar30 + (ulong)(uVar3 >> 0x18) * 4 + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar27 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar30 + (ulong)uVar8 * 4 + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar23 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar19 + (ulong)(uVar23 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0xf) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar27 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar23 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar9) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x10) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar2 = *(uint *)(lVar13 + (ulong)uVar2 * 4 + 0x20) ^
		//           *(uint *)(lVar29 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar15 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x50);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar26 + 0x18) <= uVar2 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar31 = *(uint *)(lVar17 + (ulong)uVar31 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar23 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar25 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar28 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar23 = uVar31 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar23) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar4 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x58);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar27 = *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar30 + (ulong)(uVar27 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x5c);
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar27 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x11) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= uVar31 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar3) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar27 >> 8 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x12) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 100);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar4 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar30 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar27 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar30 + (ulong)uVar8 * 4 + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar31 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar19 + (ulong)(uVar31 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x13) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar27 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar31 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar9) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x14) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar23 = *(uint *)(lVar13 + (ulong)uVar23 * 4 + 0x20) ^
		//            *(uint *)(lVar26 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x60);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar29 + 0x18) <= uVar23 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar31 = *(uint *)(lVar17 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar25 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar28 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar31 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar3 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x68);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar27 = *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar30 + (ulong)(uVar27 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x6c);
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar27 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x15) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= uVar31 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar4) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar27 >> 8 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar23 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x16) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x74);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar3 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar30 + (ulong)(uVar3 >> 0x18) * 4 + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar27 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar23 >> 8 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar30 + (ulong)uVar8 * 4 + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar31 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar19 + (ulong)(uVar31 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x17) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar27 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar23 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar31 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar9) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar2 = *(uint *)(lVar13 + (ulong)uVar2 * 4 + 0x20) ^
		//           *(uint *)(lVar29 + (ulong)(uVar23 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar15 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x70);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar26 + 0x18) <= uVar2 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar31 = *(uint *)(lVar17 + (ulong)uVar4 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar25 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar28 + (ulong)(uVar23 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar23 = uVar31 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar23) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar4 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x78);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar27 = *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar30 + (ulong)(uVar27 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x7c);
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar27 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x19) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= uVar31 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar3) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar27 >> 8 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1a) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x84);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar4 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar30 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar27 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar30 + (ulong)uVar8 * 4 + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar31 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar19 + (ulong)(uVar31 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1b) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar27 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar31 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar9) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1c) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar23 = *(uint *)(lVar13 + (ulong)uVar23 * 4 + 0x20) ^
		//            *(uint *)(lVar26 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x80);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar29 + 0x18) <= uVar23 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar31 = *(uint *)(lVar17 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar25 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar28 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar31 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar3 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x88);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar27 = *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar30 + (ulong)(uVar27 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x8c);
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar27 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1d) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= uVar31 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar4) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar27 >> 8 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar23 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1e) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x94);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar3 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar30 + (ulong)(uVar3 >> 0x18) * 4 + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar27 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar23 >> 8 & 0xff;
		//   if (*(uint *)(lVar30 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar30 + (ulong)uVar8 * 4 + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= (uVar31 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar19 + (ulong)(uVar31 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1f) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= uVar27 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar23 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar31 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar9) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar3 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x20) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar2 = *(uint *)(lVar13 + (ulong)uVar2 * 4 + 0x20) ^
		//           *(uint *)(lVar29 + (ulong)(uVar23 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar15 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x90);
		//   if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar26 + 0x18) <= uVar2 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar31 = *(uint *)(lVar17 + (ulong)uVar4 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar25 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar28 + (ulong)(uVar23 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar23 = uVar31 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar23) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar4 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x98);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uVar27 = *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar30 + (ulong)(uVar27 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x9c);
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= (uVar27 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x21) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= uVar31 >> 0x18) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar3) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar27 >> 8 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar6) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000034 = *(uint *)(lVar25 + (ulong)uVar6 * 4 + 0x20);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   uStack000000000000002c = *(uint *)(lVar28 + (ulong)(uVar2 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x22) {
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar25 != 0) {
		//     if (*(uint *)(lVar25 + 0x18) <= uVar4 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar27 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar28 + 0x18) <= uVar6) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uStack0000000000000024 = *(uint *)(lVar28 + (ulong)uVar6 * 4 + 0x20);
		//     if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar2 >> 8 & 0xff;
		//     if (*(uint *)(lVar30 + 0x18) <= uVar6) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar28 + 0x18) <= (uVar31 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x23) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uStack000000000000001c = *(uint *)(in_stack_00000058 + 0xa8);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= uVar27 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uStack0000000000000014 = *(uint *)(lVar18 + (ulong)(uVar27 >> 0x18) * 4 + 0x20);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar2 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar19 + 0x18) <= uVar7) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uVar31 >> 8 & 0xff;
		//     if (*(uint *)(lVar18 + 0x18) <= uVar8) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar20 + 0x18) <= (uVar4 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x24) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     uVar27 = *(uint *)(lVar13 + (ulong)uVar23 * 4 + 0x20) ^
		//              *(uint *)(lVar26 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^
		//              *(uint *)(lVar15 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xa0);
		//     lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= uVar27 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uVar23 = *(uint *)(lVar17 + (ulong)uVar3 * 4 + 0x20) ^
		//              *(uint *)(lVar16 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^ uStack0000000000000034 ^
		//              uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xa4);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar23 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uVar31 = uStack0000000000000024 ^ *(uint *)(lVar25 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar30 + (ulong)uVar6 * 4 + 0x20) ^
		//              *(uint *)(lVar28 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^ uStack000000000000001c;
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar31 >> 8 & 0xff;
		//     if (*(uint *)(lVar15 + 0x18) <= uVar3) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     uVar4 = *(uint *)(lVar19 + (ulong)uVar7 * 4 + 0x20) ^ uStack0000000000000014 ^
		//             *(uint *)(lVar18 + (ulong)uVar8 * 4 + 0x20) ^
		//             *(uint *)(lVar20 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//             *(uint *)(in_stack_00000058 + 0xac);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar16 + 0x18) <= (uVar4 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x25) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar17 + 0x18) <= uVar23 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar31 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar25 + 0x18) <= uVar5) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uStack0000000000000034 = *(uint *)(lVar25 + (ulong)uVar5 * 4 + 0x20);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar4 >> 8 & 0xff;
		//     if (*(uint *)(lVar28 + 0x18) <= uVar5) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar25 + 0x18) <= (uVar27 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     uStack000000000000002c = *(uint *)(lVar25 + (ulong)(uVar27 & 0xff) * 4 + 0x20);
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x26) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar25 + 0x18) <= uVar31 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uStack0000000000000024 = *(uint *)(lVar25 + (ulong)(uVar31 >> 0x18) * 4 + 0x20);
		//     if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar4 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar30 + 0x18) <= uVar6) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar27 >> 8 & 0xff;
		//     if (*(uint *)(lVar25 + 0x18) <= uVar7) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     uStack000000000000001c = *(uint *)(lVar25 + (ulong)uVar7 * 4 + 0x20);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= (uVar23 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x27) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xb8);
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar25 + 0x18) <= uVar4 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar27 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar19 + 0x18) <= uVar7) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = uVar23 >> 8 & 0xff;
		//     if (*(uint *)(lVar20 + 0x18) <= uVar8) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar21 + 0x18) <= (uVar31 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x28) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     uStack000000000000004c =
		//          *(uint *)(lVar14 + (ulong)uVar2 * 4 + 0x20) ^
		//          *(uint *)(lVar13 + (ulong)(uVar27 >> 0x18) * 4 + 0x20) ^
		//          *(uint *)(lVar15 + (ulong)uVar3 * 4 + 0x20) ^
		//          *(uint *)(lVar16 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xb0);
		//     uVar27 = uStack0000000000000034 ^ *(uint *)(lVar17 + (ulong)(uVar23 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar28 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000002c ^
		//              *(uint *)(in_stack_00000058 + 0xb4);
		//     uVar23 = *(uint *)(lVar30 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000024 ^
		//              uStack000000000000001c ^ *(uint *)(lVar18 + (ulong)(uVar23 & 0xff) * 4 + 0x20) ^
		//              uStack0000000000000014;
		//     uVar31 = *(uint *)(lVar19 + (ulong)uVar7 * 4 + 0x20) ^
		//              *(uint *)(lVar25 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar20 + (ulong)uVar8 * 4 + 0x20) ^
		//              *(uint *)(lVar21 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xbc);
		//     if (*(int *)(_uStack0000000000000050 + 100) < 0xb) {
		//       lVar13 = 0x28;
		//       uStack0000000000000050 = uVar23;
		//     }
		//     else {
		//       lVar13 = *(long *)PTR_DAT_0143e410;
		//       if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar13 = *(long *)puVar10;
		//       }
		//       puVar11 = PTR_DAT_0143e410;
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
		//       lVar14 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uVar27 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar23 >> 8 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar3) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= (uVar31 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x29) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= uVar27 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar25 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//       if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uVar23 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar25 + 0x18) <= uVar4) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar31 >> 8 & 0xff;
		//       if (*(uint *)(lVar28 + 0x18) <= uVar5) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar30 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//       uStack0000000000000034 = *(uint *)(lVar28 + (ulong)uVar5 * 4 + 0x20);
		//       if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar30 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       uStack000000000000002c = *(uint *)(lVar30 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20)
		//       ;
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2a) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar28 + 0x18) <= uVar23 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar30 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//       if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar31 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar30 + 0x18) <= uVar5) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//       uStack0000000000000024 = *(uint *)(lVar30 + (ulong)uVar5 * 4 + 0x20);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uStack000000000000004c >> 8 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar5) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar30 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//       if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar30 + 0x18) <= (uVar27 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2b) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x18);
		//       uStack000000000000001c = *(uint *)(in_stack_00000058 + 200);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar19 + 0x18) <= uVar31 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar20 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x20);
		//       uStack0000000000000014 = *(uint *)(lVar19 + (ulong)(uVar31 >> 0x18) * 4 + 0x20);
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uStack000000000000004c >> 0x10 & 0xff;
		//       if (*(uint *)(lVar20 + 0x18) <= uVar6) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x28);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar27 >> 8 & 0xff;
		//       if (*(uint *)(lVar19 + 0x18) <= uVar7) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar21 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 0x30);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar21 + 0x18) <= (uVar23 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2c) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uVar31 = *(uint *)(lVar14 + (ulong)uVar2 * 4 + 0x20) ^
		//                *(uint *)(lVar13 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar15 + (ulong)uVar3 * 4 + 0x20) ^
		//                *(uint *)(lVar16 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xc0);
		//       if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar26 + 0x18) <= uVar31 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uVar2 = *(uint *)(lVar25 + (ulong)uVar4 * 4 + 0x20) ^
		//               *(uint *)(lVar17 + (ulong)(uVar27 >> 0x18) * 4 + 0x20) ^ uStack0000000000000034 ^
		//               uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xc4);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar2 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uVar4 = uStack0000000000000024 ^ *(uint *)(lVar28 + (ulong)(uVar23 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar18 + (ulong)uVar5 * 4 + 0x20) ^
		//               *(uint *)(lVar30 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^ uStack000000000000001c;
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar27 = uVar4 >> 8 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar27) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       uVar23 = *(uint *)(lVar20 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000014 ^
		//                *(uint *)(lVar19 + (ulong)uVar7 * 4 + 0x20) ^
		//                *(uint *)(lVar21 + (ulong)(uVar23 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xcc);
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar15 + 0x18) <= (uVar23 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2d) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= uVar2 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar4 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar5) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uStack0000000000000034 = *(uint *)(lVar17 + (ulong)uVar5 * 4 + 0x20);
		//       if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar23 >> 8 & 0xff;
		//       if (*(uint *)(lVar25 + 0x18) <= uVar5) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= (uVar31 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       uStack000000000000002c = *(uint *)(lVar17 + (ulong)(uVar31 & 0xff) * 4 + 0x20);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2e) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= uVar4 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uStack0000000000000024 = *(uint *)(lVar17 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar23 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar28 + 0x18) <= uVar6) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar31 >> 8 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uStack000000000000001c = *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20);
		//       if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar30 + 0x18) <= (uVar2 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x2f) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xd8);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= uVar23 >> 0x18) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar31 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = uVar2 >> 8 & 0xff;
		//       if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar20 + 0x18) <= (uVar4 & 0xff)) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x30) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       uStack000000000000004c =
		//            *(uint *)(lVar13 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar26 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)uVar27 * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)(uVar23 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xd0);
		//       piVar1 = (int *)(_uStack0000000000000050 + 100);
		//       uVar27 = uStack0000000000000034 ^ *(uint *)(lVar16 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar25 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000002c ^
		//                *(uint *)(in_stack_00000058 + 0xd4);
		//       uStack0000000000000050 =
		//            *(uint *)(lVar28 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000024 ^
		//            uStack000000000000001c ^ *(uint *)(lVar30 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            uStack0000000000000014;
		//       uVar31 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//                *(uint *)(lVar17 + (ulong)(uVar23 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//                *(uint *)(lVar20 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xdc);
		//       if (*piVar1 < 0xd) {
		//         lVar13 = 0x30;
		//       }
		//       else {
		//         lVar13 = *(long *)PTR_DAT_0143e410;
		//         if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar13 = *(long *)puVar11;
		//         }
		//         lVar13 = *(long *)(*(long *)(lVar13 + 0xb8) + 0x18);
		//         if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar13 + 0x18) <= uStack000000000000004c >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//         if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar23 = uVar27 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar14 + 0x18) <= uVar23) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar15 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//         if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//         if (*(uint *)(lVar15 + 0x18) <= uVar2) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar16 + 0x18) <= (uVar31 & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x31) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar17 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar17 + 0x18) <= uVar27 >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar25 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//         if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar25 + 0x18) <= uVar3) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = uVar31 >> 8 & 0xff;
		//         if (*(uint *)(lVar28 + 0x18) <= uVar4) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//         if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar30 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         uStack0000000000000034 =
		//              *(uint *)(lVar30 + (ulong)(uStack000000000000004c & 0xff) * 4 + 0x20);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x32) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar30 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//         if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar30 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = uVar31 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar18 + 0x18) <= uVar5) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar19 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//         uStack000000000000002c = *(uint *)(lVar18 + (ulong)uVar5 * 4 + 0x20);
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = uStack000000000000004c >> 8 & 0xff;
		//         if (*(uint *)(lVar19 + 0x18) <= uVar5) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar18 + 0x18) <= (uVar27 & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x33) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar20 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//         uStack0000000000000024 = *(uint *)(in_stack_00000058 + 0xe8);
		//         if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar20 + 0x18) <= uVar31 >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar21 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//         uStack000000000000001c = *(uint *)(lVar20 + (ulong)(uVar31 >> 0x18) * 4 + 0x20);
		//         if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = uStack000000000000004c >> 0x10 & 0xff;
		//         if (*(uint *)(lVar21 + 0x18) <= uVar6) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar20 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//         if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = uVar27 >> 8 & 0xff;
		//         if (*(uint *)(lVar20 + 0x18) <= uVar7) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar26 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//         if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar26 + 0x18) <= (uStack0000000000000050 & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x34) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         uVar31 = *(uint *)(lVar14 + (ulong)uVar23 * 4 + 0x20) ^
		//                  *(uint *)(lVar13 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar15 + (ulong)uVar2 * 4 + 0x20) ^
		//                  *(uint *)(lVar16 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
		//                  *(uint *)(in_stack_00000058 + 0xe0);
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar29 + 0x18) <= uVar31 >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         uVar23 = *(uint *)(lVar25 + (ulong)uVar3 * 4 + 0x20) ^
		//                  *(uint *)(lVar17 + (ulong)(uVar27 >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar28 + (ulong)uVar4 * 4 + 0x20) ^ uStack0000000000000034 ^
		//                  *(uint *)(in_stack_00000058 + 0xe4);
		//         if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = uVar23 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         uVar3 = uStack000000000000002c ^
		//                 *(uint *)(lVar30 + (ulong)(uStack0000000000000050 >> 0x18) * 4 + 0x20) ^
		//                 *(uint *)(lVar19 + (ulong)uVar5 * 4 + 0x20) ^
		//                 *(uint *)(lVar18 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^ uStack0000000000000024;
		//         if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar27 = uVar3 >> 8 & 0xff;
		//         if (*(uint *)(lVar14 + 0x18) <= uVar27) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         uVar4 = *(uint *)(lVar21 + (ulong)uVar6 * 4 + 0x20) ^ uStack000000000000001c ^
		//                 *(uint *)(lVar20 + (ulong)uVar7 * 4 + 0x20) ^
		//                 *(uint *)(lVar26 + (ulong)(uStack0000000000000050 & 0xff) * 4 + 0x20) ^
		//                 *(uint *)(in_stack_00000058 + 0xec);
		//         if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar15 + 0x18) <= (uVar4 & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x35) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar16 + 0x18) <= uVar23 >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = uVar3 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar17 + 0x18) <= uVar5) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = uVar4 >> 8 & 0xff;
		//         if (*(uint *)(lVar25 + 0x18) <= uVar6) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         uStack0000000000000034 = *(uint *)(lVar25 + (ulong)uVar6 * 4 + 0x20);
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar28 + 0x18) <= (uVar31 & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         uStack000000000000002c = *(uint *)(lVar28 + (ulong)(uVar31 & 0xff) * 4 + 0x20);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x36) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar25 + 0x18) <= uVar3 >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = uVar4 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar28 + 0x18) <= uVar6) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = uVar31 >> 8 & 0xff;
		//         if (*(uint *)(lVar30 + 0x18) <= uVar7) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         uStack0000000000000024 = *(uint *)(lVar30 + (ulong)uVar7 * 4 + 0x20);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar18 + 0x18) <= (uVar23 & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         uStack000000000000001c = *(uint *)(lVar18 + (ulong)(uVar23 & 0xff) * 4 + 0x20);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x37) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//         if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar30 + 0x18) <= uVar4 >> 0x18) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = uVar31 >> 0x10 & 0xff;
		//         if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar8 = uVar23 >> 8 & 0xff;
		//         if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//         if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar20 + 0x18) <= (uVar3 & 0xff)) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         uStack000000000000004c =
		//              *(uint *)(lVar13 + (ulong)uVar2 * 4 + 0x20) ^
		//              *(uint *)(lVar29 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)uVar27 * 4 + 0x20) ^
		//              *(uint *)(lVar15 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xf0);
		//         uVar27 = *(uint *)(lVar17 + (ulong)uVar5 * 4 + 0x20) ^
		//                  *(uint *)(lVar16 + (ulong)(uVar23 >> 0x18) * 4 + 0x20) ^ uStack0000000000000034 ^
		//                  uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xf4);
		//         uStack0000000000000050 =
		//              *(uint *)(lVar28 + (ulong)uVar6 * 4 + 0x20) ^
		//              *(uint *)(lVar25 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^ uStack0000000000000024 ^
		//              uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0xf8);
		//         if (*(uint *)(in_stack_00000058 + 0x18) < 0x38) {
		//           uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//         lVar13 = 0x38;
		//         uVar31 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//                  *(uint *)(lVar30 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//                  *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//                  *(uint *)(lVar20 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//                  *(uint *)(in_stack_00000058 + 0xfc);
		//       }
		//     }
		//     puVar10 = PTR_DAT_0143e410;
		//     lVar14 = *(long *)PTR_DAT_0143e410;
		//     if (((*(byte *)(lVar14 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar14 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar14 = *(long *)puVar10;
		//     }
		//     lVar14 = *(long *)(*(long *)(lVar14 + 0xb8) + 8);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar14 + 0x18) <= uStack000000000000004c >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     uVar23 = (uint)lVar13;
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar23) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar13 = in_stack_00000058 + lVar13 * 4;
		//     puVar22 = (undefined4 *)(lVar13 + 0x20);
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(in_stack_00000008 + 0x18) == 0) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x20) =
		//          *(byte *)(lVar14 + (ulong)(uStack000000000000004c >> 0x18) + 0x20) ^
		//          (byte)((uint)*puVar22 >> 0x18);
		//     lVar14 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar27 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar23) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x21) =
		//          (byte)*(undefined2 *)(lVar13 + 0x22) ^ *(byte *)(lVar14 + (ulong)uVar2 + 0x20);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar23) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 3) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x22) =
		//          *(byte *)(lVar13 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*puVar22 >> 8);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= (uVar31 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar23) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 4) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x23) =
		//          (byte)*puVar22 ^ *(byte *)(lVar13 + (ulong)(uVar31 & 0xff) + 0x20);
		//     uVar2 = uVar23 | 1;
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= uVar27 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar14 = in_stack_00000058 + (ulong)uVar2 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 5) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x24) =
		//          *(byte *)(lVar14 + 0x23) ^ *(byte *)(lVar13 + (ulong)(uVar27 >> 0x18) + 0x20);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 6) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x25) =
		//          (byte)*(undefined2 *)(lVar14 + 0x22) ^ *(byte *)(lVar13 + (ulong)uVar3 + 0x20);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar31 >> 8 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 7) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x26) =
		//          *(byte *)(lVar13 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar14 + 0x20) >> 8)
		//     ;
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= (uStack000000000000004c & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 8) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x27) =
		//          (byte)*(undefined4 *)(lVar14 + 0x20) ^
		//          *(byte *)(lVar13 + (ulong)(uStack000000000000004c & 0xff) + 0x20);
		//     uVar2 = uVar2 + 1;
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar14 = in_stack_00000058 + (ulong)uVar2 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 9) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x28) =
		//          *(byte *)(lVar14 + 0x23) ^
		//          *(byte *)(lVar13 + (ulong)(uStack0000000000000050 >> 0x18) + 0x20);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar31 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 10) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x29) =
		//          (byte)*(undefined2 *)(lVar14 + 0x22) ^ *(byte *)(lVar13 + (ulong)uVar3 + 0x20);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uStack000000000000004c >> 8 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xb) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2a) =
		//          *(byte *)(lVar13 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar14 + 0x20) >> 8)
		//     ;
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= (uVar27 & 0xff)) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xc) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2b) =
		//          (byte)*(undefined4 *)(lVar14 + 0x20) ^ *(byte *)(lVar13 + (ulong)(uVar27 & 0xff) + 0x20);
		//     uVar23 = uVar23 | 3;
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= uVar31 >> 0x18) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar23) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     lVar14 = in_stack_00000058 + (ulong)uVar23 * 4;
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xd) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2c) =
		//          *(byte *)(lVar14 + 0x23) ^ *(byte *)(lVar13 + (ulong)(uVar31 >> 0x18) + 0x20);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar31 = uStack000000000000004c >> 0x10 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar31) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar23) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xe) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2d) =
		//          (byte)*(undefined2 *)(lVar14 + 0x22) ^ *(byte *)(lVar13 + (ulong)uVar31 + 0x20);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar27 = uVar27 >> 8 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar27) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar23) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000008 + 0x18) < 0xf) {
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     *(byte *)(in_stack_00000008 + 0x2e) =
		//          *(byte *)(lVar13 + (ulong)uVar27 + 0x20) ^
		//          (byte)((uint)*(undefined4 *)(lVar14 + 0x20) >> 8);
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar10 + 0xb8) + 8);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((uStack0000000000000050 & 0xff) < *(uint *)(lVar13 + 0x18)) {
		//       if (*(uint *)(in_stack_00000058 + 0x18) <= uVar23) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       if (0xf < *(uint *)(in_stack_00000008 + 0x18)) {
		//         *(byte *)(in_stack_00000008 + 0x2f) =
		//              (byte)*(undefined4 *)(lVar14 + 0x20) ^
		//              *(byte *)(lVar13 + (ulong)(uStack0000000000000050 & 0xff) + 0x20);
		//         return;
		//       }
		//       uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar12,0,0);
		//     }
		//     uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar12,0,0);
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x758678
	public void onEndpointFound(string endpointId, AndroidJavaObject endpointInfo) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient.EndpointDiscoveryCallback$$onEndpointFound @ 0x758678
		// // public void onEndpointFound(string endpointId, AndroidJavaObject endpointInfo) { }
		//
		// void FUN_00758678(void)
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
		//   undefined4 *puVar25;
		//   long unaff_x20;
		//   uint uVar26;
		//   ulong uVar27;
		//   long lVar28;
		//   uint unaff_w22;
		//   long *unaff_x23;
		//   long lVar29;
		//   long lVar30;
		//   uint unaff_w24;
		//   uint unaff_w25;
		//   uint uVar31;
		//   long lVar32;
		//   long lVar33;
		//   uint unaff_w26;
		//   long lVar34;
		//   uint unaff_w27;
		//   uint uVar35;
		//   ulong unaff_x28;
		//   long in_stack_00000008;
		//   uint uStack0000000000000014;
		//   undefined8 in_stack_00000018;
		//   undefined8 in_stack_00000020;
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
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar27 = unaff_x28 >> 0x18 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= (uint)uVar27) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar31 = unaff_w22 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar31) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar35 = unaff_w24 >> 8 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar35) {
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
		//   if (*(uint *)(unaff_x20 + 0x18) < 0x1c) {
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
		//   lVar34 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000034 =
		//        uStack000000000000003c ^ uStack0000000000000040 ^ uStack0000000000000038 ^
		//        uStack0000000000000030 ^ uStack0000000000000034;
		//   if (lVar34 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar26 = uStack0000000000000034 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar34 + 0x18) <= uVar26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar2 = uStack0000000000000028 ^ uStack000000000000002c ^ in_stack_00000020._4_4_ ^
		//           in_stack_00000018._4_4_ ^ *(uint *)(unaff_x20 + 0x88);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar31 = *(uint *)(lVar15 + (ulong)uVar31 * 4 + 0x20) ^ *(uint *)(lVar14 + uVar27 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)uVar35 * 4 + 0x20) ^
		//            *(uint *)(lVar29 + (ulong)(unaff_w26 & 0xff) * 4 + 0x20) ^ *(uint *)(unaff_x20 + 0x8c);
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
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1d) {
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
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar35 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar35) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar31 >> 8 & 0xff;
		//   if (*(uint *)(lVar29 + 0x18) <= uVar4) {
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
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1e) {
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
		//   uVar5 = uVar31 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uStack0000000000000044 >> 8 & 0xff;
		//   if (*(uint *)(lVar20 + 0x18) <= uVar6) {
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
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1f) {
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
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uStack0000000000000044 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uStack0000000000000034 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x20) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar26 = *(uint *)(lVar34 + (ulong)uVar26 * 4 + 0x20) ^
		//            *(uint *)(lVar32 + (ulong)(uStack0000000000000044 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar28 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x90);
		//   if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar33 + 0x18) <= uVar26 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar35 = *(uint *)(lVar16 + (ulong)uVar35 * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)(uStack0000000000000034 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar29 + (ulong)uVar4 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uStack0000000000000044 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x94);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar35 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar4 = *(uint *)(lVar19 + (ulong)uVar5 * 4 + 0x20) ^
		//           *(uint *)(lVar18 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//           *(uint *)(lVar20 + (ulong)uVar6 * 4 + 0x20) ^
		//           *(uint *)(lVar21 + (ulong)(uStack0000000000000034 & 0xff) * 4 + 0x20) ^
		//           *(uint *)(in_stack_00000058 + 0x98);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar31 = *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar30 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x9c);
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar31 & 0xff)) {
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
		//   if (*(uint *)(lVar29 + 0x18) <= uVar35 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar4 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar32 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar34 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar34 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar31 >> 8 & 0xff;
		//   if (*(uint *)(lVar34 + 0x18) <= uVar6) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar28 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x22) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= uVar4 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar31 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar19 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar19 + 0x18) <= uVar8) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar20 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= (uVar35 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x23) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= uVar31 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000014 = *(uint *)(lVar21 + (ulong)(uVar31 >> 0x18) * 4 + 0x20);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar10 = uVar35 >> 8 & 0xff;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar23 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar23 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x24) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar31 = *(uint *)(lVar14 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar33 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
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
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar26 = *(uint *)(lVar32 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar29 + (ulong)(uVar35 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar34 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar28 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa4);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar35 = *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)(uVar35 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa8);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar35 >> 8 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar3) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uVar4 = *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^ uStack0000000000000014 ^
		//           *(uint *)(lVar21 + (ulong)uVar10 * 4 + 0x20) ^
		//           *(uint *)(lVar23 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xac)
		//   ;
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar29 + 0x18) <= (uVar4 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x25) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar32 + 0x18) <= uVar26 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar34 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar34 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar35 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar34 + 0x18) <= uVar5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar4 >> 8 & 0xff;
		//   if (*(uint *)(lVar28 + 0x18) <= uVar6) {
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
		//   if (*(uint *)(lVar18 + 0x18) <= uVar35 >> 0x18) {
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
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar26 & 0xff)) {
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
		//   uVar10 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar10) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar30 + 0x18) <= (uVar35 & 0xff)) {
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
		//        *(uint *)(lVar15 + (ulong)uVar2 * 4 + 0x20) ^
		//        *(uint *)(lVar14 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^
		//        *(uint *)(lVar16 + (ulong)uVar3 * 4 + 0x20) ^
		//        *(uint *)(lVar29 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xb0);
		//   uVar31 = *(uint *)(lVar34 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar32 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar28 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xb4);
		//   uVar26 = *(uint *)(lVar19 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)(uVar35 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar20 + (ulong)uVar8 * 4 + 0x20) ^
		//            *(uint *)(lVar21 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^ uStack0000000000000014;
		//   uVar35 = *(uint *)(lVar23 + (ulong)uVar9 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)uVar10 * 4 + 0x20) ^
		//            *(uint *)(lVar30 + (ulong)(uVar35 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xbc);
		//   if (*(int *)(_uStack0000000000000050 + 100) < 0xb) {
		//     lVar14 = 0x28;
		//     uStack0000000000000050 = uVar26;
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
		//     lVar15 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar31 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar15 + 0x18) <= uVar2) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar26 >> 8 & 0xff;
		//     if (*(uint *)(lVar16 + 0x18) <= uVar3) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar29 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x30);
		//     if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar29 + 0x18) <= (uVar35 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x29) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar32 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x18);
		//     if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar32 + 0x18) <= uVar31 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar34 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     if (lVar34 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar26 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar34 + 0x18) <= uVar4) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar28 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x28);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar35 >> 8 & 0xff;
		//     if (*(uint *)(lVar28 + 0x18) <= uVar5) {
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
		//     if (*(uint *)(lVar18 + 0x18) <= uVar26 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar19 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar35 >> 0x10 & 0xff;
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
		//     if (*(uint *)(lVar22 + 0x18) <= uVar35 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar23 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 0x20);
		//     uStack0000000000000014 = *(uint *)(lVar22 + (ulong)(uVar35 >> 0x18) * 4 + 0x20);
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
		//     if (*(uint *)(lVar24 + 0x18) <= (uVar26 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2c) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar30 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uVar35 = *(uint *)(lVar15 + (ulong)uVar2 * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar16 + (ulong)uVar3 * 4 + 0x20) ^
		//              *(uint *)(lVar29 + (ulong)(uVar35 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xc0);
		//     if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar30 + 0x18) <= uVar35 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uVar2 = *(uint *)(lVar34 + (ulong)uVar4 * 4 + 0x20) ^
		//             *(uint *)(lVar32 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^
		//             *(uint *)(lVar28 + (ulong)uVar5 * 4 + 0x20) ^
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
		//     lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uVar4 = *(uint *)(lVar19 + (ulong)uVar6 * 4 + 0x20) ^
		//             *(uint *)(lVar18 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//             *(uint *)(lVar20 + (ulong)uVar7 * 4 + 0x20) ^
		//             *(uint *)(lVar21 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
		//             *(uint *)(in_stack_00000058 + 200);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar31 = uVar4 >> 8 & 0xff;
		//     if (*(uint *)(lVar15 + 0x18) <= uVar31) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     uVar26 = *(uint *)(lVar23 + (ulong)uVar8 * 4 + 0x20) ^ uStack0000000000000014 ^
		//              *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//              *(uint *)(lVar24 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xcc);
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar16 + 0x18) <= (uVar26 & 0xff)) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2d) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar29 + 0x18) <= uVar2 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar4 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar32 + 0x18) <= uVar5) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar34 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar34 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar26 >> 8 & 0xff;
		//     if (*(uint *)(lVar34 + 0x18) <= uVar6) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar28 + 0x18) <= (uVar35 & 0xff)) {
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
		//     uVar7 = uVar26 >> 0x10 & 0xff;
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
		//     uVar8 = uVar35 >> 8 & 0xff;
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
		//     if (*(uint *)(lVar21 + 0x18) <= uVar26 >> 0x18) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar9 = uVar35 >> 0x10 & 0xff;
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
		//          *(uint *)(lVar30 + (ulong)(uVar35 >> 0x18) * 4 + 0x20) ^
		//          *(uint *)(lVar15 + (ulong)uVar31 * 4 + 0x20) ^
		//          *(uint *)(lVar16 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xd0)
		//     ;
		//     piVar1 = (int *)(_uStack0000000000000050 + 100);
		//     uVar31 = *(uint *)(lVar32 + (ulong)uVar5 * 4 + 0x20) ^
		//              *(uint *)(lVar29 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar34 + (ulong)uVar6 * 4 + 0x20) ^
		//              *(uint *)(lVar28 + (ulong)(uVar35 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xd4);
		//     uStack0000000000000050 =
		//          *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//          *(uint *)(lVar17 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//          *(uint *)(lVar19 + (ulong)uVar8 * 4 + 0x20) ^
		//          *(uint *)(lVar20 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ uStack0000000000000014;
		//     uVar35 = *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//              *(uint *)(lVar21 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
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
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar26 = uVar31 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar26) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//       if (*(uint *)(lVar16 + 0x18) <= uVar2) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar29 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//       if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar29 + 0x18) <= (uVar35 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x31) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar32 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x18);
		//       if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar32 + 0x18) <= uVar31 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar34 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x20);
		//       if (lVar34 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar34 + 0x18) <= uVar3) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x28);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uVar35 >> 8 & 0xff;
		//       if (*(uint *)(lVar28 + 0x18) <= uVar4) {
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
		//       uVar5 = uVar35 >> 0x10 & 0xff;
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
		//       if (*(uint *)(lVar22 + 0x18) <= uVar35 >> 0x18) {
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
		//       lVar30 = *(long *)(*(long *)(*(long *)puVar12 + 0xb8) + 0x30);
		//       if (lVar30 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar30 + 0x18) <= (uStack0000000000000050 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x34) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar33 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uVar26 = *(uint *)(lVar15 + (ulong)uVar26 * 4 + 0x20) ^
		//                *(uint *)(lVar14 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar16 + (ulong)uVar2 * 4 + 0x20) ^
		//                *(uint *)(lVar29 + (ulong)(uVar35 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xe0);
		//       if (lVar33 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar33 + 0x18) <= uVar26 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uVar2 = *(uint *)(lVar34 + (ulong)uVar3 * 4 + 0x20) ^
		//               *(uint *)(lVar32 + (ulong)(uVar31 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar28 + (ulong)uVar4 * 4 + 0x20) ^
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
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uVar4 = *(uint *)(lVar19 + (ulong)uVar5 * 4 + 0x20) ^
		//               *(uint *)(lVar18 + (ulong)(uStack0000000000000050 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar20 + (ulong)uVar6 * 4 + 0x20) ^
		//               *(uint *)(lVar21 + (ulong)(uVar31 & 0xff) * 4 + 0x20) ^
		//               *(uint *)(in_stack_00000058 + 0xe8);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar31 = uVar4 >> 8 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar31) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uVar35 = *(uint *)(lVar23 + (ulong)uVar7 * 4 + 0x20) ^
		//                *(uint *)(lVar22 + (ulong)(uVar35 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar24 + (ulong)uVar8 * 4 + 0x20) ^
		//                *(uint *)(lVar30 + (ulong)(uStack0000000000000050 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xec);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= (uVar35 & 0xff)) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x35) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar29 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar29 + 0x18) <= uVar2 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar32 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar32 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar4 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar32 + 0x18) <= uVar5) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar34 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar34 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar35 >> 8 & 0xff;
		//       if (*(uint *)(lVar34 + 0x18) <= uVar6) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar28 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar28 + 0x18) <= (uVar26 & 0xff)) {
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
		//       uVar7 = uVar35 >> 0x10 & 0xff;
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
		//       uVar8 = uVar26 >> 8 & 0xff;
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
		//       if (*(uint *)(lVar21 + 0x18) <= uVar35 >> 0x18) {
		//         uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar13,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = uVar26 >> 0x10 & 0xff;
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
		//            *(uint *)(lVar33 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)uVar31 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar35 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xf0);
		//       uVar31 = *(uint *)(lVar32 + (ulong)uVar5 * 4 + 0x20) ^
		//                *(uint *)(lVar29 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar34 + (ulong)uVar6 * 4 + 0x20) ^
		//                *(uint *)(lVar28 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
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
		//       uVar35 = *(uint *)(lVar22 + (ulong)uVar9 * 4 + 0x20) ^
		//                *(uint *)(lVar21 + (ulong)(uVar35 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar23 + (ulong)uVar10 * 4 + 0x20) ^
		//                *(uint *)(lVar24 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xfc);
		//     }
		//   }
		//   puVar11 = PTR_DAT_0143e410;
		//   lVar15 = *(long *)PTR_DAT_0143e410;
		//   if (((*(byte *)(lVar15 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar15 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar15 = *(long *)puVar11;
		//   }
		//   lVar15 = *(long *)(*(long *)(lVar15 + 0xb8) + 8);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uStack000000000000004c >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   uVar26 = (uint)lVar14;
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar14 = in_stack_00000058 + lVar14 * 4;
		//   puVar25 = (undefined4 *)(lVar14 + 0x20);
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
		//        *(byte *)(lVar15 + (ulong)(uStack000000000000004c >> 0x18) + 0x20) ^
		//        (byte)((uint)*puVar25 >> 0x18);
		//   lVar15 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar31 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar2) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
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
		//        (byte)*(undefined2 *)(lVar14 + 0x22) ^ *(byte *)(lVar15 + (ulong)uVar2 + 0x20);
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
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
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
		//        *(byte *)(lVar14 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*puVar25 >> 8);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar35 & 0xff)) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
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
		//        (byte)*puVar25 ^ *(byte *)(lVar14 + (ulong)(uVar35 & 0xff) + 0x20);
		//   uVar2 = uVar26 | 1;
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
		//   lVar15 = in_stack_00000058 + (ulong)uVar2 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 5) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x24) =
		//        *(byte *)(lVar15 + 0x23) ^ *(byte *)(lVar14 + (ulong)(uVar31 >> 0x18) + 0x20);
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
		//        (byte)*(undefined2 *)(lVar15 + 0x22) ^ *(byte *)(lVar14 + (ulong)uVar3 + 0x20);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar35 >> 8 & 0xff;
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
		//        *(byte *)(lVar14 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar15 + 0x20) >> 8);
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
		//        (byte)*(undefined4 *)(lVar15 + 0x20) ^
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
		//   lVar15 = in_stack_00000058 + (ulong)uVar2 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 9) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x28) =
		//        *(byte *)(lVar15 + 0x23) ^ *(byte *)(lVar14 + (ulong)(uStack0000000000000050 >> 0x18) + 0x20)
		//   ;
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar35 >> 0x10 & 0xff;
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
		//        (byte)*(undefined2 *)(lVar15 + 0x22) ^ *(byte *)(lVar14 + (ulong)uVar3 + 0x20);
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
		//        *(byte *)(lVar14 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar15 + 0x20) >> 8);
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
		//        (byte)*(undefined4 *)(lVar15 + 0x20) ^ *(byte *)(lVar14 + (ulong)(uVar31 & 0xff) + 0x20);
		//   uVar26 = uVar26 | 3;
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= uVar35 >> 0x18) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   lVar15 = in_stack_00000058 + (ulong)uVar26 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xd) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2c) =
		//        *(byte *)(lVar15 + 0x23) ^ *(byte *)(lVar14 + (ulong)(uVar35 >> 0x18) + 0x20);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar35 = uStack000000000000004c >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar35) {
		//     uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar13,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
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
		//        (byte)*(undefined2 *)(lVar15 + 0x22) ^ *(byte *)(lVar14 + (ulong)uVar35 + 0x20);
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
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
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
		//        *(byte *)(lVar14 + (ulong)uVar31 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar15 + 0x20) >> 8);
		//   lVar14 = *(long *)(*(long *)(*(long *)puVar11 + 0xb8) + 8);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uStack0000000000000050 & 0xff) < *(uint *)(lVar14 + 0x18)) {
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar26) {
		//       uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar13,0,0);
		//     }
		//     if (0xf < *(uint *)(in_stack_00000008 + 0x18)) {
		//       *(byte *)(in_stack_00000008 + 0x2f) =
		//            (byte)*(undefined4 *)(lVar15 + 0x20) ^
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

	// RVA: 0x758874
	public void onEndpointLost(string endpointId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient.EndpointDiscoveryCallback$$onEndpointLost @ 0x758874
		// // public void onEndpointLost(string endpointId) { }
		//
		// void FUN_00758874(void)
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
		//   bool in_CY;
		//   undefined8 uVar10;
		//   uint in_w8;
		//   uint unaff_w19;
		//   long lVar11;
		//   long lVar12;
		//   long lVar13;
		//   long lVar14;
		//   long lVar15;
		//   long lVar16;
		//   long lVar17;
		//   long lVar18;
		//   undefined4 *puVar19;
		//   uint unaff_w20;
		//   uint uVar20;
		//   long unaff_x21;
		//   long lVar21;
		//   uint unaff_w22;
		//   uint unaff_w23;
		//   long lVar22;
		//   uint unaff_w25;
		//   uint uVar23;
		//   long lVar24;
		//   long unaff_x26;
		//   long lVar25;
		//   uint unaff_w27;
		//   uint uVar26;
		//   uint unaff_w28;
		//   long in_stack_00000008;
		//   uint uStack0000000000000014;
		//   uint uStack000000000000001c;
		//   uint in_stack_00000020;
		//   uint uStack0000000000000024;
		//   uint uStack000000000000002c;
		//   uint uStack0000000000000034;
		//   uint uStack000000000000003c;
		//   uint uStack0000000000000044;
		//   undefined8 in_stack_00000048;
		//   uint uStack0000000000000050;
		//   long in_stack_00000058;
		//
		//   puVar8 = PTR_DAT_0143e410;
		//   if (in_CY) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   in_stack_00000020 = unaff_w25 ^ in_w8 ^ in_stack_00000020;
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar23 = in_stack_00000020 >> 8 & 0xff;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar23) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uVar20 = unaff_w22 ^ unaff_w19 ^ unaff_w23 ^ unaff_w27;
		//   lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= (uVar20 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1d) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000044 = *(uint *)(in_stack_00000058 + 0x90);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar12 + 0x18) <= unaff_w28 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar26 = in_stack_00000020 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar26) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar13 + (ulong)uVar26 * 4 + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar26 = uVar20 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar26) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= (unaff_w20 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1e) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x94);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= in_stack_00000020 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar15 + (ulong)(in_stack_00000020 >> 0x18) * 4 + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar20 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = unaff_w20 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar3) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar15 + (ulong)uVar3 * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar17 + 0x18) <= (unaff_w28 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar17 + (ulong)(unaff_w28 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1f) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar15 + 0x18) <= uVar20 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = unaff_w20 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar3) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = unaff_w28 >> 8 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= (in_stack_00000020 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x20) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uVar23 = *(uint *)(unaff_x26 + unaff_x21 * 4 + 0x20) ^ in_stack_00000048._4_4_ ^
		//            *(uint *)(lVar21 + (ulong)uVar23 * 4 + 0x20) ^
		//            *(uint *)(lVar11 + (ulong)(uVar20 & 0xff) * 4 + 0x20) ^ uStack0000000000000044;
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar23 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar26 = uStack000000000000003c ^ *(uint *)(lVar12 + (ulong)(unaff_w28 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)uVar26 * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)(unaff_w20 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar5) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar2 = *(uint *)(lVar16 + (ulong)uVar2 * 4 + 0x20) ^ uStack000000000000002c ^
		//           uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x98);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar6) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uVar20 = *(uint *)(lVar17 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)(uVar20 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)uVar4 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(in_stack_00000020 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x9c);
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000044 = *(uint *)(lVar11 + (ulong)uVar6 * 4 + 0x20);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar12 + 0x18) <= (uVar20 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x21) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= uVar26 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000003c = *(uint *)(lVar11 + (ulong)(uVar26 >> 0x18) * 4 + 0x20);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar20 >> 8 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000034 = *(uint *)(lVar11 + (ulong)uVar4 * 4 + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar23 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uStack000000000000002c = *(uint *)(lVar14 + (ulong)(uVar23 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x22) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= uVar2 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar20 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack0000000000000024 = *(uint *)(lVar14 + (ulong)uVar4 * 4 + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar23 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x23) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   uStack000000000000001c = *(uint *)(in_stack_00000058 + 0xa8);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar16 + 0x18) <= uVar20 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000014 = *(uint *)(lVar16 + (ulong)(uVar20 >> 0x18) * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar23 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar6) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar7) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar18 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x24) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uVar23 = *(uint *)(lVar21 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar23 >> 0x18) * 4 + 0x20) ^ uStack0000000000000044 ^
		//            *(uint *)(lVar12 + (ulong)(uVar20 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa0);
		//   lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= uVar23 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar20 = *(uint *)(lVar13 + (ulong)uVar3 * 4 + 0x20) ^ uStack000000000000003c ^
		//            uStack0000000000000034 ^ uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xa4);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar20 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar3) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar26 = uStack0000000000000024 ^ *(uint *)(lVar11 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)uVar4 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^ uStack000000000000001c;
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000044 = *(uint *)(lVar13 + (ulong)uVar4 * 4 + 0x20);
		//   uVar2 = *(uint *)(lVar17 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000014 ^
		//           *(uint *)(lVar16 + (ulong)uVar7 * 4 + 0x20) ^
		//           *(uint *)(lVar18 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^ *(uint *)(in_stack_00000058 + 0xac)
		//   ;
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uStack000000000000003c = *(uint *)(lVar11 + (ulong)(uVar2 & 0xff) * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x25) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= uVar20 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack0000000000000034 = *(uint *)(lVar13 + (ulong)uVar4 * 4 + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar13 + 0x18) <= (uVar23 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uStack000000000000002c = *(uint *)(lVar13 + (ulong)(uVar23 & 0xff) * 4 + 0x20);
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
		//   uVar5 = uVar2 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar5) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar23 >> 8 & 0xff;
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
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar20 & 0xff)) {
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
		//   uVar6 = uVar23 >> 0x10 & 0xff;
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
		//   uVar7 = uVar20 >> 8 & 0xff;
		//   if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x28) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   in_stack_00000048._4_4_ =
		//        *(uint *)(lVar12 + (ulong)uVar3 * 4 + 0x20) ^
		//        *(uint *)(lVar21 + (ulong)(uVar23 >> 0x18) * 4 + 0x20) ^ uStack0000000000000044 ^
		//        uStack000000000000003c ^ *(uint *)(in_stack_00000058 + 0xb0);
		//   uVar23 = uStack0000000000000034 ^ *(uint *)(lVar11 + (ulong)(uVar20 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000002c ^
		//            *(uint *)(in_stack_00000058 + 0xb4);
		//   uVar20 = *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20) ^ uStack0000000000000024 ^
		//            uStack000000000000001c ^ *(uint *)(lVar16 + (ulong)(uVar20 & 0xff) * 4 + 0x20) ^
		//            uStack0000000000000014;
		//   uVar26 = *(uint *)(lVar17 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xbc);
		//   if (*(int *)(_uStack0000000000000050 + 100) < 0xb) {
		//     lVar21 = 0x28;
		//     uStack0000000000000050 = uVar20;
		//   }
		//   else {
		//     lVar21 = *(long *)PTR_DAT_0143e410;
		//     if (((*(byte *)(lVar21 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar21 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar21 = *(long *)puVar8;
		//     }
		//     puVar9 = PTR_DAT_0143e410;
		//     lVar21 = *(long *)(*(long *)(lVar21 + 0xb8) + 0x18);
		//     if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar21 + 0x18) <= in_stack_00000048._4_4_ >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x20);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar23 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar11 + 0x18) <= uVar2) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar12 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x28);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar20 >> 8 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar3) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x30);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= (uVar26 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x29) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x18);
		//     uStack0000000000000044 = *(uint *)(in_stack_00000058 + 0xc0);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar14 + 0x18) <= uVar23 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x20);
		//     uStack000000000000003c = *(uint *)(lVar14 + (ulong)(uVar23 >> 0x18) * 4 + 0x20);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar20 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar15 + 0x18) <= uVar4) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x28);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar26 >> 8 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x30);
		//     uStack0000000000000034 = *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar16 + 0x18) <= (in_stack_00000048._4_4_ & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     uStack000000000000002c = *(uint *)(lVar16 + (ulong)(in_stack_00000048._4_4_ & 0xff) * 4 + 0x20);
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2a) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x18);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar14 + 0x18) <= uVar20 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x20);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar26 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar16 + 0x18) <= uVar5) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x28);
		//     uStack0000000000000024 = *(uint *)(lVar16 + (ulong)uVar5 * 4 + 0x20);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = in_stack_00000048._4_4_ >> 8 & 0xff;
		//     if (*(uint *)(lVar17 + 0x18) <= uVar5) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x30);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar16 + 0x18) <= (uVar23 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2b) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x18);
		//     uStack000000000000001c = *(uint *)(in_stack_00000058 + 200);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= uVar26 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar22 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x20);
		//     uStack0000000000000014 = *(uint *)(lVar18 + (ulong)(uVar26 >> 0x18) * 4 + 0x20);
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = in_stack_00000048._4_4_ >> 0x10 & 0xff;
		//     if (*(uint *)(lVar22 + 0x18) <= uVar6) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x28);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar23 >> 8 & 0xff;
		//     if (*(uint *)(lVar18 + 0x18) <= uVar7) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar24 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x30);
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar24 + 0x18) <= (uVar20 & 0xff)) {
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
		//     uVar26 = *(uint *)(lVar11 + (ulong)uVar2 * 4 + 0x20) ^
		//              *(uint *)(lVar21 + (ulong)(in_stack_00000048._4_4_ >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar12 + (ulong)uVar3 * 4 + 0x20) ^
		//              *(uint *)(lVar13 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^ uStack0000000000000044;
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar25 + 0x18) <= uVar26 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uVar2 = *(uint *)(lVar15 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000003c ^
		//             uStack0000000000000034 ^ uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xc4);
		//     if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = uVar2 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar21 + 0x18) <= uVar3) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uVar4 = uStack0000000000000024 ^ *(uint *)(lVar14 + (ulong)(uVar20 >> 0x18) * 4 + 0x20) ^
		//             *(uint *)(lVar17 + (ulong)uVar5 * 4 + 0x20) ^
		//             *(uint *)(lVar16 + (ulong)(uVar23 & 0xff) * 4 + 0x20) ^ uStack000000000000001c;
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar23 = uVar4 >> 8 & 0xff;
		//     if (*(uint *)(lVar11 + 0x18) <= uVar23) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     uVar20 = *(uint *)(lVar22 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000014 ^
		//              *(uint *)(lVar18 + (ulong)uVar7 * 4 + 0x20) ^
		//              *(uint *)(lVar24 + (ulong)(uVar20 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xcc);
		//     lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     uStack0000000000000044 = *(uint *)(lVar11 + (ulong)uVar23 * 4 + 0x20);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= (uVar20 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     uStack000000000000003c = *(uint *)(lVar12 + (ulong)(uVar20 & 0xff) * 4 + 0x20);
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2d) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar11 + 0x18) <= uVar2 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar23 = uVar4 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar23) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uStack0000000000000034 = *(uint *)(lVar12 + (ulong)uVar23 * 4 + 0x20);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar23 = uVar20 >> 8 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar23) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= (uVar26 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     uStack000000000000002c = *(uint *)(lVar12 + (ulong)(uVar26 & 0xff) * 4 + 0x20);
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2e) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= uVar4 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uStack0000000000000024 = *(uint *)(lVar12 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar20 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar26 >> 8 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar6) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     uStack000000000000001c = *(uint *)(lVar12 + (ulong)uVar6 * 4 + 0x20);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar15 + 0x18) <= (uVar2 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2f) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uStack0000000000000014 = *(uint *)(in_stack_00000058 + 0xd8);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar12 + 0x18) <= uVar20 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar26 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar16 + 0x18) <= uVar6) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar2 >> 8 & 0xff;
		//     if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= (uVar4 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x30) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     in_stack_00000048._4_4_ =
		//          *(uint *)(lVar21 + (ulong)uVar3 * 4 + 0x20) ^
		//          *(uint *)(lVar25 + (ulong)(uVar26 >> 0x18) * 4 + 0x20) ^ uStack0000000000000044 ^
		//          uStack000000000000003c ^ *(uint *)(in_stack_00000058 + 0xd0);
		//     piVar1 = (int *)(_uStack0000000000000050 + 100);
		//     uVar23 = uStack0000000000000034 ^ *(uint *)(lVar11 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar13 + (ulong)uVar23 * 4 + 0x20) ^ uStack000000000000002c ^
		//              *(uint *)(in_stack_00000058 + 0xd4);
		//     uStack0000000000000050 =
		//          *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^ uStack0000000000000024 ^
		//          uStack000000000000001c ^ *(uint *)(lVar15 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
		//          uStack0000000000000014;
		//     uVar26 = *(uint *)(lVar16 + (ulong)uVar6 * 4 + 0x20) ^
		//              *(uint *)(lVar12 + (ulong)(uVar20 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20) ^
		//              *(uint *)(lVar18 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
		//              *(uint *)(in_stack_00000058 + 0xdc);
		//     if (*piVar1 < 0xd) {
		//       lVar21 = 0x30;
		//     }
		//     else {
		//       lVar21 = *(long *)PTR_DAT_0143e410;
		//       if (((*(byte *)(lVar21 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar21 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar21 = *(long *)puVar9;
		//       }
		//       lVar21 = *(long *)(*(long *)(lVar21 + 0xb8) + 0x18);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar21 + 0x18) <= in_stack_00000048._4_4_ >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar11 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar20 = uVar23 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar11 + 0x18) <= uVar20) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar12 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//       if (*(uint *)(lVar12 + 0x18) <= uVar2) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar13 + 0x18) <= (uVar26 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x31) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x18);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= uVar23 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       uStack0000000000000044 = *(uint *)(lVar14 + (ulong)(uVar23 >> 0x18) * 4 + 0x20);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar3) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uVar26 >> 8 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar4) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       uStack000000000000003c = *(uint *)(lVar14 + (ulong)uVar4 * 4 + 0x20);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= (in_stack_00000048._4_4_ & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uStack0000000000000034 =
		//            *(uint *)(lVar16 + (ulong)(in_stack_00000048._4_4_ & 0xff) * 4 + 0x20);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x32) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x18);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uVar26 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar16 + 0x18) <= uVar4) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       uStack000000000000002c = *(uint *)(lVar16 + (ulong)uVar4 * 4 + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = in_stack_00000048._4_4_ >> 8 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar4) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= (uVar23 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x33) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x18);
		//       uStack0000000000000024 = *(uint *)(in_stack_00000058 + 0xe8);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar18 + 0x18) <= uVar26 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       uStack000000000000001c = *(uint *)(lVar18 + (ulong)(uVar26 >> 0x18) * 4 + 0x20);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = in_stack_00000048._4_4_ >> 0x10 & 0xff;
		//       if (*(uint *)(lVar22 + 0x18) <= uVar5) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar23 >> 8 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar6) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar24 + 0x18) <= (uStack0000000000000050 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uVar3 = *(uint *)(lVar15 + (ulong)uVar3 * 4 + 0x20) ^ uStack0000000000000044;
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x34) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uStack0000000000000044 = *(uint *)(in_stack_00000058 + 0xec);
		//       uVar20 = *(uint *)(lVar11 + (ulong)uVar20 * 4 + 0x20) ^
		//                *(uint *)(lVar21 + (ulong)(in_stack_00000048._4_4_ >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar12 + (ulong)uVar2 * 4 + 0x20) ^
		//                *(uint *)(lVar13 + (ulong)(uVar26 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xe0);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar15 + 0x18) <= uVar20 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar21 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uVar26 = uVar3 ^ uStack000000000000003c ^ uStack0000000000000034 ^
		//                *(uint *)(in_stack_00000058 + 0xe4);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uVar26 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar21 + 0x18) <= uVar2) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uVar3 = uStack000000000000002c ^
		//               *(uint *)(lVar14 + (ulong)(uStack0000000000000050 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar17 + (ulong)uVar4 * 4 + 0x20) ^
		//               *(uint *)(lVar16 + (ulong)(uVar23 & 0xff) * 4 + 0x20) ^ uStack0000000000000024;
		//       if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar23 = uVar3 >> 8 & 0xff;
		//       if (*(uint *)(lVar11 + 0x18) <= uVar23) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uVar4 = *(uint *)(lVar22 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000001c ^
		//               *(uint *)(lVar18 + (ulong)uVar6 * 4 + 0x20) ^
		//               *(uint *)(lVar24 + (ulong)(uStack0000000000000050 & 0xff) * 4 + 0x20) ^
		//               uStack0000000000000044;
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar12 + 0x18) <= (uVar4 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uStack0000000000000044 = *(uint *)(lVar12 + (ulong)(uVar4 & 0xff) * 4 + 0x20);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x35) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar12 + 0x18) <= uVar26 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uStack000000000000003c = *(uint *)(lVar12 + (ulong)(uVar26 >> 0x18) * 4 + 0x20);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar3 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar13 + 0x18) <= uVar5) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar4 >> 8 & 0xff;
		//       if (*(uint *)(lVar12 + 0x18) <= uVar6) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uStack0000000000000034 = *(uint *)(lVar12 + (ulong)uVar6 * 4 + 0x20);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= (uVar20 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uStack000000000000002c = *(uint *)(lVar14 + (ulong)(uVar20 & 0xff) * 4 + 0x20);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x36) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar12 + 0x18) <= uVar3 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar4 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar14 + 0x18) <= uVar6) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar20 >> 8 & 0xff;
		//       if (*(uint *)(lVar16 + 0x18) <= uVar7) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uStack0000000000000024 = *(uint *)(lVar16 + (ulong)uVar7 * 4 + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= (uVar26 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uStack000000000000001c = *(uint *)(lVar17 + (ulong)(uVar26 & 0xff) * 4 + 0x20);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x37) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= uVar4 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar20 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar26 = uVar26 >> 8 & 0xff;
		//       if (*(uint *)(lVar18 + 0x18) <= uVar26) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar22 + 0x18) <= (uVar3 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       in_stack_00000048._4_4_ =
		//            *(uint *)(lVar21 + (ulong)uVar2 * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)(uVar20 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar11 + (ulong)uVar23 * 4 + 0x20) ^ uStack0000000000000044 ^
		//            *(uint *)(in_stack_00000058 + 0xf0);
		//       uVar23 = *(uint *)(lVar13 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000003c ^
		//                uStack0000000000000034 ^ uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xf4)
		//       ;
		//       uStack0000000000000050 =
		//            *(uint *)(lVar14 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar12 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^ uStack0000000000000024 ^
		//            uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0xf8);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x38) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar21 = 0x38;
		//       uVar26 = *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20) ^
		//                *(uint *)(lVar16 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar18 + (ulong)uVar26 * 4 + 0x20) ^
		//                *(uint *)(lVar22 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xfc);
		//     }
		//   }
		//   puVar8 = PTR_DAT_0143e410;
		//   lVar11 = *(long *)PTR_DAT_0143e410;
		//   if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar11 = *(long *)puVar8;
		//   }
		//   lVar11 = *(long *)(*(long *)(lVar11 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= in_stack_00000048._4_4_ >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uVar20 = (uint)lVar21;
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar20) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar21 = in_stack_00000058 + lVar21 * 4;
		//   puVar19 = (undefined4 *)(lVar21 + 0x20);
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
		//        *(byte *)(lVar11 + (ulong)(in_stack_00000048._4_4_ >> 0x18) + 0x20) ^
		//        (byte)((uint)*puVar19 >> 0x18);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar23 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar20) {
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
		//        (byte)*(undefined2 *)(lVar21 + 0x22) ^ *(byte *)(lVar11 + (ulong)uVar2 + 0x20);
		//   lVar21 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uStack0000000000000050 >> 8 & 0xff;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar20) {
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
		//        *(byte *)(lVar21 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*puVar19 >> 8);
		//   lVar21 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar26 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar20) {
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
		//        (byte)*puVar19 ^ *(byte *)(lVar21 + (ulong)(uVar26 & 0xff) + 0x20);
		//   uVar2 = uVar20 | 1;
		//   lVar21 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= uVar23 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar11 = in_stack_00000058 + (ulong)uVar2 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 5) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x24) =
		//        *(byte *)(lVar11 + 0x23) ^ *(byte *)(lVar21 + (ulong)(uVar23 >> 0x18) + 0x20);
		//   lVar21 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uStack0000000000000050 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar3) {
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
		//        (byte)*(undefined2 *)(lVar11 + 0x22) ^ *(byte *)(lVar21 + (ulong)uVar3 + 0x20);
		//   lVar21 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar26 >> 8 & 0xff;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar3) {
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
		//        *(byte *)(lVar21 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar11 + 0x20) >> 8);
		//   lVar21 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (in_stack_00000048._4_4_ & 0xff)) {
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
		//        (byte)*(undefined4 *)(lVar11 + 0x20) ^
		//        *(byte *)(lVar21 + (ulong)(in_stack_00000048._4_4_ & 0xff) + 0x20);
		//   uVar2 = uVar2 + 1;
		//   lVar21 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= uStack0000000000000050 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar11 = in_stack_00000058 + (ulong)uVar2 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 9) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x28) =
		//        *(byte *)(lVar11 + 0x23) ^ *(byte *)(lVar21 + (ulong)(uStack0000000000000050 >> 0x18) + 0x20)
		//   ;
		//   lVar21 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar3) {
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
		//        (byte)*(undefined2 *)(lVar11 + 0x22) ^ *(byte *)(lVar21 + (ulong)uVar3 + 0x20);
		//   lVar21 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = in_stack_00000048._4_4_ >> 8 & 0xff;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar3) {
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
		//        *(byte *)(lVar21 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar11 + 0x20) >> 8);
		//   lVar21 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= (uVar23 & 0xff)) {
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
		//        (byte)*(undefined4 *)(lVar11 + 0x20) ^ *(byte *)(lVar21 + (ulong)(uVar23 & 0xff) + 0x20);
		//   uVar20 = uVar20 | 3;
		//   lVar21 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar21 + 0x18) <= uVar26 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar20) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar11 = in_stack_00000058 + (ulong)uVar20 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xd) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2c) =
		//        *(byte *)(lVar11 + 0x23) ^ *(byte *)(lVar21 + (ulong)(uVar26 >> 0x18) + 0x20);
		//   lVar21 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar26 = in_stack_00000048._4_4_ >> 0x10 & 0xff;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar26) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar20) {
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
		//        (byte)*(undefined2 *)(lVar11 + 0x22) ^ *(byte *)(lVar21 + (ulong)uVar26 + 0x20);
		//   lVar21 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar23 = uVar23 >> 8 & 0xff;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar23) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar20) {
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
		//        *(byte *)(lVar21 + (ulong)uVar23 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar11 + 0x20) >> 8);
		//   lVar21 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uStack0000000000000050 & 0xff) < *(uint *)(lVar21 + 0x18)) {
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar20) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (0xf < *(uint *)(in_stack_00000008 + 0x18)) {
		//       *(byte *)(in_stack_00000008 + 0x2f) =
		//            (byte)*(undefined4 *)(lVar11 + 0x20) ^
		//            *(byte *)(lVar21 + (ulong)(uStack0000000000000050 & 0xff) + 0x20);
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

	// RVA: 0x758780
	private EndpointDetails CreateEndPointDetails(string endpointId, AndroidJavaObject endpointInfo) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient.EndpointDiscoveryCallback$$CreateEndPointDetails @ 0x758780
		// // private EndpointDetails CreateEndPointDetails(string endpointId, AndroidJavaObject endpointInfo) { }
		//
		// void FUN_00758780(undefined8 param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,param_2,0);
		// }
	}
}
