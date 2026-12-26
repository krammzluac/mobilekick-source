// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4222 | Namespace: SimpleJSON | Type: JSONNode
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace SimpleJSON
{
[DefaultMemberAttribute]
public class JSONNode
{
	// Properties
	public virtual JSONNode Item { get; set; }
	public virtual JSONNode Item { get; set; }
	public virtual string Value { get; set; }
	public virtual int Count { get; }
	public virtual IEnumerable<JSONNode> Childs { get; }
	public IEnumerable<JSONNode> DeepChilds { get; }
	public virtual int AsInt { get; set; }
	public virtual float AsFloat { get; set; }
	public virtual double AsDouble { get; set; }
	public virtual bool AsBool { get; set; }
	public virtual JSONArray AsArray { get; }
	public virtual JSONClass AsObject { get; }

	// Methods

	// RVA: 0xA04AB4
	public virtual void Add(string aKey, JSONNode aItem) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$Add @ 0xA04AB4
		// // public virtual void Add(string aKey, JSONNode aItem) { }
		//
		// undefined8
		// FUN_00a04ab4(ushort *param_1,long param_2,undefined8 param_3,uint *param_4,undefined1 *param_5)
		//
		// {
		//   int iVar1;
		//   bool bVar2;
		//   int in_w10;
		//   uint in_w11;
		//   int in_w12;
		//   uint in_w13;
		//   uint in_w14;
		//   ushort *in_x15;
		//   int iVar3;
		//   ushort *in_x16;
		//   ushort *puVar4;
		//   uint uVar5;
		//   uint in_w17;
		//
		//   do {
		//     puVar4 = in_x16;
		//     if (((9 < (in_w17 - 0x30 & 0xffff)) && (in_w17 != 0x2d)) && (in_w17 != 0x5f)) {
		//       if (0x19 < in_w17 - 0x41) {
		//         return 0;
		//       }
		//       *param_5 = (char)in_w12;
		//     }
		//     do {
		//       in_x16 = puVar4 + 1;
		//       if (in_x15 <= puVar4) {
		//         do {
		//           if (param_1 <= in_x16) {
		//             param_2 = (long)param_1 - param_2;
		//             if (param_2 < 0) {
		//               param_2 = param_2 + 1;
		//             }
		//             *param_4 = (uint)param_2 >> 1 & 0xffff;
		//             return 1;
		//           }
		//           in_x15 = in_x16;
		//           if (in_x16 < param_1) {
		//             iVar3 = 0;
		//             bVar2 = false;
		//             do {
		//               uVar5 = (uint)*in_x15;
		//               if (in_w10 < (int)(uint)*in_x15) {
		//                 if ((uVar5 == in_w13) || (uVar5 == in_w14)) break;
		//               }
		//               else if ((uVar5 == 0x2e) || (uVar5 == in_w11)) break;
		//               iVar1 = in_w12;
		//               if (0xff < uVar5) {
		//                 iVar1 = in_w12 + 1;
		//               }
		//               in_x15 = in_x15 + 1;
		//               iVar3 = iVar1 + iVar3;
		//               bVar2 = (bool)(bVar2 | 0x9f < uVar5);
		//             } while (in_x15 < param_1);
		//           }
		//           else {
		//             bVar2 = false;
		//             iVar3 = 0;
		//           }
		//           if (in_x16 == in_x15) {
		//             return 0;
		//           }
		//           iVar1 = iVar3 + 4;
		//           if (!bVar2) {
		//             iVar1 = iVar3;
		//           }
		//           if (0x3f < iVar1) {
		//             return 0;
		//           }
		//           puVar4 = in_x16 + 1;
		//           if (((*in_x16 < 0xa0) && (uVar5 = (uint)*in_x16, 0x19 < uVar5 - 0x61)) &&
		//              (9 < (uVar5 - 0x30 & 0xffff))) {
		//             if (0x19 < uVar5 - 0x41) {
		//               return 0;
		//             }
		//             *param_5 = (char)in_w12;
		//           }
		//           in_x16 = in_x16 + 2;
		//         } while (in_x15 <= puVar4);
		//       }
		//       in_w17 = (uint)*puVar4;
		//       puVar4 = in_x16;
		//     } while ((0x9f < in_w17) || (in_w17 - 0x61 < 0x1a));
		//   } while( true );
		// }
	}

	// RVA: 0xA04AB8
	public virtual JSONNode get_Item(int aIndex) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$get_Item @ 0xA04AB8
		// // public virtual JSONNode get_Item(int aIndex) { }
		//
		// undefined8
		// FUN_00a04ab8(ushort *param_1,long param_2,undefined8 param_3,uint *param_4,undefined1 *param_5)
		//
		// {
		//   int iVar1;
		//   bool bVar2;
		//   uint in_w9;
		//   int in_w10;
		//   uint in_w11;
		//   int in_w12;
		//   uint in_w13;
		//   uint in_w14;
		//   ushort *in_x15;
		//   int iVar3;
		//   ushort *in_x16;
		//   ushort *puVar4;
		//   uint uVar5;
		//   uint in_w17;
		//
		//   do {
		//     puVar4 = in_x16;
		//     if (((9 < (in_w9 & 0xffff)) && (in_w17 != 0x2d)) && (in_w17 != 0x5f)) {
		//       if (0x19 < in_w17 - 0x41) {
		//         return 0;
		//       }
		//       *param_5 = (char)in_w12;
		//     }
		//     do {
		//       in_x16 = puVar4 + 1;
		//       if (in_x15 <= puVar4) {
		//         do {
		//           if (param_1 <= in_x16) {
		//             param_2 = (long)param_1 - param_2;
		//             if (param_2 < 0) {
		//               param_2 = param_2 + 1;
		//             }
		//             *param_4 = (uint)param_2 >> 1 & 0xffff;
		//             return 1;
		//           }
		//           in_x15 = in_x16;
		//           if (in_x16 < param_1) {
		//             iVar3 = 0;
		//             bVar2 = false;
		//             do {
		//               uVar5 = (uint)*in_x15;
		//               if (in_w10 < (int)(uint)*in_x15) {
		//                 if ((uVar5 == in_w13) || (uVar5 == in_w14)) break;
		//               }
		//               else if ((uVar5 == 0x2e) || (uVar5 == in_w11)) break;
		//               iVar1 = in_w12;
		//               if (0xff < uVar5) {
		//                 iVar1 = in_w12 + 1;
		//               }
		//               in_x15 = in_x15 + 1;
		//               iVar3 = iVar1 + iVar3;
		//               bVar2 = (bool)(bVar2 | 0x9f < uVar5);
		//             } while (in_x15 < param_1);
		//           }
		//           else {
		//             bVar2 = false;
		//             iVar3 = 0;
		//           }
		//           if (in_x16 == in_x15) {
		//             return 0;
		//           }
		//           iVar1 = iVar3 + 4;
		//           if (!bVar2) {
		//             iVar1 = iVar3;
		//           }
		//           if (0x3f < iVar1) {
		//             return 0;
		//           }
		//           puVar4 = in_x16 + 1;
		//           if (((*in_x16 < 0xa0) && (uVar5 = (uint)*in_x16, 0x19 < uVar5 - 0x61)) &&
		//              (9 < (uVar5 - 0x30 & 0xffff))) {
		//             if (0x19 < uVar5 - 0x41) {
		//               return 0;
		//             }
		//             *param_5 = (char)in_w12;
		//           }
		//           in_x16 = in_x16 + 2;
		//         } while (in_x15 <= puVar4);
		//       }
		//       in_w17 = (uint)*puVar4;
		//       puVar4 = in_x16;
		//     } while ((0x9f < in_w17) || (in_w17 - 0x61 < 0x1a));
		//     in_w9 = in_w17 - 0x30;
		//   } while( true );
		// }
	}

	// RVA: 0xA04AC0
	public virtual void set_Item(int aIndex, JSONNode value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$set_Item @ 0xA04AC0
		// // public virtual void set_Item(int aIndex, JSONNode value) { }
		//
		// undefined8
		// FUN_00a04ac0(ushort *param_1,long param_2,undefined8 param_3,uint *param_4,undefined1 *param_5)
		//
		// {
		//   int iVar1;
		//   bool bVar2;
		//   undefined1 in_CY;
		//   int in_w10;
		//   uint in_w11;
		//   int in_w12;
		//   uint in_w13;
		//   uint in_w14;
		//   ushort *in_x15;
		//   int iVar3;
		//   ushort *in_x16;
		//   ushort *puVar4;
		//   uint uVar5;
		//   uint in_w17;
		//
		//   do {
		//     puVar4 = in_x16;
		//     if ((((bool)in_CY) && (in_w17 != 0x2d)) && (in_w17 != 0x5f)) {
		//       if (0x19 < in_w17 - 0x41) {
		//         return 0;
		//       }
		//       *param_5 = (char)in_w12;
		//     }
		//     do {
		//       in_x16 = puVar4 + 1;
		//       if (in_x15 <= puVar4) {
		//         do {
		//           if (param_1 <= in_x16) {
		//             param_2 = (long)param_1 - param_2;
		//             if (param_2 < 0) {
		//               param_2 = param_2 + 1;
		//             }
		//             *param_4 = (uint)param_2 >> 1 & 0xffff;
		//             return 1;
		//           }
		//           in_x15 = in_x16;
		//           if (in_x16 < param_1) {
		//             iVar3 = 0;
		//             bVar2 = false;
		//             do {
		//               uVar5 = (uint)*in_x15;
		//               if (in_w10 < (int)(uint)*in_x15) {
		//                 if ((uVar5 == in_w13) || (uVar5 == in_w14)) break;
		//               }
		//               else if ((uVar5 == 0x2e) || (uVar5 == in_w11)) break;
		//               iVar1 = in_w12;
		//               if (0xff < uVar5) {
		//                 iVar1 = in_w12 + 1;
		//               }
		//               in_x15 = in_x15 + 1;
		//               iVar3 = iVar1 + iVar3;
		//               bVar2 = (bool)(bVar2 | 0x9f < uVar5);
		//             } while (in_x15 < param_1);
		//           }
		//           else {
		//             bVar2 = false;
		//             iVar3 = 0;
		//           }
		//           if (in_x16 == in_x15) {
		//             return 0;
		//           }
		//           iVar1 = iVar3 + 4;
		//           if (!bVar2) {
		//             iVar1 = iVar3;
		//           }
		//           if (0x3f < iVar1) {
		//             return 0;
		//           }
		//           puVar4 = in_x16 + 1;
		//           if (((*in_x16 < 0xa0) && (uVar5 = (uint)*in_x16, 0x19 < uVar5 - 0x61)) &&
		//              (9 < (uVar5 - 0x30 & 0xffff))) {
		//             if (0x19 < uVar5 - 0x41) {
		//               return 0;
		//             }
		//             *param_5 = (char)in_w12;
		//           }
		//           in_x16 = in_x16 + 2;
		//         } while (in_x15 <= puVar4);
		//       }
		//       in_w17 = (uint)*puVar4;
		//       puVar4 = in_x16;
		//     } while ((0x9f < in_w17) || (in_w17 - 0x61 < 0x1a));
		//     in_CY = 9 < (in_w17 - 0x30 & 0xffff);
		//   } while( true );
		// }
	}

	// RVA: 0xA04AC4
	public virtual JSONNode get_Item(string aKey) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$get_Item @ 0xA04AC4
		// // public virtual JSONNode get_Item(string aKey) { }
		//
		// undefined8
		// FUN_00a04ac4(ushort *param_1,long param_2,undefined8 param_3,uint *param_4,undefined1 *param_5)
		//
		// {
		//   int iVar1;
		//   bool bVar2;
		//   int in_w10;
		//   uint in_w11;
		//   int in_w12;
		//   uint in_w13;
		//   uint in_w14;
		//   ushort *in_x15;
		//   int iVar3;
		//   ushort *in_x16;
		//   ushort *puVar4;
		//   uint uVar5;
		//   uint in_w17;
		//
		//   do {
		//     puVar4 = in_x16;
		//     if ((in_w17 != 0x2d) && (in_w17 != 0x5f)) {
		//       if (0x19 < in_w17 - 0x41) {
		//         return 0;
		//       }
		//       *param_5 = (char)in_w12;
		//     }
		//     do {
		//       in_x16 = puVar4 + 1;
		//       if (in_x15 <= puVar4) {
		//         do {
		//           if (param_1 <= in_x16) {
		//             param_2 = (long)param_1 - param_2;
		//             if (param_2 < 0) {
		//               param_2 = param_2 + 1;
		//             }
		//             *param_4 = (uint)param_2 >> 1 & 0xffff;
		//             return 1;
		//           }
		//           in_x15 = in_x16;
		//           if (in_x16 < param_1) {
		//             iVar3 = 0;
		//             bVar2 = false;
		//             do {
		//               uVar5 = (uint)*in_x15;
		//               if (in_w10 < (int)(uint)*in_x15) {
		//                 if ((uVar5 == in_w13) || (uVar5 == in_w14)) break;
		//               }
		//               else if ((uVar5 == 0x2e) || (uVar5 == in_w11)) break;
		//               iVar1 = in_w12;
		//               if (0xff < uVar5) {
		//                 iVar1 = in_w12 + 1;
		//               }
		//               in_x15 = in_x15 + 1;
		//               iVar3 = iVar1 + iVar3;
		//               bVar2 = (bool)(bVar2 | 0x9f < uVar5);
		//             } while (in_x15 < param_1);
		//           }
		//           else {
		//             bVar2 = false;
		//             iVar3 = 0;
		//           }
		//           if (in_x16 == in_x15) {
		//             return 0;
		//           }
		//           iVar1 = iVar3 + 4;
		//           if (!bVar2) {
		//             iVar1 = iVar3;
		//           }
		//           if (0x3f < iVar1) {
		//             return 0;
		//           }
		//           puVar4 = in_x16 + 1;
		//           if (((*in_x16 < 0xa0) && (uVar5 = (uint)*in_x16, 0x19 < uVar5 - 0x61)) &&
		//              (9 < (uVar5 - 0x30 & 0xffff))) {
		//             if (0x19 < uVar5 - 0x41) {
		//               return 0;
		//             }
		//             *param_5 = (char)in_w12;
		//           }
		//           in_x16 = in_x16 + 2;
		//         } while (in_x15 <= puVar4);
		//       }
		//       in_w17 = (uint)*puVar4;
		//       puVar4 = in_x16;
		//     } while (((0x9f < in_w17) || (in_w17 - 0x61 < 0x1a)) || ((in_w17 - 0x30 & 0xffff) < 10));
		//   } while( true );
		// }
	}

	// RVA: 0xA04ACC
	public virtual void set_Item(string aKey, JSONNode value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$set_Item @ 0xA04ACC
		// // public virtual void set_Item(string aKey, JSONNode value) { }
		//
		// undefined8
		// FUN_00a04acc(ushort *param_1,long param_2,undefined8 param_3,uint *param_4,undefined1 *param_5)
		//
		// {
		//   int iVar1;
		//   bool bVar2;
		//   int in_w10;
		//   uint in_w11;
		//   int in_w12;
		//   uint in_w13;
		//   uint in_w14;
		//   ushort *in_x15;
		//   int iVar3;
		//   ushort *in_x16;
		//   ushort *puVar4;
		//   uint uVar5;
		//   uint in_w17;
		//
		//   do {
		//     puVar4 = in_x16;
		//     if (in_w17 != 0x5f) {
		//       if (0x19 < in_w17 - 0x41) {
		//         return 0;
		//       }
		//       *param_5 = (char)in_w12;
		//     }
		//     do {
		//       in_x16 = puVar4 + 1;
		//       if (in_x15 <= puVar4) {
		//         do {
		//           if (param_1 <= in_x16) {
		//             param_2 = (long)param_1 - param_2;
		//             if (param_2 < 0) {
		//               param_2 = param_2 + 1;
		//             }
		//             *param_4 = (uint)param_2 >> 1 & 0xffff;
		//             return 1;
		//           }
		//           in_x15 = in_x16;
		//           if (in_x16 < param_1) {
		//             iVar3 = 0;
		//             bVar2 = false;
		//             do {
		//               uVar5 = (uint)*in_x15;
		//               if (in_w10 < (int)(uint)*in_x15) {
		//                 if ((uVar5 == in_w13) || (uVar5 == in_w14)) break;
		//               }
		//               else if ((uVar5 == 0x2e) || (uVar5 == in_w11)) break;
		//               iVar1 = in_w12;
		//               if (0xff < uVar5) {
		//                 iVar1 = in_w12 + 1;
		//               }
		//               in_x15 = in_x15 + 1;
		//               iVar3 = iVar1 + iVar3;
		//               bVar2 = (bool)(bVar2 | 0x9f < uVar5);
		//             } while (in_x15 < param_1);
		//           }
		//           else {
		//             bVar2 = false;
		//             iVar3 = 0;
		//           }
		//           if (in_x16 == in_x15) {
		//             return 0;
		//           }
		//           iVar1 = iVar3 + 4;
		//           if (!bVar2) {
		//             iVar1 = iVar3;
		//           }
		//           if (0x3f < iVar1) {
		//             return 0;
		//           }
		//           puVar4 = in_x16 + 1;
		//           if (((*in_x16 < 0xa0) && (uVar5 = (uint)*in_x16, 0x19 < uVar5 - 0x61)) &&
		//              (9 < (uVar5 - 0x30 & 0xffff))) {
		//             if (0x19 < uVar5 - 0x41) {
		//               return 0;
		//             }
		//             *param_5 = (char)in_w12;
		//           }
		//           in_x16 = in_x16 + 2;
		//         } while (in_x15 <= puVar4);
		//       }
		//       in_w17 = (uint)*puVar4;
		//       puVar4 = in_x16;
		//     } while (((0x9f < in_w17) || (in_w17 - 0x61 < 0x1a)) ||
		//             (((in_w17 - 0x30 & 0xffff) < 10 || (in_w17 == 0x2d))));
		//   } while( true );
		// }
	}

	// RVA: 0xA04AD0
	public virtual string get_Value() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$get_Value @ 0xA04AD0
		// // public virtual string get_Value() { }
		//
		// undefined8
		// FUN_00a04ad0(ushort *param_1,long param_2,undefined8 param_3,uint *param_4,undefined1 *param_5)
		//
		// {
		//   int iVar1;
		//   bool bVar2;
		//   undefined1 in_ZR;
		//   int in_w10;
		//   uint in_w11;
		//   int in_w12;
		//   uint in_w13;
		//   uint in_w14;
		//   ushort *in_x15;
		//   int iVar3;
		//   ushort *in_x16;
		//   ushort *puVar4;
		//   uint uVar5;
		//   uint in_w17;
		//
		//   do {
		//     puVar4 = in_x16;
		//     if (!(bool)in_ZR) {
		//       if (0x19 < in_w17 - 0x41) {
		//         return 0;
		//       }
		//       *param_5 = (char)in_w12;
		//     }
		//     do {
		//       in_x16 = puVar4 + 1;
		//       if (in_x15 <= puVar4) {
		//         do {
		//           if (param_1 <= in_x16) {
		//             param_2 = (long)param_1 - param_2;
		//             if (param_2 < 0) {
		//               param_2 = param_2 + 1;
		//             }
		//             *param_4 = (uint)param_2 >> 1 & 0xffff;
		//             return 1;
		//           }
		//           in_x15 = in_x16;
		//           if (in_x16 < param_1) {
		//             iVar3 = 0;
		//             bVar2 = false;
		//             do {
		//               uVar5 = (uint)*in_x15;
		//               if (in_w10 < (int)(uint)*in_x15) {
		//                 if ((uVar5 == in_w13) || (uVar5 == in_w14)) break;
		//               }
		//               else if ((uVar5 == 0x2e) || (uVar5 == in_w11)) break;
		//               iVar1 = in_w12;
		//               if (0xff < uVar5) {
		//                 iVar1 = in_w12 + 1;
		//               }
		//               in_x15 = in_x15 + 1;
		//               iVar3 = iVar1 + iVar3;
		//               bVar2 = (bool)(bVar2 | 0x9f < uVar5);
		//             } while (in_x15 < param_1);
		//           }
		//           else {
		//             bVar2 = false;
		//             iVar3 = 0;
		//           }
		//           if (in_x16 == in_x15) {
		//             return 0;
		//           }
		//           iVar1 = iVar3 + 4;
		//           if (!bVar2) {
		//             iVar1 = iVar3;
		//           }
		//           if (0x3f < iVar1) {
		//             return 0;
		//           }
		//           puVar4 = in_x16 + 1;
		//           if (((*in_x16 < 0xa0) && (uVar5 = (uint)*in_x16, 0x19 < uVar5 - 0x61)) &&
		//              (9 < (uVar5 - 0x30 & 0xffff))) {
		//             if (0x19 < uVar5 - 0x41) {
		//               return 0;
		//             }
		//             *param_5 = (char)in_w12;
		//           }
		//           in_x16 = in_x16 + 2;
		//         } while (in_x15 <= puVar4);
		//       }
		//       in_w17 = (uint)*puVar4;
		//       puVar4 = in_x16;
		//     } while (((0x9f < in_w17) || (in_w17 - 0x61 < 0x1a)) ||
		//             (((in_w17 - 0x30 & 0xffff) < 10 || (in_w17 == 0x2d))));
		//     in_ZR = in_w17 == 0x5f;
		//   } while( true );
		// }
	}

	// RVA: 0xA04B18
	public virtual void set_Value(string value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$set_Value @ 0xA04B18
		// // public virtual void set_Value(string value) { }
		//
		// undefined8 FUN_00a04b18(undefined8 param_1,undefined8 param_2,uint *param_3)
		//
		// {
		//   uint in_w8;
		//
		//   *param_3 = in_w8 >> 1 & 0xffff;
		//   return 1;
		// }
	}

	// RVA: 0xA04B1C
	public virtual int get_Count() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$get_Count @ 0xA04B1C
		// // public virtual int get_Count() { }
		//
		// undefined8 FUN_00a04b1c(undefined8 param_1,undefined8 param_2,undefined4 *param_3)
		//
		// {
		//   undefined4 in_w8;
		//
		//   *param_3 = in_w8;
		//   return 1;
		// }
	}

	// RVA: 0xA04B24
	public virtual void Add(JSONNode aItem) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$Add @ 0xA04B24
		// // public virtual void Add(JSONNode aItem) { }
		//
		// void FUN_00a04b24(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA04B8C
	public virtual JSONNode Remove(string aKey) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$Remove @ 0xA04B8C
		// // public virtual JSONNode Remove(string aKey) { }
		//
		// long FUN_00a04b8c(void)
		//
		// {
		//   long lVar1;
		//   ushort uVar2;
		//   bool bVar3;
		//   int iVar4;
		//   int iVar5;
		//   long lVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   undefined8 uVar9;
		//   bool bVar10;
		//   undefined1 uVar11;
		//   int iVar12;
		//   char *unaff_x21;
		//   int iVar13;
		//   undefined1 *unaff_x24;
		//   long lStack0000000000000018;
		//
		//   lStack0000000000000018 = 0;
		//   lVar6 = FUN_00a04dd4();
		//   if (lVar6 == 0) {
		//     uVar11 = 0;
		// LAB_00a04d74:
		//     *unaff_x24 = uVar11;
		//   }
		//   else {
		//     lVar8 = lStack0000000000000018;
		//     if (*unaff_x21 != '\0') {
		//       lVar8 = lVar6;
		//     }
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar4 = thunk_FUN_00542fcc();
		//     lVar1 = lVar8 + iVar4;
		//     iVar5 = FUN_00bd47c8(lVar8,0);
		//     iVar4 = 0;
		//     do {
		//       iVar13 = iVar4;
		//       if (iVar4 < iVar5) {
		//         bVar3 = false;
		//         bVar10 = true;
		//         do {
		//           while (((uVar2 = *(ushort *)(lVar1 + (long)iVar13 * 2), bVar10 && (iVar13 + 3 < iVar5)) &&
		//                  (uVar7 = FUN_00a04fd0(lVar1,iVar13), (uVar7 & 1) != 0))) {
		//             iVar13 = iVar13 + 4;
		//             bVar10 = false;
		//             bVar3 = true;
		//             if (iVar5 <= iVar13) goto LAB_00a04cbc;
		//           }
		//           if (uVar2 < 0xff0e) {
		//             if ((uVar2 == 0x2e) || (uVar2 == 0x3002)) goto LAB_00a04ca8;
		//           }
		//           else if ((uVar2 == 0xff0e) || (uVar2 == 0xff61)) {
		// LAB_00a04ca8:
		//             iVar12 = 1;
		//             if (!bVar3) goto LAB_00a04d5c;
		//             goto LAB_00a04cbc;
		//           }
		//           iVar13 = iVar13 + 1;
		//           bVar10 = false;
		//         } while (iVar13 < iVar5);
		//         iVar12 = 0;
		//         if (bVar3) {
		// LAB_00a04cbc:
		//                     /* try { // try from 00a04cc8 to 00a04ccf has its CatchHandler @ 00a04d20 */
		//           lVar8 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143dad8);
		//                     /* try { // try from 00a04cd0 to 00a04cdb has its CatchHandler @ 00a04d1c */
		//           FUN_00b7aa5c(lVar8,0);
		//                     /* try { // try from 00a04ce0 to 00a04cf7 has its CatchHandler @ 00a04d18 */
		//           uVar9 = thunk_FUN_00bd9304(0,lVar1,iVar4,iVar13 - iVar4,0);
		//           if (lVar8 == 0) {
		//                     /* try { // try from 00a04cfc to 00a04d13 has its CatchHandler @ 00a04d24 */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00b7bc70(lVar8,uVar9,0);
		//           uVar11 = 1;
		//           goto LAB_00a04d74;
		//         }
		//       }
		//       else {
		//         iVar12 = 0;
		//       }
		// LAB_00a04d5c:
		//       iVar4 = iVar13 + iVar12;
		//     } while (iVar4 < iVar5);
		//   }
		//   return lVar6;
		// }
	}

	// RVA: 0xA04B94
	public virtual JSONNode Remove(int aIndex) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$Remove @ 0xA04B94
		// // public virtual JSONNode Remove(int aIndex) { }
		//
		// long FUN_00a04b94(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   ushort uVar2;
		//   bool bVar3;
		//   int iVar4;
		//   int iVar5;
		//   long lVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   undefined8 uVar9;
		//   bool bVar10;
		//   undefined1 uVar11;
		//   undefined4 unaff_w20;
		//   int iVar12;
		//   char *unaff_x21;
		//   int iVar13;
		//   undefined1 *unaff_x24;
		//   long lStack0000000000000018;
		//
		//   lStack0000000000000018 = 0;
		//   lVar6 = FUN_00a04dd4(param_1,param_2,unaff_w20);
		//   if (lVar6 == 0) {
		//     uVar11 = 0;
		// LAB_00a04d74:
		//     *unaff_x24 = uVar11;
		//   }
		//   else {
		//     lVar8 = lStack0000000000000018;
		//     if (*unaff_x21 != '\0') {
		//       lVar8 = lVar6;
		//     }
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar4 = thunk_FUN_00542fcc();
		//     lVar1 = lVar8 + iVar4;
		//     iVar5 = FUN_00bd47c8(lVar8,0);
		//     iVar4 = 0;
		//     do {
		//       iVar13 = iVar4;
		//       if (iVar4 < iVar5) {
		//         bVar3 = false;
		//         bVar10 = true;
		//         do {
		//           while (((uVar2 = *(ushort *)(lVar1 + (long)iVar13 * 2), bVar10 && (iVar13 + 3 < iVar5)) &&
		//                  (uVar7 = FUN_00a04fd0(lVar1,iVar13), (uVar7 & 1) != 0))) {
		//             iVar13 = iVar13 + 4;
		//             bVar10 = false;
		//             bVar3 = true;
		//             if (iVar5 <= iVar13) goto LAB_00a04cbc;
		//           }
		//           if (uVar2 < 0xff0e) {
		//             if ((uVar2 == 0x2e) || (uVar2 == 0x3002)) goto LAB_00a04ca8;
		//           }
		//           else if ((uVar2 == 0xff0e) || (uVar2 == 0xff61)) {
		// LAB_00a04ca8:
		//             iVar12 = 1;
		//             if (!bVar3) goto LAB_00a04d5c;
		//             goto LAB_00a04cbc;
		//           }
		//           iVar13 = iVar13 + 1;
		//           bVar10 = false;
		//         } while (iVar13 < iVar5);
		//         iVar12 = 0;
		//         if (bVar3) {
		// LAB_00a04cbc:
		//                     /* try { // try from 00a04cc8 to 00a04ccf has its CatchHandler @ 00a04d20 */
		//           lVar8 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143dad8);
		//                     /* try { // try from 00a04cd0 to 00a04cdb has its CatchHandler @ 00a04d1c */
		//           FUN_00b7aa5c(lVar8,0);
		//                     /* try { // try from 00a04ce0 to 00a04cf7 has its CatchHandler @ 00a04d18 */
		//           uVar9 = thunk_FUN_00bd9304(0,lVar1,iVar4,iVar13 - iVar4,0);
		//           if (lVar8 == 0) {
		//                     /* try { // try from 00a04cfc to 00a04d13 has its CatchHandler @ 00a04d24 */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00b7bc70(lVar8,uVar9,0);
		//           uVar11 = 1;
		//           goto LAB_00a04d74;
		//         }
		//       }
		//       else {
		//         iVar12 = 0;
		//       }
		// LAB_00a04d5c:
		//       iVar4 = iVar13 + iVar12;
		//     } while (iVar4 < iVar5);
		//   }
		//   return lVar6;
		// }
	}

	// RVA: 0xA04B9C
	public virtual JSONNode Remove(JSONNode aNode) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$Remove @ 0xA04B9C
		// // public virtual JSONNode Remove(JSONNode aNode) { }
		//
		// long FUN_00a04b9c(void)
		//
		// {
		//   long lVar1;
		//   ushort uVar2;
		//   bool bVar3;
		//   int iVar4;
		//   int iVar5;
		//   long lVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   undefined8 uVar9;
		//   bool bVar10;
		//   undefined1 uVar11;
		//   int iVar12;
		//   char *unaff_x21;
		//   int iVar13;
		//   undefined1 *unaff_x24;
		//   long lStack0000000000000018;
		//
		//   lStack0000000000000018 = 0;
		//   lVar6 = FUN_00a04dd4();
		//   if (lVar6 == 0) {
		//     uVar11 = 0;
		// LAB_00a04d74:
		//     *unaff_x24 = uVar11;
		//   }
		//   else {
		//     lVar8 = lStack0000000000000018;
		//     if (*unaff_x21 != '\0') {
		//       lVar8 = lVar6;
		//     }
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar4 = thunk_FUN_00542fcc();
		//     lVar1 = lVar8 + iVar4;
		//     iVar5 = FUN_00bd47c8(lVar8,0);
		//     iVar4 = 0;
		//     do {
		//       iVar13 = iVar4;
		//       if (iVar4 < iVar5) {
		//         bVar3 = false;
		//         bVar10 = true;
		//         do {
		//           while (((uVar2 = *(ushort *)(lVar1 + (long)iVar13 * 2), bVar10 && (iVar13 + 3 < iVar5)) &&
		//                  (uVar7 = FUN_00a04fd0(lVar1,iVar13), (uVar7 & 1) != 0))) {
		//             iVar13 = iVar13 + 4;
		//             bVar10 = false;
		//             bVar3 = true;
		//             if (iVar5 <= iVar13) goto LAB_00a04cbc;
		//           }
		//           if (uVar2 < 0xff0e) {
		//             if ((uVar2 == 0x2e) || (uVar2 == 0x3002)) goto LAB_00a04ca8;
		//           }
		//           else if ((uVar2 == 0xff0e) || (uVar2 == 0xff61)) {
		// LAB_00a04ca8:
		//             iVar12 = 1;
		//             if (!bVar3) goto LAB_00a04d5c;
		//             goto LAB_00a04cbc;
		//           }
		//           iVar13 = iVar13 + 1;
		//           bVar10 = false;
		//         } while (iVar13 < iVar5);
		//         iVar12 = 0;
		//         if (bVar3) {
		// LAB_00a04cbc:
		//                     /* try { // try from 00a04cc8 to 00a04ccf has its CatchHandler @ 00a04d20 */
		//           lVar8 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143dad8);
		//                     /* try { // try from 00a04cd0 to 00a04cdb has its CatchHandler @ 00a04d1c */
		//           FUN_00b7aa5c(lVar8,0);
		//                     /* try { // try from 00a04ce0 to 00a04cf7 has its CatchHandler @ 00a04d18 */
		//           uVar9 = thunk_FUN_00bd9304(0,lVar1,iVar4,iVar13 - iVar4,0);
		//           if (lVar8 == 0) {
		//                     /* try { // try from 00a04cfc to 00a04d13 has its CatchHandler @ 00a04d24 */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00b7bc70(lVar8,uVar9,0);
		//           uVar11 = 1;
		//           goto LAB_00a04d74;
		//         }
		//       }
		//       else {
		//         iVar12 = 0;
		//       }
		// LAB_00a04d5c:
		//       iVar4 = iVar13 + iVar12;
		//     } while (iVar4 < iVar5);
		//   }
		//   return lVar6;
		// }
	}

	[IteratorStateMachineAttribute]
	// RVA: 0xA04BA4
	public virtual IEnumerable<JSONNode> get_Childs() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$get_Childs @ 0xA04BA4
		// // public virtual IEnumerable<JSONNode> get_Childs() { }
		//
		// long FUN_00a04ba4(long param_1)
		//
		// {
		//   long lVar1;
		//   ushort uVar2;
		//   bool bVar3;
		//   int iVar4;
		//   int iVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   undefined8 uVar8;
		//   bool bVar9;
		//   undefined1 uVar10;
		//   int iVar11;
		//   char *unaff_x21;
		//   int iVar12;
		//   undefined1 *unaff_x24;
		//   long lStack0000000000000010;
		//   long in_stack_00000018;
		//
		//   lStack0000000000000010 = param_1;
		//   if (param_1 == 0) {
		//     uVar10 = 0;
		// LAB_00a04d74:
		//     *unaff_x24 = uVar10;
		//   }
		//   else {
		//     if (*unaff_x21 != '\0') {
		//       in_stack_00000018 = param_1;
		//     }
		//     if (in_stack_00000018 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar4 = thunk_FUN_00542fcc();
		//     lVar1 = in_stack_00000018 + iVar4;
		//     iVar5 = FUN_00bd47c8(in_stack_00000018,0);
		//     iVar4 = 0;
		//     do {
		//       iVar12 = iVar4;
		//       if (iVar4 < iVar5) {
		//         bVar3 = false;
		//         bVar9 = true;
		//         do {
		//           while (((uVar2 = *(ushort *)(lVar1 + (long)iVar12 * 2), bVar9 && (iVar12 + 3 < iVar5)) &&
		//                  (uVar6 = FUN_00a04fd0(lVar1,iVar12), (uVar6 & 1) != 0))) {
		//             iVar12 = iVar12 + 4;
		//             bVar9 = false;
		//             bVar3 = true;
		//             if (iVar5 <= iVar12) goto LAB_00a04cbc;
		//           }
		//           if (uVar2 < 0xff0e) {
		//             if ((uVar2 == 0x2e) || (uVar2 == 0x3002)) goto LAB_00a04ca8;
		//           }
		//           else if ((uVar2 == 0xff0e) || (uVar2 == 0xff61)) {
		// LAB_00a04ca8:
		//             iVar11 = 1;
		//             if (!bVar3) goto LAB_00a04d5c;
		//             goto LAB_00a04cbc;
		//           }
		//           iVar12 = iVar12 + 1;
		//           bVar9 = false;
		//         } while (iVar12 < iVar5);
		//         iVar11 = 0;
		//         if (bVar3) {
		// LAB_00a04cbc:
		//                     /* try { // try from 00a04cc8 to 00a04ccf has its CatchHandler @ 00a04d20 */
		//           lVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143dad8);
		//                     /* try { // try from 00a04cd0 to 00a04cdb has its CatchHandler @ 00a04d1c */
		//           FUN_00b7aa5c(lVar7,0);
		//                     /* try { // try from 00a04ce0 to 00a04cf7 has its CatchHandler @ 00a04d18 */
		//           uVar8 = thunk_FUN_00bd9304(0,lVar1,iVar4,iVar12 - iVar4,0);
		//           if (lVar7 == 0) {
		//                     /* try { // try from 00a04cfc to 00a04d13 has its CatchHandler @ 00a04d24 */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00b7bc70(lVar7,uVar8,0);
		//           uVar10 = 1;
		//           goto LAB_00a04d74;
		//         }
		//       }
		//       else {
		//         iVar11 = 0;
		//       }
		// LAB_00a04d5c:
		//       iVar4 = iVar12 + iVar11;
		//     } while (iVar4 < iVar5);
		//   }
		//   return lStack0000000000000010;
		// }
	}

	[IteratorStateMachineAttribute]
	// RVA: 0xA04C4C
	public IEnumerable<JSONNode> get_DeepChilds() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$get_DeepChilds @ 0xA04C4C
		// // public IEnumerable<JSONNode> get_DeepChilds() { }
		//
		// undefined8 FUN_00a04c4c(void)
		//
		// {
		//   ushort uVar1;
		//   undefined1 in_ZR;
		//   ulong uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   bool bVar5;
		//   uint unaff_w19;
		//   uint unaff_w20;
		//   int iVar6;
		//   long unaff_x21;
		//   int unaff_w22;
		//   int unaff_w23;
		//   uint unaff_w25;
		//   uint unaff_w26;
		//   uint unaff_w27;
		//   int unaff_w28;
		//   undefined1 *in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//
		// code_r0x00a04c4c:
		//   if ((!(bool)in_ZR) && (unaff_w20 != unaff_w19)) goto LAB_00a04c6c;
		// LAB_00a04ca8:
		//   iVar6 = 1;
		//   if ((unaff_w25 & 1) == 0) {
		//     while (unaff_w23 = unaff_w23 + iVar6, unaff_w23 < unaff_w22) {
		//       if (unaff_w23 < unaff_w22) {
		//         unaff_w25 = 0;
		//         bVar5 = true;
		//         do {
		//           while( true ) {
		//             uVar1 = *(ushort *)(unaff_x21 + (long)unaff_w23 * 2);
		//             unaff_w20 = (uint)uVar1;
		//             if (((!bVar5) || (unaff_w22 <= unaff_w23 + 3)) ||
		//                (uVar2 = FUN_00a04fd0(), (uVar2 & 1) == 0)) break;
		//             unaff_w23 = unaff_w23 + 4;
		//             bVar5 = false;
		//             unaff_w25 = 1;
		//             if (unaff_w22 <= unaff_w23) goto LAB_00a04cbc;
		//           }
		//           if ((int)(uint)uVar1 <= unaff_w28) {
		//             in_ZR = unaff_w20 == 0x2e;
		//             goto code_r0x00a04c4c;
		//           }
		//           if ((unaff_w20 == unaff_w27) || (unaff_w20 == unaff_w26)) goto LAB_00a04ca8;
		// LAB_00a04c6c:
		//           unaff_w23 = unaff_w23 + 1;
		//           bVar5 = false;
		//         } while (unaff_w23 < unaff_w22);
		//         iVar6 = 0;
		//         if ((unaff_w25 & 1) != 0) goto LAB_00a04cbc;
		//       }
		//       else {
		//         iVar6 = 0;
		//       }
		//     }
		//   }
		//   else {
		// LAB_00a04cbc:
		//                     /* try { // try from 00a04cc8 to 00a04ccf has its CatchHandler @ 00a04d20 */
		//     lVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143dad8);
		//                     /* try { // try from 00a04cd0 to 00a04cdb has its CatchHandler @ 00a04d1c */
		//     FUN_00b7aa5c(lVar3,0);
		//                     /* try { // try from 00a04ce0 to 00a04cf7 has its CatchHandler @ 00a04d18 */
		//     uVar4 = thunk_FUN_00bd9304(0);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a04cfc to 00a04d13 has its CatchHandler @ 00a04d24 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00b7bc70(lVar3,uVar4,0);
		//     *in_stack_00000008 = 1;
		//   }
		//   return in_stack_00000010;
		// }
	}

	// RVA: 0xA04D08
	public override string ToString() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$ToString @ 0xA04D08
		// // public override string ToString() { }
		//
		// undefined8 FUN_00a04d08(void)
		//
		// {
		//   undefined1 *in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//
		//   FUN_00b7bc70();
		//   *in_stack_00000008 = 1;
		//   return in_stack_00000010;
		// }
	}

	// RVA: 0xA04D50
	public virtual string ToString(string aPrefix) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$ToString @ 0xA04D50
		// // public virtual string ToString(string aPrefix) { }
		//
		// undefined8 FUN_00a04d50(void)
		//
		// {
		//   ushort uVar1;
		//   bool bVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   undefined8 *puVar6;
		//   bool bVar7;
		//   uint unaff_w19;
		//   uint uVar8;
		//   int unaff_w20;
		//   long unaff_x21;
		//   int unaff_w22;
		//   int unaff_w23;
		//   undefined8 *unaff_x24;
		//   uint unaff_w26;
		//   uint unaff_w27;
		//   int unaff_w28;
		//   undefined1 *in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//
		//                     /* try { // try from 00a04d50 to 00a04d53 has its CatchHandler @ 00a04dc0 */
		//   uVar5 = FUN_004e94bc();
		//   if ((uVar5 & 1) == 0) {
		//     puVar6 = (undefined8 *)__cxa_allocate_exception(8);
		//     *puVar6 = *unaff_x24;
		//                     /* try { // try from 00a04dac to 00a04dbb has its CatchHandler @ 00a04dbc */
		//                     /* WARNING: Subroutine does not return */
		//     __cxa_throw(puVar6,&PTR_PTR____class_type_info_0132a620,0);
		//   }
		//   __cxa_end_catch();
		// LAB_00a04d5c:
		//   do {
		//     while( true ) {
		//       unaff_w23 = unaff_w23 + unaff_w20;
		//       if (unaff_w22 <= unaff_w23) {
		//         return in_stack_00000010;
		//       }
		//       if (unaff_w23 < unaff_w22) break;
		//       unaff_w20 = 0;
		//     }
		//     bVar2 = false;
		//     bVar7 = true;
		//     do {
		//       while (((uVar1 = *(ushort *)(unaff_x21 + (long)unaff_w23 * 2), bVar7 &&
		//               (unaff_w23 + 3 < unaff_w22)) && (uVar5 = FUN_00a04fd0(), (uVar5 & 1) != 0))) {
		//         unaff_w23 = unaff_w23 + 4;
		//         bVar7 = false;
		//         bVar2 = true;
		//         if (unaff_w22 <= unaff_w23) goto LAB_00a04cbc;
		//       }
		//       uVar8 = (uint)uVar1;
		//       if (unaff_w28 < (int)(uint)uVar1) {
		//         if ((uVar8 == unaff_w27) || (uVar8 == unaff_w26)) {
		// LAB_00a04ca8:
		//           unaff_w20 = 1;
		//           if (bVar2) goto LAB_00a04cbc;
		//           goto LAB_00a04d5c;
		//         }
		//       }
		//       else if ((uVar8 == 0x2e) || (uVar8 == unaff_w19)) goto LAB_00a04ca8;
		//       unaff_w23 = unaff_w23 + 1;
		//       bVar7 = false;
		//     } while (unaff_w23 < unaff_w22);
		//     unaff_w20 = 0;
		//   } while (!bVar2);
		// LAB_00a04cbc:
		//   lVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143dad8);
		//   FUN_00b7aa5c(lVar3,0);
		//   uVar4 = thunk_FUN_00bd9304(0);
		//   if (lVar3 != 0) {
		//     FUN_00b7bc70(lVar3,uVar4,0);
		//     *in_stack_00000008 = 1;
		//     return in_stack_00000010;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA04D98
	public virtual int get_AsInt() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$get_AsInt @ 0xA04D98
		// // public virtual int get_AsInt() { }
		//
		// void FUN_00a04d98(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA04DD8
	public virtual void set_AsInt(int value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$set_AsInt @ 0xA04DD8
		// // public virtual void set_AsInt(int value) { }
		//
		// long FUN_00a04dd8(long param_1,int param_2,int param_3,undefined1 *param_4,undefined8 *param_5)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   ushort *puVar4;
		//   int iVar5;
		//
		//   if ((DAT_014f0e87 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0141ea28);
		//     DAT_014f0e87 = 1;
		//   }
		//   iVar1 = param_3 - param_2;
		//   if (iVar1 == 0 || param_3 < param_2) {
		//     lVar2 = 0;
		//   }
		//   else {
		//     *param_4 = 1;
		//     puVar4 = (ushort *)(param_1 + (long)param_2 * 2);
		//     iVar5 = param_2;
		//     do {
		//       if (0x7f < *puVar4) {
		//         *param_4 = 0;
		//         lVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143dad8);
		//         FUN_00b7aa5c(lVar2,0);
		//         if (((*(byte *)(*(long *)PTR_DAT_0144f420 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0144f420 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_00d4c9a4(param_1,param_2,iVar1,0);
		//         *param_5 = uVar3;
		//         if (lVar2 != 0) {
		//           lVar2 = FUN_00b7ab94(lVar2,uVar3,0);
		//           return lVar2;
		//         }
		//                     /* try { // try from 00a04ef0 to 00a04f07 has its CatchHandler @ 00a04f1c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar5 = iVar5 + 1;
		//       puVar4 = puVar4 + 1;
		//     } while (iVar5 < param_3);
		//     lVar2 = thunk_FUN_00bd9304(0,param_1,param_2,iVar1,0);
		//     if (lVar2 != 0) {
		//       lVar2 = FUN_00bdb460(lVar2,0);
		//       return lVar2;
		//     }
		//   }
		//   return lVar2;
		// }
	}

	// RVA: 0xA04E18
	public virtual float get_AsFloat() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$get_AsFloat @ 0xA04E18
		// // public virtual float get_AsFloat() { }
		//
		// long FUN_00a04e18(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ushort *puVar3;
		//   undefined8 *unaff_x19;
		//   int unaff_w20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   undefined1 *unaff_x23;
		//   int unaff_w24;
		//
		//   *(undefined1 *)(unaff_x22 + 0xe87) = 1;
		//   if (unaff_w20 < unaff_w24) {
		//     *unaff_x23 = 1;
		//     puVar3 = (ushort *)(unaff_x21 + (long)unaff_w20 * 2);
		//     do {
		//       if (0x7f < *puVar3) {
		//         *unaff_x23 = 0;
		//         lVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143dad8);
		//         FUN_00b7aa5c(lVar1,0);
		//         if (((*(byte *)(*(long *)PTR_DAT_0144f420 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0144f420 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar2 = FUN_00d4c9a4();
		//         *unaff_x19 = uVar2;
		//         if (lVar1 != 0) {
		//           lVar1 = FUN_00b7ab94(lVar1,uVar2,0);
		//           return lVar1;
		//         }
		//                     /* try { // try from 00a04ef0 to 00a04f07 has its CatchHandler @ 00a04f1c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       unaff_w20 = unaff_w20 + 1;
		//       puVar3 = puVar3 + 1;
		//     } while (unaff_w20 < unaff_w24);
		//     lVar1 = thunk_FUN_00bd9304(0);
		//     if (lVar1 != 0) {
		//       lVar1 = FUN_00bdb460(lVar1,0);
		//       return lVar1;
		//     }
		//   }
		//   else {
		//     lVar1 = 0;
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0xA04E5C
	public virtual void set_AsFloat(float value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$set_AsFloat @ 0xA04E5C
		// // public virtual void set_AsFloat(float value) { }
		//
		// void FUN_00a04e5c(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   undefined4 unaff_w20;
		//   undefined4 unaff_w22;
		//
		//   lVar1 = thunk_FUN_00bd9304(param_1,param_2,unaff_w20,unaff_w22,0);
		//   if (lVar1 != 0) {
		//     FUN_00bdb460(lVar1,0);
		//     return;
		//   }
		//   return;
		// }
	}

	// RVA: 0xA04E9C
	public virtual double get_AsDouble() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$get_AsDouble @ 0xA04E9C
		// // public virtual double get_AsDouble() { }
		//
		// void FUN_00a04e9c(undefined8 *param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   undefined8 *unaff_x19;
		//
		//   lVar1 = thunk_FUN_0052cc84(*param_1);
		//   FUN_00b7aa5c(lVar1,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144f420 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144f420 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_00d4c9a4();
		//   *unaff_x19 = uVar2;
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a04ef0 to 00a04f07 has its CatchHandler @ 00a04f1c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00b7ab94(lVar1,uVar2,0);
		//   return;
		// }
	}

	// RVA: 0xA04F40
	public virtual void set_AsDouble(double value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$set_AsDouble @ 0xA04F40
		// // public virtual void set_AsDouble(double value) { }
		//
		// void FUN_00a04f40(undefined8 *param_1)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   undefined8 *in_x9;
		//   undefined8 *unaff_x19;
		//   undefined8 uVar4;
		//
		//                     /* try { // try from 00a04f48 to 00a04f4b has its CatchHandler @ 00a04fbc */
		//   uVar1 = FUN_004e94bc(*in_x9,*param_1);
		//   if ((uVar1 & 1) != 0) {
		//     __cxa_end_catch();
		//     uVar4 = *(undefined8 *)PTR_DAT_0144ef70;
		//     uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0141edb8);
		//     FUN_00d425e0(uVar2,uVar4,0);
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_01448760);
		//   }
		//   puVar3 = (undefined8 *)__cxa_allocate_exception(8);
		//   *puVar3 = *unaff_x19;
		//                     /* try { // try from 00a04fac to 00a04fbb has its CatchHandler @ 00a04fbc */
		//                     /* WARNING: Subroutine does not return */
		//   __cxa_throw(puVar3,&PTR_PTR____class_type_info_0132a620,0);
		// }
	}

	// RVA: 0xA04F80
	public virtual bool get_AsBool() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$get_AsBool @ 0xA04F80
		// // public virtual bool get_AsBool() { }
		//
		// void FUN_00a04f80(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0xA05048
	public virtual void set_AsBool(bool value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$set_AsBool @ 0xA05048
		// // public virtual void set_AsBool(bool value) { }
		//
		// undefined8 FUN_00a05048(short param_1)
		//
		// {
		//   short sVar1;
		//   long unaff_x19;
		//
		//   if (param_1 == 0x78) {
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     sVar1 = FUN_00bd4a18();
		//     if (sVar1 == 0x6e) {
		//       if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       sVar1 = FUN_00bd4a18();
		//       if (sVar1 == 0x2d) {
		//         if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar1 = FUN_00bd4a18();
		//         if (sVar1 == 0x2d) {
		//           return 1;
		//         }
		//       }
		//     }
		//   }
		//   return 0;
		// }
	}

	// RVA: 0xA050CC
	public virtual JSONArray get_AsArray() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$get_AsArray @ 0xA050CC
		// // public virtual JSONArray get_AsArray() { }
		//
		// undefined8 FUN_00a050cc(void)
		//
		// {
		//   return 1;
		// }
	}

	// RVA: 0xA0514C
	public virtual JSONClass get_AsObject() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$get_AsObject @ 0xA0514C
		// // public virtual JSONClass get_AsObject() { }
		//
		// void FUN_00a0514c(void)
		//
		// {
		//   long unaff_x23;
		//
		//   if (unaff_x23 == 0) {
		//                     /* try { // try from 00a05150 to 00a05167 has its CatchHandler @ 00a0517c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00b7bc70();
		//   return;
		// }
	}

	// RVA: 0xA051CC
	public static JSONNode op_Implicit(string s) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$op_Implicit @ 0xA051CC
		// // public static JSONNode op_Implicit(string s) { }
		//
		// void FUN_00a051cc(void)
		//
		// {
		//   FUN_00a0520c();
		//   return;
		// }
	}

	// RVA: 0xA05230
	public static string op_Implicit(JSONNode d) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$op_Implicit @ 0xA05230
		// // public static string op_Implicit(JSONNode d) { }
		//
		// undefined8
		// FUN_00a05230(undefined8 param_1,int param_2,int param_3,undefined1 *param_4,undefined1 *param_5)
		//
		// {
		//   bool bVar1;
		//   bool bVar2;
		//   ushort uVar3;
		//   int iVar4;
		//   uint uVar5;
		//   long lVar6;
		//   long lVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   ushort uVar10;
		//   int iVar11;
		//   long unaff_x19;
		//   int iVar12;
		//   undefined8 uVar13;
		//   int iVar14;
		//   uint uVar15;
		//   undefined1 *puStack0000000000000000;
		//
		//   puStack0000000000000000 = param_5;
		//   if ((*(byte *)(unaff_x19 + 0xe89) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01432f68);
		//     *(undefined1 *)(unaff_x19 + 0xe89) = 1;
		//   }
		//   lVar6 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143dad8);
		//   FUN_00b7aa5c(lVar6,0);
		//   *param_4 = 1;
		//   uVar13 = 0;
		//   *puStack0000000000000000 = 0;
		//   if (param_3 - param_2 != 0 && param_2 <= param_3) {
		//     if (((*(byte *)(*(long *)PTR_DAT_0144f420 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0144f420 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar7 = FUN_00d4c9a4(param_1,param_2,param_3 - param_2,0);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00bd47c8(lVar7,0);
		//     iVar14 = 0;
		//     uVar13 = 0;
		//     do {
		//       iVar12 = iVar14;
		//       if (iVar14 < iVar4) {
		//         uVar15 = 0;
		//         bVar1 = false;
		//         bVar2 = true;
		//         do {
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar3 = FUN_00bd4a18(lVar7,iVar12,0);
		//           if (((bVar1) || (iVar4 <= iVar12 + 3)) || (uVar3 != 0x78)) {
		//             if ((0x7f < uVar3) && (bVar2)) {
		//               bVar2 = false;
		//               *param_4 = 0;
		//             }
		//             if (uVar3 < 0xff0e) {
		//               if (uVar3 != 0x2e) {
		//                 uVar10 = 0x3002;
		// LAB_00a053f4:
		//                 if (uVar3 != uVar10) goto LAB_00a053fc;
		//               }
		//             }
		//             else if (uVar3 != 0xff0e) {
		//               uVar10 = 0xff61;
		//               goto LAB_00a053f4;
		//             }
		//             iVar11 = 1;
		//             goto joined_r0x00a054ec;
		//           }
		//           uVar5 = FUN_00a0501c(lVar7,iVar12);
		//           uVar15 = uVar15 | uVar5;
		// LAB_00a053fc:
		//           iVar12 = iVar12 + 1;
		//           bVar1 = true;
		//         } while (iVar12 < iVar4);
		//         iVar11 = 0;
		// joined_r0x00a054ec:
		//         if (!bVar2) {
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar8 = FUN_00bd86c0(lVar7,iVar14,iVar12 - iVar14,0);
		//           if (lVar6 == 0) {
		//                     /* try { // try from 00a0551c to 00a05537 has its CatchHandler @ 00a055f8 */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar8 = FUN_00b7ab94(lVar6,uVar8,0);
		//           if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar8 = FUN_00b7bc70(lVar6,uVar8,0);
		//           goto LAB_00a05554;
		//         }
		//         if ((uVar15 & 1) == 0) goto LAB_00a054ac;
		//         if (lVar7 == 0) {
		//                     /* try { // try from 00a05420 to 00a0543f has its CatchHandler @ 00a05314 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar8 = FUN_00bd86c0(lVar7,iVar14,iVar12 - iVar14,0);
		//         if (lVar6 == 0) {
		//                     /* try { // try from 00a05444 to 00a0545f has its CatchHandler @ 00a05310 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar8 = FUN_00b7bc70(lVar6,uVar8,0);
		//                     /* try { // try from 00a05460 to 00a0546f has its CatchHandler @ 00a0530c */
		//         uVar13 = FUN_00bdc26c(uVar13,uVar8,0);
		//         if (iVar11 != 0) {
		//                     /* try { // try from 00a05480 to 00a0548b has its CatchHandler @ 00a05300 */
		//           uVar13 = FUN_00bdc26c(uVar13,*(undefined8 *)PTR_DAT_0145f960,0);
		//         }
		//         *puStack0000000000000000 = 1;
		//       }
		//       else {
		//         iVar11 = 0;
		// LAB_00a054ac:
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar9 = FUN_00bd86c0(lVar7,iVar14,iVar12 - iVar14,0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar8 = FUN_00bdb460(lVar9,0);
		// LAB_00a05554:
		//         uVar13 = FUN_00bdc26c(uVar13,uVar8,0);
		//         if (iVar11 != 0) {
		//           uVar13 = FUN_00bdc26c(uVar13,*(undefined8 *)PTR_DAT_0145f960,0);
		//           iVar11 = 1;
		//         }
		//       }
		//       iVar14 = iVar12 + iVar11;
		//     } while (iVar14 < iVar4);
		//   }
		//   return uVar13;
		// }
	}

	// RVA: 0xA03590
	public static bool op_Equality(JSONNode a, object b) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$op_Equality @ 0xA03590
		// // public static bool op_Equality(JSONNode a, object b) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a03590(void)
		//
		// {
		//   long lVar1;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_00d90d70();
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a035ac to 00a035cf has its CatchHandler @ 00a03f58 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x273e,*(undefined8 *)PTR_DAT_0145c3b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a035e0 to 00a03603 has its CatchHandler @ 00a03f54 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x273f,*(undefined8 *)PTR_DAT_01427a70,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03614 to 00a03637 has its CatchHandler @ 00a03f50 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2740,*(undefined8 *)PTR_DAT_01442ba0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03648 to 00a0366b has its CatchHandler @ 00a03f4c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2741,*(undefined8 *)PTR_DAT_01445928,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0367c to 00a0369f has its CatchHandler @ 00a03f48 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2742,*(undefined8 *)PTR_DAT_0142aed0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a036b0 to 00a036d3 has its CatchHandler @ 00a03f44 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2743,*(undefined8 *)PTR_DAT_0143f8b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a036e4 to 00a03707 has its CatchHandler @ 00a03f40 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2744,*(undefined8 *)PTR_DAT_0142a210,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03718 to 00a0373b has its CatchHandler @ 00a03f3c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2745,*(undefined8 *)PTR_DAT_01429a80,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0374c to 00a0376f has its CatchHandler @ 00a03f38 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2746,*(undefined8 *)PTR_DAT_0145d600,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03780 to 00a037a3 has its CatchHandler @ 00a03f34 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2747,*(undefined8 *)PTR_DAT_0144bf90,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a037b4 to 00a037d7 has its CatchHandler @ 00a03f30 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2748,*(undefined8 *)PTR_DAT_0145fed8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a037e8 to 00a0380b has its CatchHandler @ 00a03f2c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2749,*(undefined8 *)PTR_DAT_0145df10,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0381c to 00a0383f has its CatchHandler @ 00a03f28 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274a,*(undefined8 *)PTR_DAT_0144d350,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03850 to 00a03873 has its CatchHandler @ 00a03f24 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274b,*(undefined8 *)PTR_DAT_0144ded0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03884 to 00a038a7 has its CatchHandler @ 00a03f20 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274c,*(undefined8 *)PTR_DAT_01457468,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038b8 to 00a038db has its CatchHandler @ 00a03f1c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274d,*(undefined8 *)PTR_DAT_014251f0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038ec to 00a0390f has its CatchHandler @ 00a03f18 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274e,*(undefined8 *)PTR_DAT_01456f78,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03920 to 00a03943 has its CatchHandler @ 00a03f14 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274f,*(undefined8 *)PTR_DAT_01429090,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03954 to 00a03977 has its CatchHandler @ 00a03f10 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2750,*(undefined8 *)PTR_DAT_0144d8b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03988 to 00a039ab has its CatchHandler @ 00a03f0c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2751,*(undefined8 *)PTR_DAT_01446538,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a039bc to 00a039df has its CatchHandler @ 00a03f08 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2752,*(undefined8 *)PTR_DAT_01443738,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a039f0 to 00a03a13 has its CatchHandler @ 00a03f04 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2753,*(undefined8 *)PTR_DAT_01457150,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a24 to 00a03a47 has its CatchHandler @ 00a03f00 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2754,*(undefined8 *)PTR_DAT_0143fde0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a58 to 00a03a7b has its CatchHandler @ 00a03efc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2755,*(undefined8 *)PTR_DAT_01446b48,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a8c to 00a03aaf has its CatchHandler @ 00a03ef8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2756,*(undefined8 *)PTR_DAT_014601a0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03ac0 to 00a03ae3 has its CatchHandler @ 00a03ef4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2757,*(undefined8 *)PTR_DAT_0141f268,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03af4 to 00a03b17 has its CatchHandler @ 00a03ef0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276b,*(undefined8 *)PTR_DAT_0142c1a8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b28 to 00a03b4b has its CatchHandler @ 00a03eec */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276c,*(undefined8 *)PTR_DAT_01421960,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b5c to 00a03b7f has its CatchHandler @ 00a03ee8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276d,*(undefined8 *)PTR_DAT_01442910,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b90 to 00a03bb3 has its CatchHandler @ 00a03ee4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2775,*(undefined8 *)PTR_DAT_01452298,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03bc4 to 00a03be7 has its CatchHandler @ 00a03ee0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2776,*(undefined8 *)PTR_DAT_01442508,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
		//     FUN_00d90d70(lVar1,0x2777,*(undefined8 *)PTR_DAT_01453e58,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03c2c to 00a03c4f has its CatchHandler @ 00a03ed8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2778,*(undefined8 *)PTR_DAT_0144e960,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03c60 to 00a03c83 has its CatchHandler @ 00a03ed4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2779,*(undefined8 *)PTR_DAT_014605f0,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03c94 to 00a03cb7 has its CatchHandler @ 00a03ed0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277a,*(undefined8 *)PTR_DAT_01436a80,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03cc8 to 00a03ceb has its CatchHandler @ 00a03ecc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277b,*(undefined8 *)PTR_DAT_01420470,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277c,*(undefined8 *)PTR_DAT_01450c80,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 != 0) {
		//       FUN_00d90d70(lVar1,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x2afa,*(undefined8 *)PTR_DAT_01429710,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 != 0) {
		//         FUN_00d90d70(lVar1,0x2afb,*(undefined8 *)PTR_DAT_01437b20,*unaff_x22);
		//         lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//         if (lVar1 != 0) {
		//           FUN_00d90d70(lVar1,0x2afc,*(undefined8 *)PTR_DAT_01455170,*unaff_x22);
		//           **(undefined1 **)(*unaff_x21 + 0xb8) = 1;
		//           if (in_stack_00000008._4_1_ != '\0') {
		//             thunk_FUN_005529fc();
		//           }
		//           return;
		//         }
		//                     /* try { // try from 00a03e34 to 00a03e57 has its CatchHandler @ 00a03eb0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* try { // try from 00a03bf8 to 00a03c1b has its CatchHandler @ 00a03edc */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA05280
	public static bool op_Inequality(JSONNode a, object b) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$op_Inequality @ 0xA05280
		// // public static bool op_Inequality(JSONNode a, object b) { }
		//
		// undefined8 FUN_00a05280(void)
		//
		// {
		//   bool bVar1;
		//   bool bVar2;
		//   ushort uVar3;
		//   int iVar4;
		//   uint uVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   ushort uVar9;
		//   int iVar10;
		//   undefined1 *unaff_x20;
		//   long unaff_x21;
		//   int unaff_w22;
		//   int unaff_w24;
		//   int iVar11;
		//   undefined8 uVar12;
		//   int iVar13;
		//   uint uVar14;
		//   undefined1 *in_stack_00000000;
		//
		//   *unaff_x20 = 1;
		//   uVar12 = 0;
		//   *in_stack_00000000 = 0;
		//   if (unaff_w22 < unaff_w24) {
		//     if (((*(byte *)(*(long *)PTR_DAT_0144f420 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0144f420 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar6 = FUN_00d4c9a4();
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00bd47c8(lVar6,0);
		//     iVar13 = 0;
		//     uVar12 = 0;
		//     do {
		//       iVar11 = iVar13;
		//       if (iVar13 < iVar4) {
		//         uVar14 = 0;
		//         bVar1 = false;
		//         bVar2 = true;
		//         do {
		//           if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar3 = FUN_00bd4a18(lVar6,iVar11,0);
		//           if (((bVar1) || (iVar4 <= iVar11 + 3)) || (uVar3 != 0x78)) {
		//             if ((0x7f < uVar3) && (bVar2)) {
		//               bVar2 = false;
		//               *unaff_x20 = 0;
		//             }
		//             if (uVar3 < 0xff0e) {
		//               if (uVar3 != 0x2e) {
		//                 uVar9 = 0x3002;
		// LAB_00a053f4:
		//                 if (uVar3 != uVar9) goto LAB_00a053fc;
		//               }
		//             }
		//             else if (uVar3 != 0xff0e) {
		//               uVar9 = 0xff61;
		//               goto LAB_00a053f4;
		//             }
		//             iVar10 = 1;
		//             goto joined_r0x00a054ec;
		//           }
		//           uVar5 = FUN_00a0501c(lVar6,iVar11);
		//           uVar14 = uVar14 | uVar5;
		// LAB_00a053fc:
		//           iVar11 = iVar11 + 1;
		//           bVar1 = true;
		//         } while (iVar11 < iVar4);
		//         iVar10 = 0;
		// joined_r0x00a054ec:
		//         if (!bVar2) {
		//           if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar7 = FUN_00bd86c0(lVar6,iVar13,iVar11 - iVar13,0);
		//           if (unaff_x21 == 0) {
		//                     /* try { // try from 00a0551c to 00a05537 has its CatchHandler @ 00a055f8 */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar7 = FUN_00b7ab94(unaff_x21,uVar7,0);
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar7 = FUN_00b7bc70(unaff_x21,uVar7,0);
		//           goto LAB_00a05554;
		//         }
		//         if ((uVar14 & 1) == 0) goto LAB_00a054ac;
		//         if (lVar6 == 0) {
		//                     /* try { // try from 00a05420 to 00a0543f has its CatchHandler @ 00a05314 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = FUN_00bd86c0(lVar6,iVar13,iVar11 - iVar13,0);
		//         if (unaff_x21 == 0) {
		//                     /* try { // try from 00a05444 to 00a0545f has its CatchHandler @ 00a05310 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = FUN_00b7bc70(unaff_x21,uVar7,0);
		//                     /* try { // try from 00a05460 to 00a0546f has its CatchHandler @ 00a0530c */
		//         uVar12 = FUN_00bdc26c(uVar12,uVar7,0);
		//         if (iVar10 != 0) {
		//                     /* try { // try from 00a05480 to 00a0548b has its CatchHandler @ 00a05300 */
		//           uVar12 = FUN_00bdc26c(uVar12,*(undefined8 *)PTR_DAT_0145f960,0);
		//         }
		//         *in_stack_00000000 = 1;
		//       }
		//       else {
		//         iVar10 = 0;
		// LAB_00a054ac:
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar8 = FUN_00bd86c0(lVar6,iVar13,iVar11 - iVar13,0);
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar7 = FUN_00bdb460(lVar8,0);
		// LAB_00a05554:
		//         uVar12 = FUN_00bdc26c(uVar12,uVar7,0);
		//         if (iVar10 != 0) {
		//           uVar12 = FUN_00bdc26c(uVar12,*(undefined8 *)PTR_DAT_0145f960,0);
		//           iVar10 = 1;
		//         }
		//       }
		//       iVar13 = iVar11 + iVar10;
		//     } while (iVar13 < iVar4);
		//   }
		//   return uVar12;
		// }
	}

	// RVA: 0xA0529C
	public override bool Equals(object obj) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$Equals @ 0xA0529C
		// // public override bool Equals(object obj) { }
		//
		// undefined8 FUN_00a0529c(void)
		//
		// {
		//   bool bVar1;
		//   bool bVar2;
		//   ushort uVar3;
		//   int iVar4;
		//   uint uVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   ushort uVar9;
		//   int iVar10;
		//   undefined1 *unaff_x20;
		//   long unaff_x21;
		//   int iVar11;
		//   undefined8 uVar12;
		//   int iVar13;
		//   uint uVar14;
		//   undefined1 *in_stack_00000000;
		//
		//   if (((*(byte *)(*(long *)PTR_DAT_0144f420 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144f420 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar6 = FUN_00d4c9a4();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = FUN_00bd47c8(lVar6,0);
		//   iVar13 = 0;
		//   uVar12 = 0;
		//   do {
		//     iVar11 = iVar13;
		//     if (iVar13 < iVar4) {
		//       uVar14 = 0;
		//       bVar1 = false;
		//       bVar2 = true;
		//       do {
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = FUN_00bd4a18(lVar6,iVar11,0);
		//         if (((bVar1) || (iVar4 <= iVar11 + 3)) || (uVar3 != 0x78)) {
		//           if ((0x7f < uVar3) && (bVar2)) {
		//             bVar2 = false;
		//             *unaff_x20 = 0;
		//           }
		//           if (uVar3 < 0xff0e) {
		//             if (uVar3 != 0x2e) {
		//               uVar9 = 0x3002;
		// LAB_00a053f4:
		//               if (uVar3 != uVar9) goto LAB_00a053fc;
		//             }
		//           }
		//           else if (uVar3 != 0xff0e) {
		//             uVar9 = 0xff61;
		//             goto LAB_00a053f4;
		//           }
		//           iVar10 = 1;
		//           goto joined_r0x00a054ec;
		//         }
		//         uVar5 = FUN_00a0501c(lVar6,iVar11);
		//         uVar14 = uVar14 | uVar5;
		// LAB_00a053fc:
		//         iVar11 = iVar11 + 1;
		//         bVar1 = true;
		//       } while (iVar11 < iVar4);
		//       iVar10 = 0;
		// joined_r0x00a054ec:
		//       if (!bVar2) {
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = FUN_00bd86c0(lVar6,iVar13,iVar11 - iVar13,0);
		//         if (unaff_x21 == 0) {
		//                     /* try { // try from 00a0551c to 00a05537 has its CatchHandler @ 00a055f8 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = FUN_00b7ab94(unaff_x21,uVar7,0);
		//         if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = FUN_00b7bc70(unaff_x21,uVar7,0);
		//         goto LAB_00a05554;
		//       }
		//       if ((uVar14 & 1) == 0) goto LAB_00a054ac;
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a05420 to 00a0543f has its CatchHandler @ 00a05314 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = FUN_00bd86c0(lVar6,iVar13,iVar11 - iVar13,0);
		//       if (unaff_x21 == 0) {
		//                     /* try { // try from 00a05444 to 00a0545f has its CatchHandler @ 00a05310 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = FUN_00b7bc70(unaff_x21,uVar7,0);
		//                     /* try { // try from 00a05460 to 00a0546f has its CatchHandler @ 00a0530c */
		//       uVar12 = FUN_00bdc26c(uVar12,uVar7,0);
		//       if (iVar10 != 0) {
		//                     /* try { // try from 00a05480 to 00a0548b has its CatchHandler @ 00a05300 */
		//         uVar12 = FUN_00bdc26c(uVar12,*(undefined8 *)PTR_DAT_0145f960,0);
		//       }
		//       *in_stack_00000000 = 1;
		//     }
		//     else {
		//       iVar10 = 0;
		// LAB_00a054ac:
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar8 = FUN_00bd86c0(lVar6,iVar13,iVar11 - iVar13,0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar7 = FUN_00bdb460(lVar8,0);
		// LAB_00a05554:
		//       uVar12 = FUN_00bdc26c(uVar12,uVar7,0);
		//       if (iVar10 != 0) {
		//         uVar12 = FUN_00bdc26c(uVar12,*(undefined8 *)PTR_DAT_0145f960,0);
		//         iVar10 = 1;
		//       }
		//     }
		//     iVar13 = iVar11 + iVar10;
		//     if (iVar4 <= iVar13) {
		//       return uVar12;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0xA0451C
	public override int GetHashCode() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$GetHashCode @ 0xA0451C
		// // public override int GetHashCode() { }
		//
		// void FUN_00a0451c(long *param_1)
		//
		// {
		//   undefined8 in_x10;
		//
		//   **(undefined8 **)(*param_1 + 0xb8) = in_x10;
		//   *(undefined1 *)(*(long *)(*param_1 + 0xb8) + 8) = 1;
		//   return;
		// }
	}

	// RVA: 0xA02CA4
	internal static string Escape(string aText) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$Escape @ 0xA02CA4
		// // internal static string Escape(string aText) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a02ca4(undefined4 *param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined *puVar5;
		//   long lVar6;
		//   char *pcVar7;
		//   long unaff_x19;
		//   undefined8 uVar8;
		//   char cStack000000000000000c;
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x19 + 0xe7c) = 1;
		//   puVar3 = PTR_DAT_0144fdc0;
		//   cStack000000000000000c = 0;
		//   lVar6 = *(long *)PTR_DAT_0144fdc0;
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar6 = *(long *)puVar3;
		//   }
		//   pcVar7 = *(char **)(lVar6 + 0xb8);
		//   if (*pcVar7 == '\0') {
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       pcVar7 = *(char **)(*(long *)puVar3 + 0xb8);
		//     }
		//     uVar8 = *(undefined8 *)(pcVar7 + 8);
		//     cStack000000000000000c = '\0';
		//                     /* try { // try from 00a02d0c to 00a02d33 has its CatchHandler @ 00a04000 */
		//     FUN_00b88950(uVar8,&stack0x0000000c,0);
		//     lVar6 = *(long *)puVar3;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar6 = *(long *)puVar3;
		//     }
		//     pcVar7 = *(char **)(lVar6 + 0xb8);
		//     if (*pcVar7 == '\0') {
		//       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//                     /* try { // try from 00a02d5c to 00a02d5f has its CatchHandler @ 00a03eac */
		//         FUN_005013d0();
		//         pcVar7 = *(char **)(*(long *)puVar3 + 0xb8);
		//       }
		//       puVar5 = PTR_DAT_014614b0;
		//       if (*(long *)(pcVar7 + 8) == 0) {
		//                     /* try { // try from 00a02d70 to 00a02d9b has its CatchHandler @ 00a03ffc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(*(long *)(pcVar7 + 8),0,*(undefined8 *)PTR_DAT_01443e28,
		//                    *(undefined8 *)PTR_DAT_014614b0);
		//       puVar1 = PTR_DAT_01432760;
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a02dac to 00a02dcf has its CatchHandler @ 00a03ff8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,2,*(undefined8 *)PTR_DAT_01432760,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a02de0 to 00a02dfb has its CatchHandler @ 00a03ff4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,3,*(undefined8 *)puVar1,*(undefined8 *)puVar5);
		//       puVar1 = PTR_DAT_01441af0;
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a02e0c to 00a02e2f has its CatchHandler @ 00a03ff0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,4,*(undefined8 *)PTR_DAT_01441af0,*(undefined8 *)puVar5);
		//       puVar2 = PTR_DAT_0143b958;
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a02e40 to 00a02e63 has its CatchHandler @ 00a03fec */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,5,*(undefined8 *)PTR_DAT_0143b958,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a02e74 to 00a02e97 has its CatchHandler @ 00a03fe8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,6,*(undefined8 *)PTR_DAT_0143ffb0,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a02ea8 to 00a02ecb has its CatchHandler @ 00a03fe4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0xd,*(undefined8 *)PTR_DAT_01437878,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a02edc to 00a02eff has its CatchHandler @ 00a03fe0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0xe,*(undefined8 *)PTR_DAT_014435e8,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a02f10 to 00a02f33 has its CatchHandler @ 00a03fdc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x11,*(undefined8 *)PTR_DAT_014585d8,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a02f44 to 00a02f67 has its CatchHandler @ 00a03fd8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x12,*(undefined8 *)PTR_DAT_014209a8,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a02f78 to 00a02f9b has its CatchHandler @ 00a03fd4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x18,*(undefined8 *)PTR_DAT_0145c468,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a02fac to 00a02fcf has its CatchHandler @ 00a03fd0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x1f,*(undefined8 *)PTR_DAT_01430340,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a02fe0 to 00a03003 has its CatchHandler @ 00a03fcc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x20,*(undefined8 *)PTR_DAT_01450cf0,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03014 to 00a03037 has its CatchHandler @ 00a03fc8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x21,*(undefined8 *)PTR_DAT_01457960,*(undefined8 *)puVar5);
		//       puVar4 = PTR_DAT_0145f728;
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03048 to 00a0306b has its CatchHandler @ 00a03fc4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x32,*(undefined8 *)PTR_DAT_0145f728,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a0307c to 00a0309f has its CatchHandler @ 00a03fc0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x37,*(undefined8 *)PTR_DAT_01457c78,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a030b0 to 00a030d3 has its CatchHandler @ 00a03fbc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x57,*(undefined8 *)PTR_DAT_01440630,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a030e4 to 00a03107 has its CatchHandler @ 00a03fb8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x78,*(undefined8 *)PTR_DAT_01448ef8,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03118 to 00a0313b has its CatchHandler @ 00a03fb4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x7b,*(undefined8 *)PTR_DAT_01455128,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a0314c to 00a0316f has its CatchHandler @ 00a03fb0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x7f,*(undefined8 *)PTR_DAT_01420b20,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03180 to 00a031a3 has its CatchHandler @ 00a03fac */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0xb7,*(undefined8 *)PTR_DAT_0144cec8,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a031b4 to 00a031d7 has its CatchHandler @ 00a03fa8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x10b,*(undefined8 *)PTR_DAT_0145e908,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a031e8 to 00a0320b has its CatchHandler @ 00a03fa4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x3e3,*(undefined8 *)PTR_DAT_0141f430,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a0321c to 00a0323f has its CatchHandler @ 00a03fa0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,6000,*(undefined8 *)PTR_DAT_0144fc68,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03250 to 00a03273 has its CatchHandler @ 00a03f9c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2714,*(undefined8 *)PTR_DAT_0143b5d0,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03284 to 00a032a7 has its CatchHandler @ 00a03f98 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2719,*(undefined8 *)PTR_DAT_01425268,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a032b8 to 00a032d3 has its CatchHandler @ 00a03f94 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x271d,*(undefined8 *)puVar2,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a032e4 to 00a03307 has its CatchHandler @ 00a03f90 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x271e,*(undefined8 *)PTR_DAT_01453d28,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03318 to 00a0333b has its CatchHandler @ 00a03f8c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2726,*(undefined8 *)PTR_DAT_01425df0,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a0334c to 00a03367 has its CatchHandler @ 00a03f88 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2728,*(undefined8 *)puVar1,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03378 to 00a0339b has its CatchHandler @ 00a03f84 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2733,*(undefined8 *)PTR_DAT_0142a3e8,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a033ac to 00a033cf has its CatchHandler @ 00a03f80 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2734,*(undefined8 *)PTR_DAT_01424748,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a033e0 to 00a03403 has its CatchHandler @ 00a03f7c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2735,*(undefined8 *)PTR_DAT_01443328,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03414 to 00a03437 has its CatchHandler @ 00a03f78 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2736,*(undefined8 *)PTR_DAT_0144fc50,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03448 to 00a0346b has its CatchHandler @ 00a03f74 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2737,*(undefined8 *)PTR_DAT_0143c210,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a0347c to 00a0349f has its CatchHandler @ 00a03f70 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2738,*(undefined8 *)PTR_DAT_0142b7c0,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a034b0 to 00a034d3 has its CatchHandler @ 00a03f6c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2739,*(undefined8 *)PTR_DAT_0142fc40,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a034e4 to 00a03507 has its CatchHandler @ 00a03f68 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x273a,*(undefined8 *)PTR_DAT_01426038,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03518 to 00a0353b has its CatchHandler @ 00a03f64 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x273b,*(undefined8 *)PTR_DAT_01433300,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a0354c to 00a0356f has its CatchHandler @ 00a03f60 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x273c,*(undefined8 *)PTR_DAT_014309a0,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03580 to 00a0359b has its CatchHandler @ 00a03f5c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x273d,*(undefined8 *)puVar4,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a035ac to 00a035cf has its CatchHandler @ 00a03f58 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x273e,*(undefined8 *)PTR_DAT_0145c3b8,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a035e0 to 00a03603 has its CatchHandler @ 00a03f54 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x273f,*(undefined8 *)PTR_DAT_01427a70,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03614 to 00a03637 has its CatchHandler @ 00a03f50 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2740,*(undefined8 *)PTR_DAT_01442ba0,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03648 to 00a0366b has its CatchHandler @ 00a03f4c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2741,*(undefined8 *)PTR_DAT_01445928,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a0367c to 00a0369f has its CatchHandler @ 00a03f48 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2742,*(undefined8 *)PTR_DAT_0142aed0,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a036b0 to 00a036d3 has its CatchHandler @ 00a03f44 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2743,*(undefined8 *)PTR_DAT_0143f8b8,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a036e4 to 00a03707 has its CatchHandler @ 00a03f40 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2744,*(undefined8 *)PTR_DAT_0142a210,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03718 to 00a0373b has its CatchHandler @ 00a03f3c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2745,*(undefined8 *)PTR_DAT_01429a80,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a0374c to 00a0376f has its CatchHandler @ 00a03f38 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2746,*(undefined8 *)PTR_DAT_0145d600,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03780 to 00a037a3 has its CatchHandler @ 00a03f34 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2747,*(undefined8 *)PTR_DAT_0144bf90,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a037b4 to 00a037d7 has its CatchHandler @ 00a03f30 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2748,*(undefined8 *)PTR_DAT_0145fed8,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a037e8 to 00a0380b has its CatchHandler @ 00a03f2c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2749,*(undefined8 *)PTR_DAT_0145df10,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a0381c to 00a0383f has its CatchHandler @ 00a03f28 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x274a,*(undefined8 *)PTR_DAT_0144d350,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03850 to 00a03873 has its CatchHandler @ 00a03f24 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x274b,*(undefined8 *)PTR_DAT_0144ded0,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03884 to 00a038a7 has its CatchHandler @ 00a03f20 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x274c,*(undefined8 *)PTR_DAT_01457468,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a038b8 to 00a038db has its CatchHandler @ 00a03f1c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x274d,*(undefined8 *)PTR_DAT_014251f0,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a038ec to 00a0390f has its CatchHandler @ 00a03f18 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x274e,*(undefined8 *)PTR_DAT_01456f78,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03920 to 00a03943 has its CatchHandler @ 00a03f14 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x274f,*(undefined8 *)PTR_DAT_01429090,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03954 to 00a03977 has its CatchHandler @ 00a03f10 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2750,*(undefined8 *)PTR_DAT_0144d8b8,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03988 to 00a039ab has its CatchHandler @ 00a03f0c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2751,*(undefined8 *)PTR_DAT_01446538,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a039bc to 00a039df has its CatchHandler @ 00a03f08 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2752,*(undefined8 *)PTR_DAT_01443738,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a039f0 to 00a03a13 has its CatchHandler @ 00a03f04 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2753,*(undefined8 *)PTR_DAT_01457150,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03a24 to 00a03a47 has its CatchHandler @ 00a03f00 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2754,*(undefined8 *)PTR_DAT_0143fde0,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03a58 to 00a03a7b has its CatchHandler @ 00a03efc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2755,*(undefined8 *)PTR_DAT_01446b48,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03a8c to 00a03aaf has its CatchHandler @ 00a03ef8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2756,*(undefined8 *)PTR_DAT_014601a0,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03ac0 to 00a03ae3 has its CatchHandler @ 00a03ef4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2757,*(undefined8 *)PTR_DAT_0141f268,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03af4 to 00a03b17 has its CatchHandler @ 00a03ef0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x276b,*(undefined8 *)PTR_DAT_0142c1a8,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03b28 to 00a03b4b has its CatchHandler @ 00a03eec */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x276c,*(undefined8 *)PTR_DAT_01421960,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03b5c to 00a03b7f has its CatchHandler @ 00a03ee8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x276d,*(undefined8 *)PTR_DAT_01442910,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03b90 to 00a03bb3 has its CatchHandler @ 00a03ee4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2775,*(undefined8 *)PTR_DAT_01452298,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03bc4 to 00a03be7 has its CatchHandler @ 00a03ee0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2776,*(undefined8 *)PTR_DAT_01442508,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03bf8 to 00a03c1b has its CatchHandler @ 00a03edc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2777,*(undefined8 *)PTR_DAT_01453e58,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03c2c to 00a03c4f has its CatchHandler @ 00a03ed8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2778,*(undefined8 *)PTR_DAT_0144e960,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03c60 to 00a03c83 has its CatchHandler @ 00a03ed4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2779,*(undefined8 *)PTR_DAT_014605f0,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03c94 to 00a03cb7 has its CatchHandler @ 00a03ed0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x277a,*(undefined8 *)PTR_DAT_01436a80,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03cc8 to 00a03ceb has its CatchHandler @ 00a03ecc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x277b,*(undefined8 *)PTR_DAT_01420470,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x277c,*(undefined8 *)PTR_DAT_01450c80,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2780,*(undefined8 *)PTR_DAT_01436138,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2afa,*(undefined8 *)PTR_DAT_01429710,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2afb,*(undefined8 *)PTR_DAT_01437b20,*(undefined8 *)puVar5);
		//       lVar6 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a03e34 to 00a03e57 has its CatchHandler @ 00a03eb0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar6,0x2afc,*(undefined8 *)PTR_DAT_01455170,*(undefined8 *)puVar5);
		//       **(undefined1 **)(*(long *)puVar3 + 0xb8) = 1;
		//     }
		//     if (cStack000000000000000c != '\0') {
		//       thunk_FUN_005529fc(uVar8,0);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA00008
	public static JSONNode Parse(string aJSON) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$Parse @ 0xA00008
		// // public static JSONNode Parse(string aJSON) { }
		//
		// void _Unwind_Resume(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0xA052A8
	public virtual void Serialize(BinaryWriter aWriter) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$Serialize @ 0xA052A8
		// // public virtual void Serialize(BinaryWriter aWriter) { }
		//
		// undefined8 FUN_00a052a8(long param_1)
		//
		// {
		//   bool bVar1;
		//   bool bVar2;
		//   ushort uVar3;
		//   int iVar4;
		//   uint uVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   ushort uVar9;
		//   int iVar10;
		//   undefined1 *unaff_x20;
		//   long unaff_x21;
		//   int iVar11;
		//   undefined8 uVar12;
		//   int iVar13;
		//   uint uVar14;
		//   undefined1 *in_stack_00000000;
		//
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar6 = FUN_00d4c9a4();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = FUN_00bd47c8(lVar6,0);
		//   iVar13 = 0;
		//   uVar12 = 0;
		//   do {
		//     iVar11 = iVar13;
		//     if (iVar13 < iVar4) {
		//       uVar14 = 0;
		//       bVar1 = false;
		//       bVar2 = true;
		//       do {
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = FUN_00bd4a18(lVar6,iVar11,0);
		//         if (((bVar1) || (iVar4 <= iVar11 + 3)) || (uVar3 != 0x78)) {
		//           if ((0x7f < uVar3) && (bVar2)) {
		//             bVar2 = false;
		//             *unaff_x20 = 0;
		//           }
		//           if (uVar3 < 0xff0e) {
		//             if (uVar3 != 0x2e) {
		//               uVar9 = 0x3002;
		// LAB_00a053f4:
		//               if (uVar3 != uVar9) goto LAB_00a053fc;
		//             }
		//           }
		//           else if (uVar3 != 0xff0e) {
		//             uVar9 = 0xff61;
		//             goto LAB_00a053f4;
		//           }
		//           iVar10 = 1;
		//           goto joined_r0x00a054ec;
		//         }
		//         uVar5 = FUN_00a0501c(lVar6,iVar11);
		//         uVar14 = uVar14 | uVar5;
		// LAB_00a053fc:
		//         iVar11 = iVar11 + 1;
		//         bVar1 = true;
		//       } while (iVar11 < iVar4);
		//       iVar10 = 0;
		// joined_r0x00a054ec:
		//       if (!bVar2) {
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = FUN_00bd86c0(lVar6,iVar13,iVar11 - iVar13,0);
		//         if (unaff_x21 == 0) {
		//                     /* try { // try from 00a0551c to 00a05537 has its CatchHandler @ 00a055f8 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = FUN_00b7ab94(unaff_x21,uVar7,0);
		//         if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = FUN_00b7bc70(unaff_x21,uVar7,0);
		//         goto LAB_00a05554;
		//       }
		//       if ((uVar14 & 1) == 0) goto LAB_00a054ac;
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a05420 to 00a0543f has its CatchHandler @ 00a05314 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = FUN_00bd86c0(lVar6,iVar13,iVar11 - iVar13,0);
		//       if (unaff_x21 == 0) {
		//                     /* try { // try from 00a05444 to 00a0545f has its CatchHandler @ 00a05310 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = FUN_00b7bc70(unaff_x21,uVar7,0);
		//                     /* try { // try from 00a05460 to 00a0546f has its CatchHandler @ 00a0530c */
		//       uVar12 = FUN_00bdc26c(uVar12,uVar7,0);
		//       if (iVar10 != 0) {
		//                     /* try { // try from 00a05480 to 00a0548b has its CatchHandler @ 00a05300 */
		//         uVar12 = FUN_00bdc26c(uVar12,*(undefined8 *)PTR_DAT_0145f960,0);
		//       }
		//       *in_stack_00000000 = 1;
		//     }
		//     else {
		//       iVar10 = 0;
		// LAB_00a054ac:
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar8 = FUN_00bd86c0(lVar6,iVar13,iVar11 - iVar13,0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar7 = FUN_00bdb460(lVar8,0);
		// LAB_00a05554:
		//       uVar12 = FUN_00bdc26c(uVar12,uVar7,0);
		//       if (iVar10 != 0) {
		//         uVar12 = FUN_00bdc26c(uVar12,*(undefined8 *)PTR_DAT_0145f960,0);
		//         iVar10 = 1;
		//       }
		//     }
		//     iVar13 = iVar11 + iVar10;
		//     if (iVar4 <= iVar13) {
		//       return uVar12;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0xA052AC
	public void SaveToStream(Stream aData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$SaveToStream @ 0xA052AC
		// // public void SaveToStream(Stream aData) { }
		//
		// undefined8 FUN_00a052ac(long param_1)
		//
		// {
		//   bool bVar1;
		//   bool bVar2;
		//   ushort uVar3;
		//   int iVar4;
		//   uint uVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   uint in_w8;
		//   ushort uVar9;
		//   int iVar10;
		//   undefined1 *unaff_x20;
		//   long unaff_x21;
		//   int iVar11;
		//   undefined8 uVar12;
		//   int iVar13;
		//   uint uVar14;
		//   undefined1 *in_stack_00000000;
		//
		//   if (((in_w8 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar6 = FUN_00d4c9a4();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = FUN_00bd47c8(lVar6,0);
		//   iVar13 = 0;
		//   uVar12 = 0;
		//   do {
		//     iVar11 = iVar13;
		//     if (iVar13 < iVar4) {
		//       uVar14 = 0;
		//       bVar1 = false;
		//       bVar2 = true;
		//       do {
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = FUN_00bd4a18(lVar6,iVar11,0);
		//         if (((bVar1) || (iVar4 <= iVar11 + 3)) || (uVar3 != 0x78)) {
		//           if ((0x7f < uVar3) && (bVar2)) {
		//             bVar2 = false;
		//             *unaff_x20 = 0;
		//           }
		//           if (uVar3 < 0xff0e) {
		//             if (uVar3 != 0x2e) {
		//               uVar9 = 0x3002;
		// LAB_00a053f4:
		//               if (uVar3 != uVar9) goto LAB_00a053fc;
		//             }
		//           }
		//           else if (uVar3 != 0xff0e) {
		//             uVar9 = 0xff61;
		//             goto LAB_00a053f4;
		//           }
		//           iVar10 = 1;
		//           goto joined_r0x00a054ec;
		//         }
		//         uVar5 = FUN_00a0501c(lVar6,iVar11);
		//         uVar14 = uVar14 | uVar5;
		// LAB_00a053fc:
		//         iVar11 = iVar11 + 1;
		//         bVar1 = true;
		//       } while (iVar11 < iVar4);
		//       iVar10 = 0;
		// joined_r0x00a054ec:
		//       if (!bVar2) {
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = FUN_00bd86c0(lVar6,iVar13,iVar11 - iVar13,0);
		//         if (unaff_x21 == 0) {
		//                     /* try { // try from 00a0551c to 00a05537 has its CatchHandler @ 00a055f8 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = FUN_00b7ab94(unaff_x21,uVar7,0);
		//         if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = FUN_00b7bc70(unaff_x21,uVar7,0);
		//         goto LAB_00a05554;
		//       }
		//       if ((uVar14 & 1) == 0) goto LAB_00a054ac;
		//       if (lVar6 == 0) {
		//                     /* try { // try from 00a05420 to 00a0543f has its CatchHandler @ 00a05314 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = FUN_00bd86c0(lVar6,iVar13,iVar11 - iVar13,0);
		//       if (unaff_x21 == 0) {
		//                     /* try { // try from 00a05444 to 00a0545f has its CatchHandler @ 00a05310 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = FUN_00b7bc70(unaff_x21,uVar7,0);
		//                     /* try { // try from 00a05460 to 00a0546f has its CatchHandler @ 00a0530c */
		//       uVar12 = FUN_00bdc26c(uVar12,uVar7,0);
		//       if (iVar10 != 0) {
		//                     /* try { // try from 00a05480 to 00a0548b has its CatchHandler @ 00a05300 */
		//         uVar12 = FUN_00bdc26c(uVar12,*(undefined8 *)PTR_DAT_0145f960,0);
		//       }
		//       *in_stack_00000000 = 1;
		//     }
		//     else {
		//       iVar10 = 0;
		// LAB_00a054ac:
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar8 = FUN_00bd86c0(lVar6,iVar13,iVar11 - iVar13,0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar7 = FUN_00bdb460(lVar8,0);
		// LAB_00a05554:
		//       uVar12 = FUN_00bdc26c(uVar12,uVar7,0);
		//       if (iVar10 != 0) {
		//         uVar12 = FUN_00bdc26c(uVar12,*(undefined8 *)PTR_DAT_0145f960,0);
		//         iVar10 = 1;
		//       }
		//     }
		//     iVar13 = iVar11 + iVar10;
		//     if (iVar4 <= iVar13) {
		//       return uVar12;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0xA0532C
	public void SaveToCompressedStream(Stream aData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$SaveToCompressedStream @ 0xA0532C
		// // public void SaveToCompressedStream(Stream aData) { }
		//
		// undefined8 FUN_00a0532c(undefined8 *param_1)
		//
		// {
		//   bool bVar1;
		//   bool bVar2;
		//   ushort uVar3;
		//   uint uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   undefined8 *puVar8;
		//   uint uVar9;
		//   long in_x9;
		//   int unaff_w19;
		//   undefined1 *unaff_x20;
		//   long unaff_x22;
		//   int unaff_w23;
		//   int unaff_w24;
		//   undefined8 unaff_x25;
		//   uint uVar10;
		//   undefined8 *unaff_x27;
		//   int unaff_w28;
		//   undefined1 *in_stack_00000000;
		//   long in_stack_00000008;
		//
		//                     /* try { // try from 00a05338 to 00a0533b has its CatchHandler @ 00a055ec */
		//   uVar5 = FUN_004e94bc(**(undefined8 **)(in_x9 + 0x3a8),*param_1);
		//   if ((uVar5 & 1) == 0) {
		//     puVar8 = (undefined8 *)__cxa_allocate_exception(8);
		//     *puVar8 = *unaff_x27;
		//                     /* try { // try from 00a055d4 to 00a055e3 has its CatchHandler @ 00a055e8 */
		//                     /* WARNING: Subroutine does not return */
		//     __cxa_throw(puVar8,&PTR_PTR____class_type_info_0132a620,0);
		//   }
		//   __cxa_end_catch();
		// joined_r0x00a05344:
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar6 = FUN_00bd86c0();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar7 = FUN_00bdb460(lVar6,0);
		// LAB_00a05554:
		//   unaff_x25 = FUN_00bdc26c(unaff_x25,uVar7,0);
		//   if (unaff_w19 != 0) {
		//     unaff_x25 = FUN_00bdc26c(unaff_x25,*(undefined8 *)PTR_DAT_0145f960,0);
		//     unaff_w19 = 1;
		//   }
		//   do {
		//     unaff_w24 = unaff_w24 + unaff_w19;
		//     if (unaff_w23 <= unaff_w24) {
		//       return unaff_x25;
		//     }
		//     if (unaff_w23 <= unaff_w24) {
		//       unaff_w19 = 0;
		//       goto joined_r0x00a05344;
		//     }
		//     uVar10 = 0;
		//     bVar1 = false;
		//     bVar2 = true;
		//     do {
		//       if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = FUN_00bd4a18();
		//       if (((bVar1) || (unaff_w23 <= unaff_w24 + 3)) || (uVar3 != 0x78)) {
		//         uVar4 = (uint)uVar3;
		//         if ((0x7f < uVar4) && (bVar2)) {
		//           bVar2 = false;
		//           *unaff_x20 = 0;
		//         }
		//         if (unaff_w28 < (int)uVar4) {
		//           if (uVar4 != 0xff0e) {
		//             uVar9 = 0xff61;
		//             goto LAB_00a053f4;
		//           }
		//         }
		//         else if (uVar4 != 0x2e) {
		//           uVar9 = 0x3002;
		// LAB_00a053f4:
		//           if (uVar4 != uVar9) goto LAB_00a053fc;
		//         }
		//         unaff_w19 = 1;
		//         goto joined_r0x00a054ec;
		//       }
		//       uVar4 = FUN_00a0501c();
		//       uVar10 = uVar10 | uVar4;
		// LAB_00a053fc:
		//       unaff_w24 = unaff_w24 + 1;
		//       bVar1 = true;
		//     } while (unaff_w24 < unaff_w23);
		//     unaff_w19 = 0;
		// joined_r0x00a054ec:
		//     if (!bVar2) break;
		//     if ((uVar10 & 1) == 0) goto joined_r0x00a05344;
		//     if (unaff_x22 == 0) {
		//                     /* try { // try from 00a05420 to 00a0543f has its CatchHandler @ 00a05314 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = FUN_00bd86c0();
		//     if (in_stack_00000008 == 0) {
		//                     /* try { // try from 00a05444 to 00a0545f has its CatchHandler @ 00a05310 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = FUN_00b7bc70(in_stack_00000008,uVar7,0);
		//                     /* try { // try from 00a05460 to 00a0546f has its CatchHandler @ 00a0530c */
		//     unaff_x25 = FUN_00bdc26c(unaff_x25,uVar7,0);
		//     if (unaff_w19 != 0) {
		//                     /* try { // try from 00a05480 to 00a0548b has its CatchHandler @ 00a05300 */
		//       unaff_x25 = FUN_00bdc26c(unaff_x25,*(undefined8 *)PTR_DAT_0145f960,0);
		//     }
		//     *in_stack_00000000 = 1;
		//   } while( true );
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = FUN_00bd86c0();
		//   if (in_stack_00000008 == 0) {
		//                     /* try { // try from 00a0551c to 00a05537 has its CatchHandler @ 00a055f8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = FUN_00b7ab94(in_stack_00000008,uVar7,0);
		//   if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = FUN_00b7bc70(in_stack_00000008,uVar7,0);
		//   goto LAB_00a05554;
		// }
	}

	// RVA: 0xA053A0
	public void SaveToCompressedFile(string aFileName) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$SaveToCompressedFile @ 0xA053A0
		// // public void SaveToCompressedFile(string aFileName) { }
		//
		// undefined8 FUN_00a053a0(void)
		//
		// {
		//   bool bVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   uint in_w8;
		//   int iVar6;
		//   undefined1 *unaff_x20;
		//   uint unaff_w21;
		//   long unaff_x22;
		//   int unaff_w23;
		//   int unaff_w24;
		//   undefined8 unaff_x25;
		//   uint unaff_w27;
		//   int unaff_w28;
		//   undefined1 *in_stack_00000000;
		//   long in_stack_00000008;
		//
		//   while( true ) {
		//     if (unaff_w28 < (int)in_w8) {
		//       if (in_w8 == 0xff0e) break;
		//       uVar3 = 0xff61;
		//     }
		//     else {
		//       if (in_w8 == 0x2e) break;
		//       uVar3 = 0x3002;
		//     }
		//     if (in_w8 == uVar3) break;
		//     while( true ) {
		//       unaff_w24 = unaff_w24 + 1;
		//       bVar1 = true;
		//       if (unaff_w23 <= unaff_w24) {
		//         iVar6 = 0;
		//         if ((unaff_w21 & 1) == 0) goto LAB_00a054f0;
		// LAB_00a05414:
		//         if ((unaff_w27 & 1) == 0) goto LAB_00a054ac;
		//         if (unaff_x22 == 0) {
		//                     /* try { // try from 00a05420 to 00a0543f has its CatchHandler @ 00a05314 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = FUN_00bd86c0();
		//         if (in_stack_00000008 == 0) {
		//                     /* try { // try from 00a05444 to 00a0545f has its CatchHandler @ 00a05310 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = FUN_00b7bc70(in_stack_00000008,uVar4,0);
		//                     /* try { // try from 00a05460 to 00a0546f has its CatchHandler @ 00a0530c */
		//         unaff_x25 = FUN_00bdc26c(unaff_x25,uVar4,0);
		//         if (iVar6 != 0) {
		//                     /* try { // try from 00a05480 to 00a0548b has its CatchHandler @ 00a05300 */
		//           unaff_x25 = FUN_00bdc26c(unaff_x25,*(undefined8 *)PTR_DAT_0145f960,0);
		//         }
		//         *in_stack_00000000 = 1;
		//         while( true ) {
		//           unaff_w24 = unaff_w24 + iVar6;
		//           if (unaff_w23 <= unaff_w24) {
		//             return unaff_x25;
		//           }
		//           if (unaff_w24 < unaff_w23) break;
		//           iVar6 = 0;
		// LAB_00a054ac:
		//           if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar5 = FUN_00bd86c0();
		//           if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           uVar4 = FUN_00bdb460(lVar5,0);
		// LAB_00a05554:
		//           unaff_x25 = FUN_00bdc26c(unaff_x25,uVar4,0);
		//           if (iVar6 != 0) {
		//             unaff_x25 = FUN_00bdc26c(unaff_x25,*(undefined8 *)PTR_DAT_0145f960,0);
		//             iVar6 = 1;
		//           }
		//         }
		//         unaff_w27 = 0;
		//         bVar1 = false;
		//         unaff_w21 = 1;
		//       }
		//       if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = FUN_00bd4a18();
		//       if (((bVar1) || (unaff_w23 <= unaff_w24 + 3)) || (uVar2 != 0x78)) break;
		//       uVar3 = FUN_00a0501c();
		//       unaff_w27 = unaff_w27 | uVar3;
		//     }
		//     in_w8 = (uint)uVar2;
		//     if ((0x7f < in_w8) && (((unaff_w21 ^ 1) & 1) == 0)) {
		//       unaff_w21 = 0;
		//       *unaff_x20 = 0;
		//     }
		//   }
		//   iVar6 = 1;
		//   if ((unaff_w21 & 1) != 0) goto LAB_00a05414;
		// LAB_00a054f0:
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = FUN_00bd86c0();
		//   if (in_stack_00000008 == 0) {
		//                     /* try { // try from 00a0551c to 00a05537 has its CatchHandler @ 00a055f8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = FUN_00b7ab94(in_stack_00000008,uVar4,0);
		//   if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = FUN_00b7bc70(in_stack_00000008,uVar4,0);
		//   goto LAB_00a05554;
		// }
	}

	// RVA: 0xA05414
	public string SaveToCompressedBase64() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$SaveToCompressedBase64 @ 0xA05414
		// // public string SaveToCompressedBase64() { }
		//
		// undefined8 FUN_00a05414(void)
		//
		// {
		//   bool bVar1;
		//   bool bVar2;
		//   ushort uVar3;
		//   uint uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   uint uVar7;
		//   uint unaff_w19;
		//   undefined1 *unaff_x20;
		//   long unaff_x22;
		//   int unaff_w23;
		//   int unaff_w24;
		//   undefined8 unaff_x25;
		//   uint unaff_w27;
		//   int unaff_w28;
		//   undefined1 *in_stack_00000000;
		//   long in_stack_00000008;
		//
		// code_r0x00a05414:
		//   if ((unaff_w27 & 1) == 0) goto LAB_00a054ac;
		//   if (unaff_x22 == 0) {
		//                     /* try { // try from 00a05420 to 00a0543f has its CatchHandler @ 00a05314 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = FUN_00bd86c0();
		//   if (in_stack_00000008 == 0) {
		//                     /* try { // try from 00a05444 to 00a0545f has its CatchHandler @ 00a05310 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = FUN_00b7bc70(in_stack_00000008,uVar5,0);
		//                     /* try { // try from 00a05460 to 00a0546f has its CatchHandler @ 00a0530c */
		//   unaff_x25 = FUN_00bdc26c(unaff_x25,uVar5,0);
		//   if ((unaff_w19 & 1) != 0) {
		//                     /* try { // try from 00a05480 to 00a0548b has its CatchHandler @ 00a05300 */
		//     unaff_x25 = FUN_00bdc26c(unaff_x25,*(undefined8 *)PTR_DAT_0145f960,0);
		//   }
		//   *in_stack_00000000 = 1;
		//   do {
		//     unaff_w24 = unaff_w24 + unaff_w19;
		//     if (unaff_w23 <= unaff_w24) {
		//       return unaff_x25;
		//     }
		//     if (unaff_w24 < unaff_w23) {
		//       unaff_w27 = 0;
		//       bVar1 = false;
		//       bVar2 = true;
		//       do {
		//         if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = FUN_00bd4a18();
		//         if (((bVar1) || (unaff_w23 <= unaff_w24 + 3)) || (uVar3 != 0x78)) {
		//           uVar4 = (uint)uVar3;
		//           if ((0x7f < uVar4) && (bVar2)) {
		//             bVar2 = false;
		//             *unaff_x20 = 0;
		//           }
		//           if (unaff_w28 < (int)uVar4) {
		//             if (uVar4 != 0xff0e) {
		//               uVar7 = 0xff61;
		//               goto LAB_00a053f4;
		//             }
		//           }
		//           else if (uVar4 != 0x2e) {
		//             uVar7 = 0x3002;
		// LAB_00a053f4:
		//             if (uVar4 != uVar7) goto LAB_00a053fc;
		//           }
		//           unaff_w19 = 1;
		//           if (!bVar2) goto LAB_00a054f0;
		//           goto code_r0x00a05414;
		//         }
		//         uVar4 = FUN_00a0501c();
		//         unaff_w27 = unaff_w27 | uVar4;
		// LAB_00a053fc:
		//         unaff_w24 = unaff_w24 + 1;
		//         bVar1 = true;
		//       } while (unaff_w24 < unaff_w23);
		//       unaff_w19 = 0;
		//       if (bVar2) goto code_r0x00a05414;
		// LAB_00a054f0:
		//       if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = FUN_00bd86c0();
		//       if (in_stack_00000008 == 0) {
		//                     /* try { // try from 00a0551c to 00a05537 has its CatchHandler @ 00a055f8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = FUN_00b7ab94(in_stack_00000008,uVar5,0);
		//       if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = FUN_00b7bc70(in_stack_00000008,uVar5,0);
		//     }
		//     else {
		//       unaff_w19 = 0;
		// LAB_00a054ac:
		//       if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = FUN_00bd86c0();
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar5 = FUN_00bdb460(lVar6,0);
		//     }
		//     unaff_x25 = FUN_00bdc26c(unaff_x25,uVar5,0);
		//     if (unaff_w19 != 0) {
		//       unaff_x25 = FUN_00bdc26c(unaff_x25,*(undefined8 *)PTR_DAT_0145f960,0);
		//       unaff_w19 = 1;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0xA05488
	public void SaveToFile(string aFileName) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$SaveToFile @ 0xA05488
		// // public void SaveToFile(string aFileName) { }
		//
		// undefined8 FUN_00a05488(undefined8 param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   bool bVar1;
		//   bool bVar2;
		//   ushort uVar3;
		//   uint uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   uint uVar7;
		//   int unaff_w19;
		//   undefined1 *unaff_x20;
		//   long unaff_x22;
		//   int unaff_w23;
		//   int unaff_w24;
		//   uint uVar8;
		//   int unaff_w28;
		//   undefined1 *in_stack_00000000;
		//   long in_stack_00000008;
		//
		//   do {
		//     param_1 = FUN_00bdc26c(param_1,param_2,param_3);
		//     do {
		//       *in_stack_00000000 = 1;
		// LAB_00a0558c:
		//       unaff_w24 = unaff_w24 + unaff_w19;
		//       if (unaff_w23 <= unaff_w24) {
		//         return param_1;
		//       }
		//       if (unaff_w23 <= unaff_w24) {
		//         unaff_w19 = 0;
		// LAB_00a054ac:
		//         if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar6 = FUN_00bd86c0();
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar5 = FUN_00bdb460(lVar6,0);
		// LAB_00a05554:
		//         param_1 = FUN_00bdc26c(param_1,uVar5,0);
		//         if (unaff_w19 != 0) {
		//           param_1 = FUN_00bdc26c(param_1,*(undefined8 *)PTR_DAT_0145f960,0);
		//           unaff_w19 = 1;
		//         }
		//         goto LAB_00a0558c;
		//       }
		//       uVar8 = 0;
		//       bVar1 = false;
		//       bVar2 = true;
		//       do {
		//         if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = FUN_00bd4a18();
		//         if (((bVar1) || (unaff_w23 <= unaff_w24 + 3)) || (uVar3 != 0x78)) {
		//           uVar4 = (uint)uVar3;
		//           if ((0x7f < uVar4) && (bVar2)) {
		//             bVar2 = false;
		//             *unaff_x20 = 0;
		//           }
		//           if (unaff_w28 < (int)uVar4) {
		//             if (uVar4 != 0xff0e) {
		//               uVar7 = 0xff61;
		//               goto LAB_00a053f4;
		//             }
		//           }
		//           else if (uVar4 != 0x2e) {
		//             uVar7 = 0x3002;
		// LAB_00a053f4:
		//             if (uVar4 != uVar7) goto LAB_00a053fc;
		//           }
		//           unaff_w19 = 1;
		//           goto joined_r0x00a054ec;
		//         }
		//         uVar4 = FUN_00a0501c();
		//         uVar8 = uVar8 | uVar4;
		// LAB_00a053fc:
		//         unaff_w24 = unaff_w24 + 1;
		//         bVar1 = true;
		//       } while (unaff_w24 < unaff_w23);
		//       unaff_w19 = 0;
		// joined_r0x00a054ec:
		//       if (!bVar2) {
		//         if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = FUN_00bd86c0();
		//         if (in_stack_00000008 == 0) {
		//                     /* try { // try from 00a0551c to 00a05537 has its CatchHandler @ 00a055f8 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = FUN_00b7ab94(in_stack_00000008,uVar5,0);
		//         if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = FUN_00b7bc70(in_stack_00000008,uVar5,0);
		//         goto LAB_00a05554;
		//       }
		//       if ((uVar8 & 1) == 0) goto LAB_00a054ac;
		//       if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = FUN_00bd86c0();
		//       if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = FUN_00b7bc70(in_stack_00000008,uVar5,0);
		//       param_1 = FUN_00bdc26c(param_1,uVar5,0);
		//     } while (unaff_w19 == 0);
		//     param_2 = *(undefined8 *)PTR_DAT_0145f960;
		//     param_3 = 0;
		//   } while( true );
		// }
	}

	// RVA: 0xA055FC
	public string SaveToBase64() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$SaveToBase64 @ 0xA055FC
		// // public string SaveToBase64() { }
		//
		// void FUN_00a055fc(undefined8 param_1)
		//
		// {
		//   bool in_ZR;
		//   undefined8 *puVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//   undefined8 uVar5;
		//
		//   if (!in_ZR) {
		//                     /* WARNING: Subroutine does not return */
		//     _Unwind_Resume(param_1);
		//   }
		//   puVar1 = (undefined8 *)__cxa_begin_catch(param_1);
		//                     /* try { // try from 00a05624 to 00a05627 has its CatchHandler @ 00a05698 */
		//   uVar2 = FUN_004e94bc(*(undefined8 *)PTR_DAT_0142c3a8,*(undefined8 *)*puVar1);
		//   if ((uVar2 & 1) != 0) {
		//     __cxa_end_catch();
		//     uVar5 = *(undefined8 *)PTR_DAT_0144ef70;
		//     uVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0141edb8);
		//     FUN_00d425e0(uVar3,uVar5,0);
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,*(undefined8 *)PTR_DAT_01438818);
		//   }
		//   puVar4 = (undefined8 *)__cxa_allocate_exception(8);
		//   *puVar4 = *puVar1;
		//                     /* try { // try from 00a05688 to 00a05697 has its CatchHandler @ 00a05698 */
		//                     /* WARNING: Subroutine does not return */
		//   __cxa_throw(puVar4,&PTR_PTR____class_type_info_0132a620,0);
		// }
	}

	// RVA: 0xA05788
	public static JSONNode Deserialize(BinaryReader aReader) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$Deserialize @ 0xA05788
		// // public static JSONNode Deserialize(BinaryReader aReader) { }
		//
		// void FUN_00a05788(undefined8 param_1)
		//
		// {
		//   FUN_009dcac8(param_1,*(undefined8 *)PTR_DAT_0141eb48,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0,*(undefined8 *)PTR_DAT_01435658);
		// }
	}

	// RVA: 0xA05B28
	public static JSONNode LoadFromCompressedFile(string aFileName) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$LoadFromCompressedFile @ 0xA05B28
		// // public static JSONNode LoadFromCompressedFile(string aFileName) { }
		//
		// void FUN_00a05b28(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   undefined4 unaff_w19;
		//
		//   FUN_00a05b48(param_1,param_2,unaff_w19);
		//   return;
		// }
	}

	// RVA: 0xA05B9C
	public static JSONNode LoadFromCompressedStream(Stream aData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$LoadFromCompressedStream @ 0xA05B9C
		// // public static JSONNode LoadFromCompressedStream(Stream aData) { }
		//
		// ulong FUN_00a05b9c(long param_1,ulong param_2)
		//
		// {
		//   FUN_00a07ff4(param_2,**(undefined8 **)(param_1 + 0x850));
		//   return param_2 & 0xffffffff;
		// }
	}

	// RVA: 0xA05C10
	public static JSONNode LoadFromCompressedBase64(string aBase64) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$LoadFromCompressedBase64 @ 0xA05C10
		// // public static JSONNode LoadFromCompressedBase64(string aBase64) { }
		//
		// void FUN_00a05c10(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   uint unaff_w19;
		//   uint unaff_w20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//
		//   if (unaff_x21 == 0) {
		//     uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01456220);
		//     FUN_009dcac8(uVar2,*(undefined8 *)PTR_DAT_0143a780,0);
		//   }
		//   else {
		//     uVar1 = (**(code **)(*unaff_x22 + 0x198))();
		//     if ((uVar1 & 1) == 0) {
		//       uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01444310);
		//       FUN_00930e98(uVar2,*(undefined8 *)PTR_DAT_01434268,0);
		//     }
		//     else {
		//       if ((int)(unaff_w19 | unaff_w20) < 0) {
		//         uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//         puVar3 = (undefined8 *)PTR_DAT_0145cfa8;
		//       }
		//       else if (*(int *)(unaff_x21 + 0x18) < (int)unaff_w20) {
		//         uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//         puVar3 = (undefined8 *)PTR_DAT_01459630;
		//       }
		//       else {
		//         if ((int)(unaff_w19 + unaff_w20) <= *(int *)(unaff_x21 + 0x18)) {
		//           FUN_00a05ac4();
		//           return;
		//         }
		//         uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//         puVar3 = (undefined8 *)PTR_DAT_01425770;
		//       }
		//       FUN_009de5b8(uVar2,*puVar3,0);
		//     }
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_0142b250);
		// }
	}

	// RVA: 0xA05C84
	public static JSONNode LoadFromStream(Stream aData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$LoadFromStream @ 0xA05C84
		// // public static JSONNode LoadFromStream(Stream aData) { }
		//
		// void FUN_00a05c84(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   long *unaff_x19;
		//
		//   uVar1 = (**(code **)(*unaff_x19 + 0x2b8))();
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01457628);
		//   FUN_006fcf48(uVar2,uVar1,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_0142b250);
		// }
	}

	// RVA: 0xA05DA4
	public static JSONNode LoadFromFile(string aFileName) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$LoadFromFile @ 0xA05DA4
		// // public static JSONNode LoadFromFile(string aFileName) { }
		//
		// void FUN_00a05da4(long param_1,long param_2,int param_3,int param_4)
		//
		// {
		//   undefined8 local_28;
		//
		//   local_28 = 0;
		//   if (param_4 != 0) {
		//     if ((param_2 == 0) || (*(int *)(param_2 + 0x18) == 0)) {
		//       param_2 = 0;
		//     }
		//     else {
		//       param_2 = param_2 + 0x20;
		//     }
		//     FUN_0093f01c(&local_28,param_2 + param_3,0);
		//     if (*(long *)(param_1 + 0x38) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00a05e20(*(long *)(param_1 + 0x38),local_28,param_4);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA05EB0
	public static JSONNode LoadFromBase64(string aBase64) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$LoadFromBase64 @ 0xA05EB0
		// // public static JSONNode LoadFromBase64(string aBase64) { }
		//
		// void FUN_00a05eb0(ulong param_1,long *param_2,long param_3)
		//
		// {
		//   ulong uVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   int unaff_w19;
		//   int unaff_w20;
		//   long unaff_x23;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0141fb88);
		//     *(undefined1 *)(unaff_x23 + 0xe8c) = 1;
		//   }
		//   if (*(char *)((long)param_2 + 0x35) == '\0') {
		//     if (param_3 == 0) {
		//       uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01456220);
		//       FUN_009dcac8(uVar4,*(undefined8 *)PTR_DAT_014457a0,0);
		//     }
		//     else {
		//       if (unaff_w20 < 0) {
		//         uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0145ba08);
		//         puVar5 = (undefined8 *)PTR_DAT_01427cd8;
		//       }
		//       else {
		//         if (-1 < unaff_w19) {
		//           uVar1 = (**(code **)(*param_2 + 0x1b8))(param_2,*(undefined8 *)(*param_2 + 0x1c0));
		//           if ((uVar1 & 1) == 0) {
		//             uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143d580);
		//             FUN_0093b0a4(uVar4,*(undefined8 *)PTR_DAT_014309b8,0);
		//           }
		//           else {
		//             if (unaff_w20 <= *(int *)(param_3 + 0x18) - unaff_w19) {
		//               FUN_00a05da4(param_2,param_3,unaff_w20,unaff_w19);
		//               return;
		//             }
		//             uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//             FUN_009de5b8(uVar4,*(undefined8 *)PTR_DAT_0143b188,0);
		//           }
		//           goto LAB_00a06068;
		//         }
		//         uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0145ba08);
		//         puVar5 = (undefined8 *)PTR_DAT_0143d9d8;
		//       }
		//       FUN_009e6b04(uVar4,*puVar5,0);
		//     }
		//   }
		//   else {
		//     plVar2 = (long *)thunk_FUN_005574d0(param_2,0);
		//     FUN_004e25e0(plVar2,0);
		//     uVar3 = (**(code **)(*plVar2 + 0x2b8))(plVar2,*(undefined8 *)(*plVar2 + 0x2c0));
		//     uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01457628);
		//     FUN_006fcf48(uVar4,uVar3,0);
		//   }
		// LAB_00a06068:
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_0144f340);
		// }
	}

	// RVA: 0xA0173C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode$$.ctor @ 0xA0173C
		// // public void .ctor() { }
		//
		// void thunk_FUN_00bd73c0(void)
		//
		// {
		//   thunk_FUN_00bd73c0();
		//   return;
		// }
	}
}
}
