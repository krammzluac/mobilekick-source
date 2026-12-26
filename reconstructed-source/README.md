# Mobile Kick — Rekonstruksi Source Code (dari IL2CPP)

Game: `com.rasugames.mk` v1.0.29 (versionCode 29), Unity IL2CPP, arm64-v8a + armeabi-v7a.
Paket ini hasil bongkar/rekonstruksi dari hasil decompile yang sudah ada
(`dump.cs` Il2CppDumper + pseudocode Ghidra `libil2cpp` arm64), bukan dari
source project developer.

## Batas jujur (baca dulu)

- Ini **rekonstruksi**, BUKAN source asli persis developer. Komentar, nama
  variabel lokal, urutan/formatting source asli, scene, prefab, dan asset
  Unity tidak tersimpan di APK sebagai source dan tidak bisa dipulihkan persis.
- Signature class/field/method diambil dari metadata IL2CPP (`dump.cs`),
  jadi nama type/method/field adalah nama asli yang terbaca dari metadata.
- Body method adalah **pseudocode C hasil Ghidra** (arm64) yang ditempel
  sebagai komentar di dalam method C#-nya, ditandai `[PSEUDOCODE ...]`.
  Itu bukan C# yang bisa langsung di-compile; untuk membaca logikanya.
- Method bertanda `[STUB]` tidak punya body: 78 method RVA -1
  (generic/abstract/interface, tidak ada body native tunggal).
- Nested type dan type compiler-generated (`<>c`, `<>c__DisplayClass...`,
  state machine iterator) ditulis apa adanya dari dump, satu file per type,
  jadi pohon ini untuk dibaca/dipelajari, bukan project Unity siap build.
- Belum dites di HP; tidak ada klaim jalan.

## Isi paket

- `Assembly-CSharp/Game/` — 376 type kode game developer (namespace global):
  gameplay, menu, data, liga/grup, iklan/IAP sisi game.
- `Assembly-CSharp/ThirdPartyEmbedded/` — 95 type pihak ketiga yang ikut
  ter-compile di Assembly-CSharp, dipisah dari kode game:
  `GooglePlayGames/` (88, plugin Google Play Games), `SimpleJSON/` (7).
- `Assembly-CSharp-firstpass/` — 23 type sample Unity (IAP demo/listener,
  efek partikel UnityStandardAssets), bukan kode inti game.
- `_CompilerGenerated/` — 4 type `<Module>`/`<PrivateImplementationDetails>`.
- `AndroidJava/` — 32 file Java sisi Android yang relevan: launcher
  `com/unity3d/player/UnityPlayerActivity.java` (activity MAIN/LAUNCHER di
  AndroidManifest), `com/rasugames/mk/R.java`, dan bridge Google Play Games
  `com/google/games/bridge/*.java`.
- `INDEX.tsv` — peta TypeDefIndex → assembly → namespace → type → file.
- `_build-summary.json` — angka hasil pembangunan paket ini.

Total: 498 file `.cs`, 32 file `.java`. Method C# terpetakan:
2.730 dari 2.808 method berbody pseudocode Ghidra, 78 stub RVA -1.
Catatan: 22 method `DECOMPILE FAILED` pada paket decompile sebelumnya adalah
method Bitverse GUI (pihak ketiga, `BitWindow`/`BitWebImage`/`GUIHelper`/
`TooltipManager`), jadi tidak masuk pohon source game ini. Method game yang
sebelumnya belum terpetakan (1.505 alamat unik) didecompile ulang dengan
Ghidra dari proyek `libil2cpp` arm64 yang sudah ada pada 2026-12-26,
hasilnya ok semua (fail 0).

## Yang dipisahkan / tidak dimasukkan

44 assembly lain di dump.cs adalah engine/framework/SDK, bukan kode game,
dan tidak dimasukkan sebagai source: mscorlib, System.*, Mono.Security,
UnityEngine.* (CoreModule, Physics, UI, Purchasing, Advertisements, dll),
netstandard, Apple*, FacebookStore, Stores (Unity IAP store), winrt,
Bitverse.Unity.Gui (library GUI pihak ketiga yang dipakai menu game),
Purchasing.Common, Security. Daftar lengkap + TypeDefIndex awalnya ada di
`_build-summary.json` (`assemblies_excluded`).

## Peta arsitektur game (dari bukti nama type/field/method di metadata)

- **Inti pertandingan**: `Game` (48 method, 45 field) dengan turunan
  `Game1` dan `Game2`; `Level`/`Level1`; `Ball` (bola, collider, suara
  tendangan/tiang/peluit); `BaseObject` → `MotionController` →
  `BasePlayerController` → `PlayerController` dan `GkController`
  (kiper); `GridController`/`GridRow`, `CameraController`/`RobotCam`,
  `StadiumController`, `AudienceController`/`Crowd`, `TargetController`,
  `Area`, `BlockController`.
- **Data & progres**: `DataManager`, `DataFile`, `Serializer`, `GameData`/
  `FMGameData`/`HSGameData`, `DataOrg`/`DataTeam`/`DataPlayer`/
  `DataMatch`/`DataSquad`/`DataTable`, `League`, `GroupManager`, `Rival`,
  `Score`, `Settings`, `ShopData`, `User`, `App`, `Org`.
- **Menu/UI** (nama menu berbahasa Turki, turunan `BaseGUIMenu`):
  `Menu`, `Menu_Ana`, `Menu_Oyun`/`Menu_Oyun2`, `Menu_Gruplar`,
  `Menu_Lig`, `Menu_Turnuva`, `Menu_MacBaslat`, `Menu_MacSonu`,
  `Menu_TakimSec`, `Menu_Oyuncular`, `Menu_HizliMac`, `Menu_Shop`,
  `Menu_Login`, `Board`, `Dialog`, `Loading`, `NavBar`, dll.
  UI-nya memakai library Bitverse GUI (dipisahkan, lihat di atas).
- **Monetisasi & layanan**: `Ads`/`AdsZone` (Unity Ads), `Purchaser`
  (Unity IAP, `IStoreListener`), `GPGSIds` + plugin Google Play Games
  (leaderboard/achievement), `Trans`/`JQ`/`Geom` (utilitas).
- **Enum game**: `TeamType`, `Zone`, `Phase`, `GameMode`, `MatchMode`,
  `Shooter`, `ShotState`, `BallTouchAction`, `UniformColor`, `SkinColor`,
  `HairColor`, `Weather`, `GameLevel`, `GraphicLevel`, dll.

## Cara baca

1. Mulai dari `Assembly-CSharp/Game/Game.cs`, `Ball.cs`,
   `BasePlayerController.cs`, lalu menu di `Menu_*.cs`.
2. Di tiap method, baris `// RVA: 0x...` adalah alamat native-nya di
   `libil2cpp.so` arm64; pseudocode Ghidra-nya ada di komentar di bawah
   signature. Nama fungsi `FUN_00xxxxxx` adalah alamat fungsi lain yang
   dipanggil (sering method IL2CPP lain; cocokkan RVA-nya di `INDEX.tsv`/
   dump untuk tahu method apa).
3. Field punya komentar offset (`// 0x58` dst) dari metadata — berguna
   untuk mencocokkan akses field di pseudocode (`param_1 + 0x58`).
