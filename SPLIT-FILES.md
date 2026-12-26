# File besar yang dipecah (split)

GitHub Git Data API menolak blob file-file berikut karena terlalu besar,
jadi isinya dipecah menjadi `.partNN` 19 MB. Gabungkan kembali dengan:
`cat <file>.part* > <file>` lalu verifikasi SHA-256 di bawah.

- `apktool/lib/arm64-v8a/libil2cpp.so` — 20679928 byte, SHA-256 `bfde5f53f7a23cf884785789c40b222c2272e07a541d3232b1c22b8e9167890b`, 2 part
- `il2cpp/libil2cpp.so` — 20679928 byte, SHA-256 `bfde5f53f7a23cf884785789c40b222c2272e07a541d3232b1c22b8e9167890b`, 2 part
- `native-analysis/libil2cpp-arm64-v8a-decompiled.c` — 55554789 byte, SHA-256 `4738a14d0c12172f968dbf1fcb22f2c9aa210a363e8b9a204310a5642e26ea04`, 3 part
- `native-analysis/libil2cpp-armeabi-v7a-decompiled.c` — 50294319 byte, SHA-256 `d035d60148db934f0ce03523535799979b5a6221261e2e1d0ebd812fa9a6e6a7`, 3 part
- `native-analysis/libunity-arm64-v8a-decompiled.c` — 85917268 byte, SHA-256 `6b2215ed618072f4fdd564983d5393894ace30ffbdde5b461e55256891e35de5`, 5 part
- `native-analysis/libunity-armeabi-v7a-decompiled.c` — 68736785 byte, SHA-256 `e5e32bf007a34df932bc9def3f2d91c93d1c95c4b74360b57b0b0677a313a4a5`, 4 part
- `original/com.rasugames.mk_1.0.29.apk` — 43668913 byte, SHA-256 `0d1f2dcea3aabde9b51b7294ad80200d7f1c9daf21f3620a3df87f0f971b7def`, 3 part
- `resources/lib/arm64-v8a/libil2cpp.so` — 20679928 byte, SHA-256 `bfde5f53f7a23cf884785789c40b222c2272e07a541d3232b1c22b8e9167890b`, 2 part
