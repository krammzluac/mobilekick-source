# Mobile Kick — paket bongkar total

APK: `com.rasugames.mk` v1.0.29 (versionCode 29), minSdk 19, targetSdk 30,
arsitektur arm64-v8a + armeabi-v7a, Unity IL2CPP.
File asli: `original/com.rasugames.mk_1.0.29.apk`, 43.668.913 byte,
SHA-256 `0d1f2dcea3aabde9b51b7294ad80200d7f1c9daf21f3620a3df87f0f971b7def`,
MD5 `9743c7bb40621722cf1cafde4c31e0cf`, 581 entri ZIP.

## Isi paket

- `inventory/` — inventaris 581 entri APK (nama + ukuran cocok persis ZIP),
  komponen, dan URL yang ditemukan.
- `rea-evidence/` — bukti REA inspect Android package + signature APK.
- `sources-java/` — 2.718 file Java hasil jadx (2.375 class, 3 error jadx).
- `resources/` — 685 file resources hasil jadx.
- `apktool/` — hasil apktool lengkap: 4.179 smali, 191 res, 478 assets,
  6 lib native, manifest ter-decode (total 4.860 file).
- `il2cpp/` — dump IL2CPP: `output/dump.cs` (6.240.211 byte, 4.261 type,
  46 assembly), il2cpp.h, script.json, stringliteral.json, 47 DummyDll,
  methods.tsv 38.154 baris, game-methods.tsv 2.298 baris, dan
  `MobileKick-game-decompiled.c` pseudocode 2.276/2.298 method game
  (22 fail) dari Ghidra.
- `native-analysis/` — pseudocode Ghidra semua 6 lib native + strings/symbols:
  - libmain arm64-v8a: 25 ok / 0 fail
  - libmain armeabi-v7a: 132 ok / 0 fail
  - libil2cpp arm64-v8a: 53.333 ok / 1 fail
  - libil2cpp armeabi-v7a: 37.726 ok / 3 fail
  - libunity arm64-v8a: 40.699 ok / 6 fail
  - libunity armeabi-v7a: 33.441 ok / 51 fail
- `ghidra-scripts/` — script Ghidra yang dipakai.
- `logs/` — log jadx, apktool, Il2CppDumper, dan Ghidra.
- `original/` — APK asli apa adanya.

## Batas jujur

Hasil decompile ini BUKAN source asli persis developer. Nama hasil R8 dan
komentar asli hilang. Native adalah pseudocode Ghidra, bukan C/C++ asli.
C# IL2CPP adalah kerangka dump.cs + pseudocode method, bukan .cs asli.
Belum dites install/jalan di HP.
