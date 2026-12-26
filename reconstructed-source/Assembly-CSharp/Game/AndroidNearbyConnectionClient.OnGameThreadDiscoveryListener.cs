// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4049 | Namespace: (global) | Type: AndroidNearbyConnectionClient.OnGameThreadDiscoveryListener
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

private class AndroidNearbyConnectionClient.OnGameThreadDiscoveryListener : IDiscoveryListener
{
	// Fields
	private readonly IDiscoveryListener mListener; // 0x10

	// Methods

	// RVA: 0x756A0C
	public void .ctor(IDiscoveryListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient.OnGameThreadDiscoveryListener$$.ctor @ 0x756A0C
		// // public void .ctor(IDiscoveryListener listener) { }
		//
		// void FUN_00756a0c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x75893C
	public void OnEndpointFound(EndpointDetails discoveredEndpoint) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient.OnGameThreadDiscoveryListener$$OnEndpointFound @ 0x75893C
		// // public void OnEndpointFound(EndpointDetails discoveredEndpoint) { }
		//
		// void FUN_0075893c(void)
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
		//   long unaff_x19;
		//   long lVar11;
		//   long lVar12;
		//   long lVar13;
		//   long lVar14;
		//   long lVar15;
		//   long lVar16;
		//   long lVar17;
		//   long lVar18;
		//   undefined4 *puVar19;
		//   uint uVar20;
		//   long unaff_x21;
		//   ulong uVar21;
		//   uint unaff_w22;
		//   long *unaff_x23;
		//   long lVar22;
		//   ulong unaff_x24;
		//   uint unaff_w25;
		//   uint uVar23;
		//   long lVar24;
		//   uint unaff_w26;
		//   long lVar25;
		//   long lVar26;
		//   uint uVar27;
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
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1d) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar11 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   uStack0000000000000044 = *(uint *)(in_stack_00000058 + 0x90);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar21 = unaff_x24 >> 0x18 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= (uint)uVar21) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar27 = unaff_w26 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar27) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   uStack000000000000003c = *(uint *)(lVar12 + (ulong)uVar27 * 4 + 0x20);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar27 = unaff_w28 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar27) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar12 + 0x18) <= (unaff_w22 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1e) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   uStack0000000000000034 = *(uint *)(in_stack_00000058 + 0x94);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= unaff_w26 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   uStack000000000000002c = *(uint *)(lVar14 + (ulong)(unaff_w26 >> 0x18) * 4 + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar20 = unaff_w28 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar20) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar23 = unaff_w22 >> 8 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar23) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   uStack0000000000000024 = *(uint *)(lVar14 + (ulong)uVar23 * 4 + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar23 = (uint)unaff_x24 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar23) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uStack000000000000001c = *(uint *)(lVar16 + (ulong)uVar23 * 4 + 0x20);
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x1f) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x18);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= unaff_w28 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar16 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x20);
		//   if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar23 = unaff_w22 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar23) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x28);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = (uint)unaff_x24 >> 8 & 0xff;
		//   if (*(uint *)(lVar17 + 0x18) <= uVar3) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*unaff_x23 + 0xb8) + 0x30);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= (unaff_w26 & 0xff)) {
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
		//   uVar2 = unaff_w25 ^ uStack000000000000004c ^ uStack0000000000000048 ^
		//           *(uint *)(unaff_x19 + unaff_x21 * 4 + 0x20) ^ uStack0000000000000044;
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar24 + 0x18) <= uVar2 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar27 = uStack000000000000003c ^ *(uint *)(lVar11 + uVar21 * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)uVar27 * 4 + 0x20) ^
		//            *(uint *)(lVar12 + (ulong)(unaff_w22 & 0xff) * 4 + 0x20) ^ uStack0000000000000034;
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar27 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar25 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar20 = *(uint *)(lVar15 + (ulong)uVar20 * 4 + 0x20) ^ uStack000000000000002c ^
		//            uStack0000000000000024 ^ uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0x98);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar20 >> 8 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar5) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uVar23 = *(uint *)(lVar16 + (ulong)uVar23 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(unaff_w28 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar17 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(unaff_w26 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0x9c);
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000044 = *(uint *)(lVar11 + (ulong)uVar5 * 4 + 0x20);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar12 + 0x18) <= (uVar23 & 0xff)) {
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
		//   if (*(uint *)(lVar11 + 0x18) <= uVar27 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack000000000000003c = *(uint *)(lVar11 + (ulong)(uVar27 >> 0x18) * 4 + 0x20);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar20 >> 0x10 & 0xff;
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
		//   uVar5 = uVar23 >> 8 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar5) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000034 = *(uint *)(lVar11 + (ulong)uVar5 * 4 + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar2 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uStack000000000000002c = *(uint *)(lVar14 + (ulong)(uVar2 & 0xff) * 4 + 0x20);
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
		//   if (*(uint *)(lVar11 + 0x18) <= uVar20 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar23 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar14 + 0x18) <= uVar5) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uStack0000000000000024 = *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar2 >> 8 & 0xff;
		//   if (*(uint *)(lVar15 + 0x18) <= uVar5) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar14 + 0x18) <= (uVar27 & 0xff)) {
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
		//   if (*(uint *)(lVar16 + 0x18) <= uVar23 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000014 = *(uint *)(lVar16 + (ulong)(uVar23 >> 0x18) * 4 + 0x20);
		//   if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = uVar2 >> 0x10 & 0xff;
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
		//   uVar7 = uVar27 >> 8 & 0xff;
		//   if (*(uint *)(lVar16 + 0x18) <= uVar7) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar22 + 0x18) <= (uVar20 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) < 0x24) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uVar23 = *(uint *)(lVar25 + (ulong)uVar4 * 4 + 0x20) ^
		//            *(uint *)(lVar24 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^ uStack0000000000000044 ^
		//            *(uint *)(lVar12 + (ulong)(uVar23 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xa0);
		//   lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar12 + 0x18) <= uVar23 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uVar3 = *(uint *)(lVar13 + (ulong)uVar3 * 4 + 0x20) ^ uStack000000000000003c ^
		//           uStack0000000000000034 ^ uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xa4);
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar3 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   uVar27 = uStack0000000000000024 ^ *(uint *)(lVar11 + (ulong)(uVar20 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^ uStack000000000000001c;
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar27 >> 8 & 0xff;
		//   if (*(uint *)(lVar13 + 0x18) <= uVar4) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   uStack0000000000000044 = *(uint *)(lVar13 + (ulong)uVar4 * 4 + 0x20);
		//   uVar20 = *(uint *)(lVar17 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000014 ^
		//            *(uint *)(lVar16 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)(uVar20 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xac);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= (uVar20 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   uStack000000000000003c = *(uint *)(lVar11 + (ulong)(uVar20 & 0xff) * 4 + 0x20);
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
		//   if (*(uint *)(lVar11 + 0x18) <= uVar3 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = uVar27 >> 0x10 & 0xff;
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
		//   uVar4 = uVar20 >> 8 & 0xff;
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
		//   if (*(uint *)(lVar13 + 0x18) <= uVar27 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//   uStack0000000000000024 = *(uint *)(lVar13 + (ulong)(uVar27 >> 0x18) * 4 + 0x20);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = uVar20 >> 0x10 & 0xff;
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
		//   if (*(uint *)(lVar16 + 0x18) <= (uVar3 & 0xff)) {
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
		//   if (*(uint *)(lVar13 + 0x18) <= uVar20 >> 0x18) {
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
		//   lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = uVar3 >> 8 & 0xff;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar7) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar25 + 0x18) <= (uVar27 & 0xff)) {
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
		//        *(uint *)(lVar24 + (ulong)uVar2 * 4 + 0x20) ^
		//        *(uint *)(lVar12 + (ulong)(uVar23 >> 0x18) * 4 + 0x20) ^ uStack0000000000000044 ^
		//        uStack000000000000003c ^ *(uint *)(in_stack_00000058 + 0xb0);
		//   uVar23 = uStack0000000000000034 ^ *(uint *)(lVar11 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar14 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000002c ^
		//            *(uint *)(in_stack_00000058 + 0xb4);
		//   uVar3 = *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20) ^ uStack0000000000000024 ^
		//           uStack000000000000001c ^ *(uint *)(lVar16 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//           uStack0000000000000014;
		//   uVar27 = *(uint *)(lVar17 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)(uVar20 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar22 + (ulong)uVar7 * 4 + 0x20) ^
		//            *(uint *)(lVar25 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^
		//            *(uint *)(in_stack_00000058 + 0xbc);
		//   if (*(int *)(_uStack0000000000000050 + 100) < 0xb) {
		//     lVar11 = 0x28;
		//     uStack0000000000000050 = uVar3;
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
		//     uVar20 = uVar23 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar20) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar13 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x28);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar3 >> 8 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar2) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x30);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar14 + 0x18) <= (uVar27 & 0xff)) {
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
		//     if (*(uint *)(lVar15 + 0x18) <= uVar23 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar16 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x20);
		//     uStack000000000000003c = *(uint *)(lVar15 + (ulong)(uVar23 >> 0x18) * 4 + 0x20);
		//     if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar3 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar16 + 0x18) <= uVar4) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x28);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar27 >> 8 & 0xff;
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
		//     if (*(uint *)(lVar15 + 0x18) <= uVar3 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x20);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar27 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar17 + 0x18) <= uVar5) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar22 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x28);
		//     uStack0000000000000024 = *(uint *)(lVar17 + (ulong)uVar5 * 4 + 0x20);
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uStack000000000000004c >> 8 & 0xff;
		//     if (*(uint *)(lVar22 + 0x18) <= uVar5) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x30);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar17 + 0x18) <= (uVar23 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2b) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar24 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x18);
		//     uStack000000000000001c = *(uint *)(in_stack_00000058 + 200);
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar24 + 0x18) <= uVar27 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar25 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x20);
		//     uStack0000000000000014 = *(uint *)(lVar24 + (ulong)(uVar27 >> 0x18) * 4 + 0x20);
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uStack000000000000004c >> 0x10 & 0xff;
		//     if (*(uint *)(lVar25 + 0x18) <= uVar6) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar24 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x28);
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar23 >> 8 & 0xff;
		//     if (*(uint *)(lVar24 + 0x18) <= uVar7) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar18 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 0x30);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= (uVar3 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(in_stack_00000058 + 0x18) < 0x2c) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar26 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//     uVar27 = *(uint *)(lVar12 + (ulong)uVar20 * 4 + 0x20) ^
		//              *(uint *)(lVar11 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar13 + (ulong)uVar2 * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^ uStack0000000000000044;
		//     if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar26 + 0x18) <= uVar27 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uVar20 = *(uint *)(lVar16 + (ulong)uVar4 * 4 + 0x20) ^ uStack000000000000003c ^
		//              uStack0000000000000034 ^ uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xc4);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = uVar20 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar11 + 0x18) <= uVar2) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uVar4 = uStack0000000000000024 ^ *(uint *)(lVar15 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//             *(uint *)(lVar22 + (ulong)uVar5 * 4 + 0x20) ^
		//             *(uint *)(lVar17 + (ulong)(uVar23 & 0xff) * 4 + 0x20) ^ uStack000000000000001c;
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar23 = uVar4 >> 8 & 0xff;
		//     if (*(uint *)(lVar12 + 0x18) <= uVar23) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     uVar3 = *(uint *)(lVar25 + (ulong)uVar6 * 4 + 0x20) ^ uStack0000000000000014 ^
		//             *(uint *)(lVar24 + (ulong)uVar7 * 4 + 0x20) ^
		//             *(uint *)(lVar18 + (ulong)(uVar3 & 0xff) * 4 + 0x20) ^
		//             *(uint *)(in_stack_00000058 + 0xcc);
		//     lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     uStack0000000000000044 = *(uint *)(lVar12 + (ulong)uVar23 * 4 + 0x20);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= (uVar3 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     uStack000000000000003c = *(uint *)(lVar13 + (ulong)(uVar3 & 0xff) * 4 + 0x20);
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
		//     if (*(uint *)(lVar12 + 0x18) <= uVar20 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar23 = uVar4 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar13 + 0x18) <= uVar23) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     uStack0000000000000034 = *(uint *)(lVar13 + (ulong)uVar23 * 4 + 0x20);
		//     if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar23 = uVar3 >> 8 & 0xff;
		//     if (*(uint *)(lVar14 + 0x18) <= uVar23) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar13 + 0x18) <= (uVar27 & 0xff)) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     uStack000000000000002c = *(uint *)(lVar13 + (ulong)(uVar27 & 0xff) * 4 + 0x20);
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
		//     if (*(uint *)(lVar13 + 0x18) <= uVar4 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     uStack0000000000000024 = *(uint *)(lVar13 + (ulong)(uVar4 >> 0x18) * 4 + 0x20);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = uVar3 >> 0x10 & 0xff;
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
		//     uVar6 = uVar27 >> 8 & 0xff;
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
		//     if (*(uint *)(lVar16 + 0x18) <= (uVar20 & 0xff)) {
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
		//     if (*(uint *)(lVar13 + 0x18) <= uVar3 >> 0x18) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar17 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//     if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = uVar27 >> 0x10 & 0xff;
		//     if (*(uint *)(lVar17 + 0x18) <= uVar6) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//     if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = uVar20 >> 8 & 0xff;
		//     if (*(uint *)(lVar22 + 0x18) <= uVar7) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar24 + 0x18) <= (uVar4 & 0xff)) {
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
		//          *(uint *)(lVar11 + (ulong)uVar2 * 4 + 0x20) ^
		//          *(uint *)(lVar26 + (ulong)(uVar27 >> 0x18) * 4 + 0x20) ^ uStack0000000000000044 ^
		//          uStack000000000000003c ^ *(uint *)(in_stack_00000058 + 0xd0);
		//     piVar1 = (int *)(_uStack0000000000000050 + 100);
		//     uVar23 = uStack0000000000000034 ^ *(uint *)(lVar12 + (ulong)(uVar20 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar14 + (ulong)uVar23 * 4 + 0x20) ^ uStack000000000000002c ^
		//              *(uint *)(in_stack_00000058 + 0xd4);
		//     uStack0000000000000050 =
		//          *(uint *)(lVar15 + (ulong)uVar5 * 4 + 0x20) ^ uStack0000000000000024 ^
		//          uStack000000000000001c ^ *(uint *)(lVar16 + (ulong)(uVar20 & 0xff) * 4 + 0x20) ^
		//          uStack0000000000000014;
		//     uVar27 = *(uint *)(lVar17 + (ulong)uVar6 * 4 + 0x20) ^
		//              *(uint *)(lVar13 + (ulong)(uVar3 >> 0x18) * 4 + 0x20) ^
		//              *(uint *)(lVar22 + (ulong)uVar7 * 4 + 0x20) ^
		//              *(uint *)(lVar24 + (ulong)(uVar4 & 0xff) * 4 + 0x20) ^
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
		//       uVar20 = uVar23 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar12 + 0x18) <= uVar20) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uStack0000000000000050 >> 8 & 0xff;
		//       if (*(uint *)(lVar13 + 0x18) <= uVar3) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar14 + 0x18) <= (uVar27 & 0xff)) {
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
		//       if (*(uint *)(lVar15 + 0x18) <= uVar23 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       uStack0000000000000044 = *(uint *)(lVar15 + (ulong)(uVar23 >> 0x18) * 4 + 0x20);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = uStack0000000000000050 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar16 + 0x18) <= uVar2) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uVar27 >> 8 & 0xff;
		//       if (*(uint *)(lVar15 + 0x18) <= uVar4) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       uStack000000000000003c = *(uint *)(lVar15 + (ulong)uVar4 * 4 + 0x20);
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
		//       uVar4 = uVar27 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar4) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       uStack000000000000002c = *(uint *)(lVar17 + (ulong)uVar4 * 4 + 0x20);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = uStack000000000000004c >> 8 & 0xff;
		//       if (*(uint *)(lVar22 + 0x18) <= uVar4) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar17 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar17 + 0x18) <= (uVar23 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x33) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x18);
		//       uStack0000000000000024 = *(uint *)(in_stack_00000058 + 0xe8);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar24 + 0x18) <= uVar27 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar25 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x20);
		//       uStack000000000000001c = *(uint *)(lVar24 + (ulong)(uVar27 >> 0x18) * 4 + 0x20);
		//       if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uStack000000000000004c >> 0x10 & 0xff;
		//       if (*(uint *)(lVar25 + 0x18) <= uVar5) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x28);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar23 >> 8 & 0xff;
		//       if (*(uint *)(lVar24 + 0x18) <= uVar6) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar18 = *(long *)(*(long *)(*(long *)puVar9 + 0xb8) + 0x30);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar18 + 0x18) <= (uStack0000000000000050 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uVar2 = *(uint *)(lVar16 + (ulong)uVar2 * 4 + 0x20) ^ uStack0000000000000044;
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x34) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar16 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x18);
		//       uStack0000000000000044 = *(uint *)(in_stack_00000058 + 0xec);
		//       uVar27 = *(uint *)(lVar12 + (ulong)uVar20 * 4 + 0x20) ^
		//                *(uint *)(lVar11 + (ulong)(uStack000000000000004c >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar13 + (ulong)uVar3 * 4 + 0x20) ^
		//                *(uint *)(lVar14 + (ulong)(uVar27 & 0xff) * 4 + 0x20) ^
		//                *(uint *)(in_stack_00000058 + 0xe0);
		//       if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar16 + 0x18) <= uVar27 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar11 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uVar20 = uVar2 ^ uStack000000000000003c ^ uStack0000000000000034 ^
		//                *(uint *)(in_stack_00000058 + 0xe4);
		//       if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar20 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar11 + 0x18) <= uVar3) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar12 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       uVar2 = uStack000000000000002c ^
		//               *(uint *)(lVar15 + (ulong)(uStack0000000000000050 >> 0x18) * 4 + 0x20) ^
		//               *(uint *)(lVar22 + (ulong)uVar4 * 4 + 0x20) ^
		//               *(uint *)(lVar17 + (ulong)(uVar23 & 0xff) * 4 + 0x20) ^ uStack0000000000000024;
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar23 = uVar2 >> 8 & 0xff;
		//       if (*(uint *)(lVar12 + 0x18) <= uVar23) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar13 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uVar4 = *(uint *)(lVar25 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000001c ^
		//               *(uint *)(lVar24 + (ulong)uVar6 * 4 + 0x20) ^
		//               *(uint *)(lVar18 + (ulong)(uStack0000000000000050 & 0xff) * 4 + 0x20) ^
		//               uStack0000000000000044;
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar13 + 0x18) <= (uVar4 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uStack0000000000000044 = *(uint *)(lVar13 + (ulong)(uVar4 & 0xff) * 4 + 0x20);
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
		//       if (*(uint *)(lVar13 + 0x18) <= uVar20 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar14 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       uStack000000000000003c = *(uint *)(lVar13 + (ulong)(uVar20 >> 0x18) * 4 + 0x20);
		//       if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = uVar2 >> 0x10 & 0xff;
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
		//       uVar6 = uVar4 >> 8 & 0xff;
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
		//       if (*(uint *)(lVar15 + 0x18) <= (uVar27 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uStack000000000000002c = *(uint *)(lVar15 + (ulong)(uVar27 & 0xff) * 4 + 0x20);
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
		//       if (*(uint *)(lVar13 + 0x18) <= uVar2 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar15 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = uVar4 >> 0x10 & 0xff;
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
		//       uVar7 = uVar27 >> 8 & 0xff;
		//       if (*(uint *)(lVar17 + 0x18) <= uVar7) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       uStack0000000000000024 = *(uint *)(lVar17 + (ulong)uVar7 * 4 + 0x20);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar22 + 0x18) <= (uVar20 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uStack000000000000001c = *(uint *)(lVar22 + (ulong)(uVar20 & 0xff) * 4 + 0x20);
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
		//       if (*(uint *)(lVar17 + 0x18) <= uVar4 >> 0x18) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar22 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x20);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = uVar27 >> 0x10 & 0xff;
		//       if (*(uint *)(lVar22 + 0x18) <= uVar7) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar24 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x28);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar20 = uVar20 >> 8 & 0xff;
		//       if (*(uint *)(lVar24 + 0x18) <= uVar20) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar25 = *(long *)(*(long *)(*(long *)PTR_DAT_0143e410 + 0xb8) + 0x30);
		//       if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar25 + 0x18) <= (uVar2 & 0xff)) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       uStack000000000000004c =
		//            *(uint *)(lVar11 + (ulong)uVar3 * 4 + 0x20) ^
		//            *(uint *)(lVar16 + (ulong)(uVar27 >> 0x18) * 4 + 0x20) ^
		//            *(uint *)(lVar12 + (ulong)uVar23 * 4 + 0x20) ^ uStack0000000000000044 ^
		//            *(uint *)(in_stack_00000058 + 0xf0);
		//       uVar23 = *(uint *)(lVar14 + (ulong)uVar5 * 4 + 0x20) ^ uStack000000000000003c ^
		//                uStack0000000000000034 ^ uStack000000000000002c ^ *(uint *)(in_stack_00000058 + 0xf4)
		//       ;
		//       uStack0000000000000050 =
		//            *(uint *)(lVar15 + (ulong)uVar6 * 4 + 0x20) ^
		//            *(uint *)(lVar13 + (ulong)(uVar2 >> 0x18) * 4 + 0x20) ^ uStack0000000000000024 ^
		//            uStack000000000000001c ^ *(uint *)(in_stack_00000058 + 0xf8);
		//       if (*(uint *)(in_stack_00000058 + 0x18) < 0x38) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar11 = 0x38;
		//       uVar27 = *(uint *)(lVar22 + (ulong)uVar7 * 4 + 0x20) ^
		//                *(uint *)(lVar17 + (ulong)(uVar4 >> 0x18) * 4 + 0x20) ^
		//                *(uint *)(lVar24 + (ulong)uVar20 * 4 + 0x20) ^
		//                *(uint *)(lVar25 + (ulong)(uVar2 & 0xff) * 4 + 0x20) ^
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
		//   uVar20 = (uint)lVar11;
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar20) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar11 = in_stack_00000058 + lVar11 * 4;
		//   puVar19 = (undefined4 *)(lVar11 + 0x20);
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
		//        (byte)((uint)*puVar19 >> 0x18);
		//   lVar12 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uVar23 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar12 + 0x18) <= uVar3) {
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
		//        (byte)*(undefined2 *)(lVar11 + 0x22) ^ *(byte *)(lVar12 + (ulong)uVar3 + 0x20);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = uStack0000000000000050 >> 8 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar3) {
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
		//        *(byte *)(lVar11 + (ulong)uVar3 + 0x20) ^ (byte)((uint)*puVar19 >> 8);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= (uVar27 & 0xff)) {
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
		//        (byte)*puVar19 ^ *(byte *)(lVar11 + (ulong)(uVar27 & 0xff) + 0x20);
		//   uVar3 = uVar20 | 1;
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= uVar23 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = in_stack_00000058 + (ulong)uVar3 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 5) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x24) =
		//        *(byte *)(lVar12 + 0x23) ^ *(byte *)(lVar11 + (ulong)(uVar23 >> 0x18) + 0x20);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uStack0000000000000050 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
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
		//        (byte)*(undefined2 *)(lVar12 + 0x22) ^ *(byte *)(lVar11 + (ulong)uVar2 + 0x20);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uVar27 >> 8 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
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
		//        *(byte *)(lVar11 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar12 + 0x20) >> 8);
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
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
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
		//   uVar3 = uVar3 + 1;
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
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = in_stack_00000058 + (ulong)uVar3 * 4;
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
		//   uVar2 = uVar27 >> 0x10 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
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
		//        (byte)*(undefined2 *)(lVar12 + 0x22) ^ *(byte *)(lVar11 + (ulong)uVar2 + 0x20);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = uStack000000000000004c >> 8 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar2) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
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
		//        *(byte *)(lVar11 + (ulong)uVar2 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar12 + 0x20) >> 8);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= (uVar23 & 0xff)) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar3) {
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
		//        (byte)*(undefined4 *)(lVar12 + 0x20) ^ *(byte *)(lVar11 + (ulong)(uVar23 & 0xff) + 0x20);
		//   uVar20 = uVar20 | 3;
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar11 + 0x18) <= uVar27 >> 0x18) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(in_stack_00000058 + 0x18) <= uVar20) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   lVar12 = in_stack_00000058 + (ulong)uVar20 * 4;
		//   if (*(uint *)(in_stack_00000008 + 0x18) < 0xd) {
		//     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   *(byte *)(in_stack_00000008 + 0x2c) =
		//        *(byte *)(lVar12 + 0x23) ^ *(byte *)(lVar11 + (ulong)(uVar27 >> 0x18) + 0x20);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar27 = uStack000000000000004c >> 0x10 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar27) {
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
		//        (byte)*(undefined2 *)(lVar12 + 0x22) ^ *(byte *)(lVar11 + (ulong)uVar27 + 0x20);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar27 = uVar23 >> 8 & 0xff;
		//   if (*(uint *)(lVar11 + 0x18) <= uVar27) {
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
		//        *(byte *)(lVar11 + (ulong)uVar27 + 0x20) ^ (byte)((uint)*(undefined4 *)(lVar12 + 0x20) >> 8);
		//   lVar11 = *(long *)(*(long *)(*(long *)puVar8 + 0xb8) + 8);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uStack0000000000000050 & 0xff) < *(uint *)(lVar11 + 0x18)) {
		//     if (*(uint *)(in_stack_00000058 + 0x18) <= uVar20) {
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

	// RVA: 0x758A68
	public void OnEndpointLost(string lostEndpointId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidNearbyConnectionClient.OnGameThreadDiscoveryListener$$OnEndpointLost @ 0x758A68
		// // public void OnEndpointLost(string lostEndpointId) { }
		//
		// void FUN_00758a68(undefined8 param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,param_2,0);
		// }
	}
}
