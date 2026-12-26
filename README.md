# Mobile Kick — hasil decompile total APK

Repo ini berisi hasil bongkar/decompile total APK **Mobile Kick**
(`com.rasugames.mk` v1.0.29, Unity IL2CPP), bukan source code asli developer.

## Isi

- `sources-java/` — Java hasil jadx dari dex.
- `apktool/` — smali, resources, assets, manifest hasil apktool.
- `il2cpp/` — dump IL2CPP (`dump.cs` kerangka C# + pseudocode method game).
- `native-analysis/` — pseudocode Ghidra semua lib native (.so).
- `reconstructed-source/` — rekonstruksi source C# dari dump + pseudocode.
- `inventory/`, `rea-evidence/`, `logs/`, `original/` — inventaris, bukti
  inspeksi, log, dan APK asli.
- `README-decompile.md` — rincian paket bongkar total.

## Batas jujur

Bukan source asli persis developer: nama hasil R8 dan komentar asli hilang.
C# adalah kerangka `dump.cs` + pseudocode, bukan file `.cs` asli.
Native adalah pseudocode Ghidra, bukan C/C++ asli.
