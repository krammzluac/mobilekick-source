// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3827 | Namespace: (global) | Type: BaseObject
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class BaseObject : MonoBehaviour
{
	// Fields
	public int id; // 0x18
	public bool isActive; // 0x1C
	public bool isDestroy; // 0x1D
	public AudioSource mAudio; // 0x20
	public Animator mAnimator; // 0x28
	public Animation mAnimation; // 0x30
	public Rigidbody mRigidbody; // 0x38
	public Collider mCollider; // 0x40
	public Renderer mRenderer; // 0x48
	public SpriteRenderer mSprite; // 0x50

	// Properties
	public Vector3 position { get; set; }
	public Vector2 position2d { get; set; }
	public float height { get; set; }
	public Vector3 lookDirection { get; set; }
	public Vector2 lookDirection2d { get; set; }

	// Methods

	// RVA: 0x71BE90
	public virtual void Initialize() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$Initialize @ 0x71BE90
		// // void BaseObject__Initialize (BaseObject_o* __this, const MethodInfo* method);
		//
		// void FUN_0071be90(void)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long unaff_x20;
		//   long unaff_x21;
		//   byte unaff_w22;
		//   byte unaff_w23;
		//   long lVar6;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined8 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   plVar4 = (long *)FUN_0071c12c();
		//   if (plVar4 != (long *)0x0) {
		//     if (*plVar4 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&stack0x00000010,*(undefined8 *)(*plVar4 + 0x40));
		//       uVar5 = FUN_0051f818(CONCAT44(uStack0000000000000014,uStack0000000000000010));
		//       FUN_0051e99c(uVar5,0,0);
		//       func_0x005fd748(&stack0x00000010);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar6);
		//   if (iVar3 == 8) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = unaff_x20;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = unaff_x21;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000ab = unaff_w22 & 1;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000aa = unaff_w23 & 1;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar4[0x16] = unaff_x21;
		//       plVar4[0x17] = unaff_x20;
		//       *(undefined2 *)(plVar4 + 10) = 0x101;
		//       plVar4[6] = 0x100000001;
		//       *(byte *)((long)plVar4 + 0xab) = unaff_w22 & 1;
		//       *(byte *)((long)plVar4 + 0xaa) = unaff_w23 & 1;
		//     }
		//     (**(code **)(*plVar4 + 0x1f8))(plVar4);
		//     bVar2 = plVar4 == (long *)0x0;
		//   }
		//   else if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar6 = plVar4[4];
		//   uVar7 = *(undefined4 *)((long)plVar4 + 0x24);
		//   lVar1 = plVar4[5];
		//   uVar8 = *(undefined4 *)((long)plVar4 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar9 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar9 = (undefined4)plVar4[0x14];
		//   }
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000014 = 0;
		//   in_stack_00000018 = 0;
		//   uStack000000000000001c = 0;
		//   func_0x00ba323c(0,0,uVar9,*(undefined4 *)((long)plVar4 + 0xa4),&stack0x00000010,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack0000000000000004 = CONCAT44(in_stack_00000018,uStack0000000000000014);
		//   uStack000000000000000c = uStack000000000000001c;
		//   FUN_00718204((int)lVar6,uVar7,(int)lVar1,uVar8,unaff_w23 & 1,unaff_w22 & 1);
		//   return;
		// }
	}

	// RVA: 0x71A970
	public Vector3 get_position() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$get_position @ 0x71A970
		// // UnityEngine_Vector3_o BaseObject__get_position (BaseObject_o* __this, const MethodInfo* method);
		//
		// void FUN_0071a970(float param_1)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined *puVar5;
		//   ulong uVar6;
		//   long *plVar7;
		//   undefined8 uVar8;
		//   long *unaff_x19;
		//   long lVar9;
		//   long lVar10;
		//   long *unaff_x21;
		//   float unaff_s8;
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//   undefined8 uStack_10;
		//   undefined8 uStack_8;
		//
		//   uVar8 = func_0x00b98834(param_1 / unaff_s8,0);
		//   if (unaff_x19 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*unaff_x19 + 0x1d8))(0,uVar8);
		//   lVar9 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar9 = *(long *)(lVar9 + 0x20);
		//   if ((bRam00000000014c8e9f & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145bd80);
		//     bRam00000000014c8e9f = 1;
		//   }
		//   uStack_18 = 0;
		//   uStack_10 = 0;
		//   uStack_20 = 0;
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar10 = *(long *)(lVar9 + 0x48);
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   func_0x00e3ce98(&uStack_20,lVar10,*(undefined8 *)PTR_DAT_0144e8c0);
		//   puVar5 = PTR_DAT_01452950;
		//   puVar4 = PTR_DAT_0143e520;
		//   puVar3 = PTR_DAT_01438828;
		//   puVar2 = PTR_DAT_0142fea0;
		//   while (uVar6 = func_0x00d03efc(&uStack_20,*(undefined8 *)puVar3), (uVar6 & 1) != 0) {
		//     plVar7 = (long *)func_0x00d04030(&uStack_20,*(undefined8 *)puVar5);
		//     if (plVar7 != (long *)0x0) {
		//       lVar10 = *plVar7;
		//       bVar1 = *(byte *)(*(long *)puVar2 + 0x120);
		//       if ((*(byte *)(lVar10 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar10 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)puVar2)) {
		//         FUN_005555dc(&uStack_8,*(undefined8 *)(lVar10 + 0x40));
		//         uVar8 = FUN_0051f818(uStack_8);
		//         FUN_0051e99c(uVar8,0,0);
		//         func_0x005fd748(&uStack_8);
		//         plVar7 = (long *)0x0;
		//       }
		//     }
		//     if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00720e74(plVar7);
		//   }
		//   func_0x00d03ef8(&uStack_20,*(undefined8 *)PTR_DAT_014231e8);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined4 *)(lVar9 + 0x60) = 0;
		//   return;
		// }
	}

	// RVA: 0x71C0E0
	public void set_position(Vector3 value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$set_position @ 0x71C0E0
		// // void BaseObject__set_position (BaseObject_o* __this, UnityEngine_Vector3_o value, const MethodInfo* method);
		//
		// void FUN_0071c0e0(void)
		//
		// {
		//   FUN_00718204();
		//   return;
		// }
	}

	// RVA: 0x71A8FC
	public Vector2 get_position2d() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$get_position2d @ 0x71A8FC
		// // UnityEngine_Vector2_o BaseObject__get_position2d (BaseObject_o* __this, const MethodInfo* method);
		//
		// void FUN_0071a8fc(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined *puVar5;
		//   int iVar6;
		//   ulong uVar7;
		//   undefined8 uVar8;
		//   long *unaff_x19;
		//   long lVar9;
		//   long *plVar10;
		//   long lVar11;
		//   long *unaff_x21;
		//   float fVar12;
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//   undefined8 uStack_10;
		//   undefined8 uStack_8;
		//
		//   FUN_0051ea2c();
		//   (**(code **)(*unaff_x19 + 0x1b8))();
		//   lVar9 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar10 = *(long **)(lVar9 + 0x10);
		//   iVar6 = func_0x00ba8208(0);
		//   fVar12 = (float)FUN_00720c2c();
		//   lVar9 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar9 = *(long *)(lVar9 + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = func_0x00b98834((float)iVar6 / fVar12,*(undefined4 *)(lVar9 + 0x1c),0);
		//   if (plVar10 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar10 + 0x1d8))(0,uVar8,plVar10,*(undefined8 *)(*plVar10 + 0x1e0));
		//   lVar9 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar9 = *(long *)(lVar9 + 0x20);
		//   if ((bRam00000000014c8e9f & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145bd80);
		//     bRam00000000014c8e9f = 1;
		//   }
		//   uStack_18 = 0;
		//   uStack_10 = 0;
		//   uStack_20 = 0;
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar11 = *(long *)(lVar9 + 0x48);
		//   if (lVar11 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   func_0x00e3ce98(&uStack_20,lVar11,*(undefined8 *)PTR_DAT_0144e8c0);
		//   puVar5 = PTR_DAT_01452950;
		//   puVar4 = PTR_DAT_0143e520;
		//   puVar3 = PTR_DAT_01438828;
		//   puVar2 = PTR_DAT_0142fea0;
		//   while (uVar7 = func_0x00d03efc(&uStack_20,*(undefined8 *)puVar3), (uVar7 & 1) != 0) {
		//     plVar10 = (long *)func_0x00d04030(&uStack_20,*(undefined8 *)puVar5);
		//     if (plVar10 != (long *)0x0) {
		//       lVar11 = *plVar10;
		//       bVar1 = *(byte *)(*(long *)puVar2 + 0x120);
		//       if ((*(byte *)(lVar11 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar11 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)puVar2)) {
		//         FUN_005555dc(&uStack_8,*(undefined8 *)(lVar11 + 0x40));
		//         uVar8 = FUN_0051f818(uStack_8);
		//         FUN_0051e99c(uVar8,0,0);
		//         func_0x005fd748(&uStack_8);
		//         plVar10 = (long *)0x0;
		//       }
		//     }
		//     if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00720e74(plVar10);
		//   }
		//   func_0x00d03ef8(&uStack_20,*(undefined8 *)PTR_DAT_014231e8);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined4 *)(lVar9 + 0x60) = 0;
		//   return;
		// }
	}

	// RVA: 0x71A4D8
	public void set_position2d(Vector2 value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$set_position2d @ 0x71A4D8
		// // void BaseObject__set_position2d (BaseObject_o* __this, UnityEngine_Vector2_o value, const MethodInfo* method);
		//
		// void FUN_0071a4d8(void)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   code *unaff_x23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//
		//   do {
		//     FUN_005011d8(unaff_x22);
		//     do {
		//       uVar4 = FUN_00536414(unaff_x22);
		//       if ((uVar4 & 1) == 0) {
		//         if (*(char *)(unaff_x22 + 0x4a) != '\x01') goto code_r0x0071a5a4;
		// code_r0x0071a594:
		//         (*unaff_x23)(unaff_w19,unaff_x22);
		//       }
		//       else if ((*(short *)(unaff_x22 + 0x48) == -1) ||
		//               (((unaff_x21 != (long *)0x0 && ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0)) ||
		//                (*(long *)(unaff_x20 + 0x18) == 0)))) {
		// code_r0x0071a5a4:
		//         (*unaff_x23)(unaff_x21,unaff_w19,unaff_x22);
		//       }
		//       else {
		//         if (unaff_x21 == (long *)0x0) goto code_r0x0071a594;
		//         if ((*(byte *)(*unaff_x21 + 0x109) & 1) == 0) {
		//           uVar4 = FUN_00536400(unaff_x22);
		//           FUN_0053647c(unaff_x22);
		//           uVar5 = FUN_004e9ad8();
		//           if ((uVar4 & 1) == 0) {
		//             uVar1 = *(ushort *)(unaff_x22 + 0x48);
		//             if ((uVar5 & 1) == 0) {
		//               lVar6 = *unaff_x21 + (ulong)uVar1 * 0x10;
		//               (**(code **)(lVar6 + 0x128))(unaff_x21,unaff_w19,*(undefined8 *)(lVar6 + 0x130));
		//             }
		//             else {
		//               lVar6 = FUN_0053647c(unaff_x22);
		//               lVar7 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar8 + -2) == lVar6) {
		//                     puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto code_r0x0071a4a8;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar8 = piVar8 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               puVar3 = (undefined8 *)FUN_004ebb78(unaff_x21,lVar6,(ulong)uVar1);
		// code_r0x0071a4a8:
		//               (*(code *)*puVar3)(unaff_x21,unaff_w19,puVar3[1]);
		//             }
		//           }
		//           else {
		//             if ((uVar5 & 1) == 0) {
		//               uVar2 = *(undefined8 *)
		//                        (*unaff_x21 + (ulong)*(ushort *)(unaff_x22 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar6 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar8 + -2) == *(long *)(unaff_x22 + 0x18)) {
		//                     lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x22 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto code_r0x0071a470;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar8 = piVar8 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//               }
		//               lVar6 = FUN_004ebb78(unaff_x21);
		// code_r0x0071a470:
		//               uVar2 = *(undefined8 *)(lVar6 + 8);
		//             }
		//             puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x22);
		//             (*(code *)*puVar3)(unaff_x21,unaff_w19,puVar3);
		//           }
		//         }
		//       }
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x21 = *(long **)(lVar6 + 0x20);
		//       unaff_x22 = *(long *)(lVar6 + 0x28);
		//       unaff_x23 = *(code **)(lVar6 + 0x10);
		//     } while (*(short *)(unaff_x22 + 0x48) != -1);
		//   } while( true );
		// }
	}

	// RVA: 0x71A9A4
	public float get_height() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$get_height @ 0x71A9A4
		// // float BaseObject__get_height (BaseObject_o* __this, const MethodInfo* method);
		//
		// void FUN_0071a9a4(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined *puVar5;
		//   ulong uVar6;
		//   long *plVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   long lVar10;
		//   long *unaff_x21;
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//   undefined8 uStack_10;
		//   undefined8 uStack_8;
		//
		//   lVar9 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar9 = *(long *)(lVar9 + 0x20);
		//   if ((bRam00000000014c8e9f & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145bd80);
		//     bRam00000000014c8e9f = 1;
		//   }
		//   uStack_18 = 0;
		//   uStack_10 = 0;
		//   uStack_20 = 0;
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar10 = *(long *)(lVar9 + 0x48);
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   func_0x00e3ce98(&uStack_20,lVar10,*(undefined8 *)PTR_DAT_0144e8c0);
		//   puVar5 = PTR_DAT_01452950;
		//   puVar4 = PTR_DAT_0143e520;
		//   puVar3 = PTR_DAT_01438828;
		//   puVar2 = PTR_DAT_0142fea0;
		//   while (uVar6 = func_0x00d03efc(&uStack_20,*(undefined8 *)puVar3), (uVar6 & 1) != 0) {
		//     plVar7 = (long *)func_0x00d04030(&uStack_20,*(undefined8 *)puVar5);
		//     if (plVar7 != (long *)0x0) {
		//       lVar10 = *plVar7;
		//       bVar1 = *(byte *)(*(long *)puVar2 + 0x120);
		//       if ((*(byte *)(lVar10 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar10 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)puVar2)) {
		//         FUN_005555dc(&uStack_8,*(undefined8 *)(lVar10 + 0x40));
		//         uVar8 = FUN_0051f818(uStack_8);
		//         FUN_0051e99c(uVar8,0,0);
		//         func_0x005fd748(&uStack_8);
		//         plVar7 = (long *)0x0;
		//       }
		//     }
		//     if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00720e74(plVar7);
		//   }
		//   func_0x00d03ef8(&uStack_20,*(undefined8 *)PTR_DAT_014231e8);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined4 *)(lVar9 + 0x60) = 0;
		//   return;
		// }
	}

	// RVA: 0x71A1B0
	public void set_height(float value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$set_height @ 0x71A1B0
		// // void BaseObject__set_height (BaseObject_o* __this, float value, const MethodInfo* method);
		//
		// void FUN_0071a1b0(long param_1,undefined8 param_2)
		//
		// {
		//   ushort uVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long unaff_x19;
		//   ulong uVar9;
		//   long lVar10;
		//   long *plVar11;
		//   undefined8 uVar12;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long *unaff_x24;
		//   undefined8 *unaff_x25;
		//   long lVar13;
		//   long lVar14;
		//   undefined1 auVar15 [16];
		//
		//   (**(code **)(param_1 + 0x1f8))(param_2,*(undefined8 *)(param_1 + 0x200));
		//   lVar10 = *(long *)(*(long *)(*unaff_x24 + 0xb8) + 0x10);
		//   lVar6 = lVar10;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//     lVar6 = *(long *)(*(long *)(*unaff_x24 + 0xb8) + 0x10);
		//     if (lVar6 != 0) goto code_r0x0071a1e4;
		//   }
		//   else {
		// code_r0x0071a1e4:
		//     plVar11 = *(long **)(lVar10 + 0x18);
		//     uVar12 = *(undefined8 *)(lVar6 + 0x10);
		//     if (plVar11 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar11 + 600))(plVar11,uVar12,*(undefined8 *)(*plVar11 + 0x260));
		//     lVar6 = *(long *)(*(long *)(*unaff_x24 + 0xb8) + 0x10);
		//     uVar12 = FUN_0052c8f8(*unaff_x25);
		//     FUN_0071d814();
		//     *(undefined8 *)(unaff_x19 + 0x20) = uVar12;
		//     if (lVar6 != 0) {
		//       *(undefined8 *)(lVar6 + 0x20) = uVar12;
		//       return;
		//     }
		//   }
		//   auVar15 = FUN_0051ea2c(0);
		//   lVar6 = auVar15._0_8_;
		//   lVar10 = *(long *)(lVar6 + 0x68);
		//   uVar9 = auVar15._8_8_ & 0xffffffff;
		//   if (lVar10 != 0) {
		//     lVar13 = *(long *)(lVar10 + 0x18);
		//     if (lVar13 != 0) {
		//       lVar14 = 0;
		//       do {
		//         lVar7 = *(long *)(lVar10 + lVar14 * 8 + 0x20);
		//         plVar11 = *(long **)(lVar7 + 0x20);
		//         lVar2 = *(long *)(lVar7 + 0x28);
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar7 + 0x10);
		//         if (*(short *)(lVar2 + 0x48) == -1) {
		//           FUN_005011d8(lVar2);
		//         }
		//         uVar4 = FUN_00536414(lVar2);
		//         if ((uVar4 & 1) == 0) {
		//           if (*(char *)(lVar2 + 0x4a) != '\x01') goto code_r0x0071a5a4;
		// code_r0x0071a594:
		//           (*UNRECOVERED_JUMPTABLE_00)(uVar9,lVar2);
		//         }
		//         else if ((*(short *)(lVar2 + 0x48) == -1) ||
		//                 (((plVar11 != (long *)0x0 && ((*(byte *)(*plVar11 + 0x109) & 1) != 0)) ||
		//                  (*(long *)(lVar6 + 0x18) == 0)))) {
		// code_r0x0071a5a4:
		//           (*UNRECOVERED_JUMPTABLE_00)(plVar11,uVar9,lVar2);
		//         }
		//         else {
		//           if (plVar11 == (long *)0x0) goto code_r0x0071a594;
		//           if ((*(byte *)(*plVar11 + 0x109) & 1) == 0) {
		//             uVar4 = FUN_00536400(lVar2);
		//             FUN_0053647c(lVar2);
		//             uVar5 = FUN_004e9ad8();
		//             if ((uVar4 & 1) == 0) {
		//               uVar1 = *(ushort *)(lVar2 + 0x48);
		//               if ((uVar5 & 1) == 0) {
		//                 lVar2 = *plVar11 + (ulong)uVar1 * 0x10;
		//                 (**(code **)(lVar2 + 0x128))(plVar11,uVar9,*(undefined8 *)(lVar2 + 0x130));
		//               }
		//               else {
		//                 lVar2 = FUN_0053647c(lVar2);
		//                 lVar7 = *plVar11;
		//                 if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                   uVar4 = 0;
		//                   piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar8 + -2) == lVar2) {
		//                       puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128)
		//                       ;
		//                       goto code_r0x0071a4a8;
		//                     }
		//                     uVar4 = uVar4 + 1;
		//                     piVar8 = piVar8 + 4;
		//                   } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//                 }
		//                 puVar3 = (undefined8 *)FUN_004ebb78(plVar11,lVar2,(ulong)uVar1);
		// code_r0x0071a4a8:
		//                 (*(code *)*puVar3)(plVar11,uVar9,puVar3[1]);
		//               }
		//             }
		//             else {
		//               if ((uVar5 & 1) == 0) {
		//                 uVar12 = *(undefined8 *)(*plVar11 + (ulong)*(ushort *)(lVar2 + 0x48) * 0x10 + 0x130)
		//                 ;
		//               }
		//               else {
		//                 lVar7 = *plVar11;
		//                 if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                   uVar4 = 0;
		//                   piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar8 + -2) == *(long *)(lVar2 + 0x18)) {
		//                       lVar7 = lVar7 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar2 + 0x48)) * 0x10 +
		//                               0x128;
		//                       goto code_r0x0071a470;
		//                     }
		//                     uVar4 = uVar4 + 1;
		//                     piVar8 = piVar8 + 4;
		//                   } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//                 }
		//                 lVar7 = FUN_004ebb78(plVar11);
		// code_r0x0071a470:
		//                 uVar12 = *(undefined8 *)(lVar7 + 8);
		//               }
		//               puVar3 = (undefined8 *)FUN_00501104(uVar12,lVar2);
		//               (*(code *)*puVar3)(plVar11,uVar9,puVar3);
		//             }
		//           }
		//         }
		//         lVar14 = lVar14 + 1;
		//       } while (lVar14 != lVar13);
		//     }
		//     return;
		//   }
		//   plVar11 = *(long **)(lVar6 + 0x20);
		//   puVar3 = *(undefined8 **)(lVar6 + 0x28);
		//   UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar6 + 0x10);
		//   if (*(short *)(puVar3 + 9) == -1) {
		//     FUN_005011d8(puVar3);
		//   }
		//   uVar4 = FUN_00536414(puVar3);
		//   if ((uVar4 & 1) == 0) {
		//     if (*(char *)((long)puVar3 + 0x4a) == '\x01') {
		// code_r0x0071a5e8:
		//                     /* WARNING: Could not recover jumptable at 0x0071a60c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*UNRECOVERED_JUMPTABLE_00)(uVar9,puVar3);
		//       return;
		//     }
		//   }
		//   else if (((*(short *)(puVar3 + 9) != -1) &&
		//            ((plVar11 == (long *)0x0 || ((*(byte *)(*plVar11 + 0x109) & 1) == 0)))) &&
		//           (*(long *)(lVar6 + 0x18) != 0)) {
		//     if (plVar11 == (long *)0x0) goto code_r0x0071a5e8;
		//     if ((*(byte *)(*plVar11 + 0x109) & 1) != 0) {
		//       return;
		//     }
		//     uVar4 = FUN_00536400(puVar3);
		//     FUN_0053647c(puVar3);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) == 0) {
		//       uVar1 = *(ushort *)(puVar3 + 9);
		//       if ((uVar5 & 1) == 0) {
		//         lVar6 = *plVar11 + (ulong)uVar1 * 0x10;
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar6 + 0x128);
		//         puVar3 = *(undefined8 **)(lVar6 + 0x130);
		//       }
		//       else {
		//         lVar6 = FUN_0053647c(puVar3);
		//         lVar10 = *plVar11;
		//         if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar6) {
		//               puVar3 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x0071a700;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(plVar11,lVar6,(ulong)uVar1);
		// code_r0x0071a700:
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar3;
		//         puVar3 = (undefined8 *)puVar3[1];
		//       }
		//     }
		//     else {
		//       if ((uVar5 & 1) == 0) {
		//         uVar12 = *(undefined8 *)(*plVar11 + (ulong)*(ushort *)(puVar3 + 9) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar6 = *plVar11;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == puVar3[3]) {
		//               lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(puVar3 + 9)) * 0x10 + 0x128;
		//               goto code_r0x0071a6cc;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78(plVar11);
		// code_r0x0071a6cc:
		//         uVar12 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar3 = (undefined8 *)FUN_00501104(uVar12,puVar3);
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar3;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0071a638. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)(plVar11,uVar9,puVar3);
		//   return;
		// }
	}

	// RVA: 0x71C13C
	public Vector3 get_lookDirection() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$get_lookDirection @ 0x71C13C
		// // UnityEngine_Vector3_o BaseObject__get_lookDirection (BaseObject_o* __this, const MethodInfo* method);
		//
		// long * FUN_0071c13c(long param_1,long param_2,undefined8 param_3)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   float fVar3;
		//   uint uVar4;
		//   long *plVar5;
		//   undefined8 uVar6;
		//   undefined8 uVar7;
		//   long *plVar8;
		//   long lVar9;
		//   float fVar10;
		//   float fVar11;
		//   undefined4 uVar12;
		//   float fVar13;
		//   undefined4 uStack000000000000000c;
		//   undefined8 uStack_68;
		//
		//   if ((bRam00000000014c8ea2 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0143cc10);
		//     bRam00000000014c8ea2 = 1;
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar9 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = FUN_0070e7c0(lVar9);
		//   puVar2 = PTR_DAT_0143e520;
		//   if ((uVar4 | 4) != 0xc) {
		//     lVar9 = *(long *)PTR_DAT_0143e520;
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar9 = *(long *)puVar2;
		//     }
		//     lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x10);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = *(long *)(lVar9 + 0x10);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar5 = (long *)FUN_0071db24(lVar9);
		//     if (plVar5 != (long *)0x0) {
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//       if ((bVar1 <= *(byte *)(*plVar5 + 0x120)) &&
		//          (*(long *)(*(long *)(*plVar5 + 200) + (ulong)bVar1 * 8 + -8) == *(long *)PTR_DAT_0142fea0))
		//       {
		//         *(undefined4 *)(plVar5 + 0xc) = 0;
		//         goto code_r0x0071c30c;
		//       }
		//     }
		//     uVar6 = FUN_0070ed34();
		//     FUN_004e25e0(uVar6,0);
		//     uStack000000000000000c = FUN_0070e7c0(uVar6);
		//     uVar6 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0143fed0,&stack0x0000000c);
		//     uVar6 = func_0x00bdc19c(*(undefined8 *)PTR_DAT_0145a9c8,uVar6,0);
		//     uVar7 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//     func_0x009de5b8(uVar7,uVar6,0);
		//     FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_0145dfd8);
		//     FUN_00557724();
		//     if ((bRam00000000014c8e87 & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_0142a848);
		//       bRam00000000014c8e87 = 1;
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0143e520 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143e520 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_0071c4c4();
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     if ((bRam00000000014c8e1b & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_014243d0);
		//       bRam00000000014c8e1b = 1;
		//     }
		//     FUN_00711e58();
		//     puVar2 = PTR_DAT_0145a070;
		//     lVar9 = *(long *)PTR_DAT_0145a070;
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar9 = *(long *)puVar2;
		//     }
		//     plVar5 = *(long **)(*(long *)(lVar9 + 0xb8) + 0x40);
		//     if (plVar5 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar5 = (long *)(**(code **)(*plVar5 + 0x238))(plVar5,*(undefined8 *)(*plVar5 + 0x240));
		//     if (plVar5 != (long *)0x0) {
		//       lVar9 = *plVar5;
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0142dec8 + 0x120);
		//       if ((*(byte *)(lVar9 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar9 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142dec8)) {
		//         FUN_005555dc(&uStack_68,*(undefined8 *)(lVar9 + 0x40));
		//         uVar6 = FUN_0051f818(uStack_68);
		//         FUN_0051e99c(uVar6,0,0);
		//         func_0x005fd748(&uStack_68);
		//         plVar5 = (long *)0x0;
		//       }
		//     }
		//     FUN_0071808c();
		//     plVar8 = *(long **)(*(long *)(*(long *)puVar2 + 0xb8) + 0x40);
		//     if (plVar8 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar8 + 0x248))(plVar8,*(undefined8 *)(*plVar8 + 0x250));
		//     if ((bRam00000000014c8d62 & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//       bRam00000000014c8d62 = 1;
		//     }
		//     puVar2 = PTR_DAT_0142ee00;
		//     lVar9 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = (long *)FUN_0070e7c0(lVar9);
		//     if ((int)plVar8 == 6) {
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar9 = **(long **)(*(long *)puVar2 + 0xb8);
		//       if (lVar9 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uStack_68 = 0;
		//       FUN_0070e2c4(lVar9,&uStack_68);
		//       plVar8 = (long *)func_0x00ba3464(uStack_68 & 0xffffffff,uStack_68._4_4_,plVar5 + 2,0);
		//       if (((ulong)plVar8 & 1) != 0) {
		//         if (plVar5 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//           FUN_0051ea2c(0);
		//         }
		//         fVar13 = *(float *)(plVar5 + 8);
		//         if ((bRam00000000014c8d62 & 1) == 0) {
		//           FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//           bRam00000000014c8d62 = 1;
		//         }
		//         lVar9 = **(long **)(*(long *)puVar2 + 0xb8);
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uStack_68 = 0;
		//         FUN_0070e360(lVar9,&uStack_68);
		//         fVar3 = (float)uStack_68;
		//         fVar10 = (float)func_0x00ba33bc(plVar5 + 6,0);
		//         fVar11 = (float)func_0x00ba33bc(plVar5 + 4,0);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar12 = func_0x00b98cd4(fVar13 + fVar3 * 20.0,0,fVar10 - fVar11,0);
		//         *(undefined4 *)(plVar5 + 8) = uVar12;
		//         fVar13 = *(float *)((long)plVar5 + 0x44);
		//         if ((bRam00000000014c8d62 & 1) == 0) {
		//           FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//           bRam00000000014c8d62 = 1;
		//         }
		//         lVar9 = **(long **)(*(long *)puVar2 + 0xb8);
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uStack_68 = 0;
		//         FUN_0070e360(lVar9,&uStack_68);
		//         fVar3 = uStack_68._4_4_;
		//         fVar10 = (float)func_0x00ba33cc(plVar5 + 6,0);
		//         fVar11 = (float)func_0x00ba33cc(plVar5 + 4,0);
		//         fVar13 = (float)func_0x00b98cd4(fVar13 + fVar3 * 20.0,0,fVar10 - fVar11,0);
		//         *(float *)((long)plVar5 + 0x44) = fVar13;
		//         if (*(float *)(plVar5 + 8) < 0.0) {
		//           *(undefined4 *)(plVar5 + 8) = 0;
		//         }
		//         if (fVar13 < 0.0) {
		//           *(undefined4 *)((long)plVar5 + 0x44) = 0;
		//         }
		//         *(undefined1 *)(plVar5 + 9) = 1;
		//         if ((bRam00000000014c8d62 & 1) == 0) {
		//           FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//           bRam00000000014c8d62 = 1;
		//         }
		//         lVar9 = **(long **)(*(long *)puVar2 + 0xb8);
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         plVar8 = (long *)FUN_007110b0(lVar9);
		//       }
		//     }
		//     return plVar8;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0143e520 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143e520 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   plVar5 = (long *)FUN_00721414(param_3);
		//   if (plVar5 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   plVar5[8] = param_1;
		//   (**(code **)(*plVar5 + 0x1e8))(plVar5,param_1,*(undefined8 *)(*plVar5 + 0x1f0));
		//   if (param_2 != 0) {
		//     (**(code **)(*plVar5 + 0x1f8))(plVar5,param_2,*(undefined8 *)(*plVar5 + 0x200));
		//   }
		//   lVar9 = *(long *)puVar2;
		//   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar9 = *(long *)puVar2;
		//   }
		//   lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar9 = *(long *)(lVar9 + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0071de10(lVar9,plVar5);
		// code_r0x0071c30c:
		//   puVar2 = PTR_DAT_0143e520;
		//   lVar9 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar9 = *(long *)puVar2;
		//   }
		//   lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar8 = *(long **)(lVar9 + 0x18);
		//   if (plVar8 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar8 + 600))(plVar8,plVar5,*(undefined8 *)(*plVar8 + 0x260));
		//   lVar9 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(long **)(lVar9 + 0x10) = plVar5;
		//   return plVar5;
		// }
	}

	// RVA: 0x71C170
	public void set_lookDirection(Vector3 value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$set_lookDirection @ 0x71C170
		// // void BaseObject__set_lookDirection (BaseObject_o* __this, UnityEngine_Vector3_o value, const MethodInfo* method);
		//
		// long * FUN_0071c170(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   float fVar3;
		//   uint uVar4;
		//   long *plVar5;
		//   undefined8 uVar6;
		//   undefined8 uVar7;
		//   long unaff_x20;
		//   long *plVar8;
		//   long unaff_x21;
		//   long lVar9;
		//   float fVar10;
		//   float fVar11;
		//   undefined4 uVar12;
		//   float fVar13;
		//   undefined4 uStack000000000000000c;
		//   undefined8 uStack_68;
		//
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar9 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = FUN_0070e7c0(lVar9);
		//   puVar2 = PTR_DAT_0143e520;
		//   if ((uVar4 | 4) != 0xc) {
		//     lVar9 = *(long *)PTR_DAT_0143e520;
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar9 = *(long *)puVar2;
		//     }
		//     lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x10);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = *(long *)(lVar9 + 0x10);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar5 = (long *)FUN_0071db24(lVar9);
		//     if (plVar5 != (long *)0x0) {
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//       if ((bVar1 <= *(byte *)(*plVar5 + 0x120)) &&
		//          (*(long *)(*(long *)(*plVar5 + 200) + (ulong)bVar1 * 8 + -8) == *(long *)PTR_DAT_0142fea0))
		//       {
		//         *(undefined4 *)(plVar5 + 0xc) = 0;
		//         goto code_r0x0071c30c;
		//       }
		//     }
		//     uVar6 = FUN_0070ed34();
		//     FUN_004e25e0(uVar6,0);
		//     uStack000000000000000c = FUN_0070e7c0(uVar6);
		//     uVar6 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0143fed0,&stack0x0000000c);
		//     uVar6 = func_0x00bdc19c(*(undefined8 *)PTR_DAT_0145a9c8,uVar6,0);
		//     uVar7 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//     func_0x009de5b8(uVar7,uVar6,0);
		//     FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_0145dfd8);
		//     FUN_00557724();
		//     if ((bRam00000000014c8e87 & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_0142a848);
		//       bRam00000000014c8e87 = 1;
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0143e520 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143e520 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_0071c4c4();
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     if ((bRam00000000014c8e1b & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_014243d0);
		//       bRam00000000014c8e1b = 1;
		//     }
		//     FUN_00711e58();
		//     puVar2 = PTR_DAT_0145a070;
		//     lVar9 = *(long *)PTR_DAT_0145a070;
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar9 = *(long *)puVar2;
		//     }
		//     plVar5 = *(long **)(*(long *)(lVar9 + 0xb8) + 0x40);
		//     if (plVar5 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar5 = (long *)(**(code **)(*plVar5 + 0x238))(plVar5,*(undefined8 *)(*plVar5 + 0x240));
		//     if (plVar5 != (long *)0x0) {
		//       lVar9 = *plVar5;
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0142dec8 + 0x120);
		//       if ((*(byte *)(lVar9 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar9 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142dec8)) {
		//         FUN_005555dc(&uStack_68,*(undefined8 *)(lVar9 + 0x40));
		//         uVar6 = FUN_0051f818(uStack_68);
		//         FUN_0051e99c(uVar6,0,0);
		//         func_0x005fd748(&uStack_68);
		//         plVar5 = (long *)0x0;
		//       }
		//     }
		//     FUN_0071808c();
		//     plVar8 = *(long **)(*(long *)(*(long *)puVar2 + 0xb8) + 0x40);
		//     if (plVar8 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar8 + 0x248))(plVar8,*(undefined8 *)(*plVar8 + 0x250));
		//     if ((bRam00000000014c8d62 & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//       bRam00000000014c8d62 = 1;
		//     }
		//     puVar2 = PTR_DAT_0142ee00;
		//     lVar9 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = (long *)FUN_0070e7c0(lVar9);
		//     if ((int)plVar8 == 6) {
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar9 = **(long **)(*(long *)puVar2 + 0xb8);
		//       if (lVar9 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uStack_68 = 0;
		//       FUN_0070e2c4(lVar9,&uStack_68);
		//       plVar8 = (long *)func_0x00ba3464(uStack_68 & 0xffffffff,uStack_68._4_4_,plVar5 + 2,0);
		//       if (((ulong)plVar8 & 1) != 0) {
		//         if (plVar5 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//           FUN_0051ea2c(0);
		//         }
		//         fVar13 = *(float *)(plVar5 + 8);
		//         if ((bRam00000000014c8d62 & 1) == 0) {
		//           FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//           bRam00000000014c8d62 = 1;
		//         }
		//         lVar9 = **(long **)(*(long *)puVar2 + 0xb8);
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uStack_68 = 0;
		//         FUN_0070e360(lVar9,&uStack_68);
		//         fVar3 = (float)uStack_68;
		//         fVar10 = (float)func_0x00ba33bc(plVar5 + 6,0);
		//         fVar11 = (float)func_0x00ba33bc(plVar5 + 4,0);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar12 = func_0x00b98cd4(fVar13 + fVar3 * 20.0,0,fVar10 - fVar11,0);
		//         *(undefined4 *)(plVar5 + 8) = uVar12;
		//         fVar13 = *(float *)((long)plVar5 + 0x44);
		//         if ((bRam00000000014c8d62 & 1) == 0) {
		//           FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//           bRam00000000014c8d62 = 1;
		//         }
		//         lVar9 = **(long **)(*(long *)puVar2 + 0xb8);
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uStack_68 = 0;
		//         FUN_0070e360(lVar9,&uStack_68);
		//         fVar3 = uStack_68._4_4_;
		//         fVar10 = (float)func_0x00ba33cc(plVar5 + 6,0);
		//         fVar11 = (float)func_0x00ba33cc(plVar5 + 4,0);
		//         fVar13 = (float)func_0x00b98cd4(fVar13 + fVar3 * 20.0,0,fVar10 - fVar11,0);
		//         *(float *)((long)plVar5 + 0x44) = fVar13;
		//         if (*(float *)(plVar5 + 8) < 0.0) {
		//           *(undefined4 *)(plVar5 + 8) = 0;
		//         }
		//         if (fVar13 < 0.0) {
		//           *(undefined4 *)((long)plVar5 + 0x44) = 0;
		//         }
		//         *(undefined1 *)(plVar5 + 9) = 1;
		//         if ((bRam00000000014c8d62 & 1) == 0) {
		//           FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//           bRam00000000014c8d62 = 1;
		//         }
		//         lVar9 = **(long **)(*(long *)puVar2 + 0xb8);
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         plVar8 = (long *)FUN_007110b0(lVar9);
		//       }
		//     }
		//     return plVar8;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0143e520 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143e520 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   plVar5 = (long *)FUN_00721414();
		//   if (plVar5 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   plVar5[8] = unaff_x21;
		//   (**(code **)(*plVar5 + 0x1e8))(plVar5);
		//   if (unaff_x20 != 0) {
		//     (**(code **)(*plVar5 + 0x1f8))(plVar5);
		//   }
		//   lVar9 = *(long *)puVar2;
		//   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar9 = *(long *)puVar2;
		//   }
		//   lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar9 = *(long *)(lVar9 + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0071de10(lVar9,plVar5);
		// code_r0x0071c30c:
		//   puVar2 = PTR_DAT_0143e520;
		//   lVar9 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar9 = *(long *)puVar2;
		//   }
		//   lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar8 = *(long **)(lVar9 + 0x18);
		//   if (plVar8 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar8 + 600))(plVar8,plVar5,*(undefined8 *)(*plVar8 + 0x260));
		//   lVar9 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(long **)(lVar9 + 0x10) = plVar5;
		//   return plVar5;
		// }
	}

	// RVA: 0x71C1CC
	public Vector2 get_lookDirection2d() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$get_lookDirection2d @ 0x71C1CC
		// // UnityEngine_Vector2_o BaseObject__get_lookDirection2d (BaseObject_o* __this, const MethodInfo* method);
		//
		// long * FUN_0071c1cc(void)
		//
		// {
		//   undefined *puVar1;
		//   long *plVar2;
		//   long lVar3;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long *plVar4;
		//
		//   plVar4 = *(long **)(unaff_x22 + 0x520);
		//   if (((*(byte *)(*plVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(*plVar4 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   plVar2 = (long *)FUN_00721414();
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   plVar2[8] = unaff_x21;
		//   (**(code **)(*plVar2 + 0x1e8))(plVar2);
		//   if (unaff_x20 != 0) {
		//     (**(code **)(*plVar2 + 0x1f8))(plVar2);
		//   }
		//   lVar3 = *plVar4;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar3 = *plVar4;
		//   }
		//   lVar3 = *(long *)(*(long *)(lVar3 + 0xb8) + 0x10);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x10);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0071de10(lVar3,plVar2);
		//   puVar1 = PTR_DAT_0143e520;
		//   lVar3 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar3 = *(long *)puVar1;
		//   }
		//   lVar3 = *(long *)(*(long *)(lVar3 + 0xb8) + 0x10);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar4 = *(long **)(lVar3 + 0x18);
		//   if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar4 + 600))(plVar4,plVar2,*(undefined8 *)(*plVar4 + 0x260));
		//   lVar3 = *(long *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x10);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(long **)(lVar3 + 0x10) = plVar2;
		//   return plVar2;
		// }
	}

	// RVA: 0x71C208
	public void set_lookDirection2d(Vector2 value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$set_lookDirection2d @ 0x71C208
		// // void BaseObject__set_lookDirection2d (BaseObject_o* __this, UnityEngine_Vector2_o value, const MethodInfo* method);
		//
		// void FUN_0071c208(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long *plVar3;
		//   long *unaff_x22;
		//
		//   (**(code **)(param_1 + 0x1e8))();
		//   if (unaff_x20 != 0) {
		//     (**(code **)(*unaff_x19 + 0x1f8))();
		//   }
		//   lVar2 = *unaff_x22;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *unaff_x22;
		//   }
		//   lVar2 = *(long *)(*(long *)(lVar2 + 0xb8) + 0x10);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = *(long *)(lVar2 + 0x10);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0071de10(lVar2);
		//   puVar1 = PTR_DAT_0143e520;
		//   lVar2 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   lVar2 = *(long *)(*(long *)(lVar2 + 0xb8) + 0x10);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar3 = *(long **)(lVar2 + 0x18);
		//   if (plVar3 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar3 + 600))(plVar3);
		//   lVar2 = *(long *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x10);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(long **)(lVar2 + 0x10) = unaff_x19;
		//   return;
		// }
	}

	// RVA: 0x71C28C
	public void LookAt(Vector3 lookPoint) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$LookAt @ 0x71C28C
		// // void BaseObject__LookAt (BaseObject_o* __this, UnityEngine_Vector3_o lookPoint, const MethodInfo* method);
		//
		// long * FUN_0071c28c(long param_1)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   float fVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   undefined8 uVar6;
		//   uint in_w8;
		//   long *unaff_x19;
		//   long lVar7;
		//   long *plVar8;
		//   float fVar9;
		//   float fVar10;
		//   undefined4 uVar11;
		//   float fVar12;
		//   undefined4 uStack000000000000000c;
		//   undefined8 uStack_68;
		//
		//   if (((in_w8 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x19;
		//   }
		//   lVar7 = *(long *)(*(long *)(param_1 + 0xb8) + 0x10);
		//   if (lVar7 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar7 = *(long *)(lVar7 + 0x10);
		//   if (lVar7 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar4 = (long *)FUN_0071db24(lVar7);
		//   if (plVar4 != (long *)0x0) {
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//     if ((bVar1 <= *(byte *)(*plVar4 + 0x120)) &&
		//        (*(long *)(*(long *)(*plVar4 + 200) + (ulong)bVar1 * 8 + -8) == *(long *)PTR_DAT_0142fea0)) {
		//       *(undefined4 *)(plVar4 + 0xc) = 0;
		//       puVar2 = PTR_DAT_0143e520;
		//       lVar7 = *(long *)PTR_DAT_0143e520;
		//       if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar7 = *(long *)puVar2;
		//       }
		//       lVar7 = *(long *)(*(long *)(lVar7 + 0xb8) + 0x10);
		//       if (lVar7 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       plVar8 = *(long **)(lVar7 + 0x18);
		//       if (plVar8 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*plVar8 + 600))(plVar8,plVar4,*(undefined8 *)(*plVar8 + 0x260));
		//       lVar7 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//       if (lVar7 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       *(long **)(lVar7 + 0x10) = plVar4;
		//       return plVar4;
		//     }
		//   }
		//   uVar5 = FUN_0070ed34();
		//   FUN_004e25e0(uVar5,0);
		//   uStack000000000000000c = FUN_0070e7c0(uVar5);
		//   uVar5 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0143fed0,&stack0x0000000c);
		//   uVar5 = func_0x00bdc19c(*(undefined8 *)PTR_DAT_0145a9c8,uVar5,0);
		//   uVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//   func_0x009de5b8(uVar6,uVar5,0);
		//   FUN_0051e99c(uVar6,0,*(undefined8 *)PTR_DAT_0145dfd8);
		//   FUN_00557724();
		//   if ((bRam00000000014c8e87 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142a848);
		//     bRam00000000014c8e87 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0143e520 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143e520 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_0071c4c4();
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if ((bRam00000000014c8e1b & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014243d0);
		//     bRam00000000014c8e1b = 1;
		//   }
		//   FUN_00711e58();
		//   puVar2 = PTR_DAT_0145a070;
		//   lVar7 = *(long *)PTR_DAT_0145a070;
		//   if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar7 = *(long *)puVar2;
		//   }
		//   plVar4 = *(long **)(*(long *)(lVar7 + 0xb8) + 0x40);
		//   if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar4 = (long *)(**(code **)(*plVar4 + 0x238))(plVar4,*(undefined8 *)(*plVar4 + 0x240));
		//   if (plVar4 != (long *)0x0) {
		//     lVar7 = *plVar4;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_0142dec8 + 0x120);
		//     if ((*(byte *)(lVar7 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar7 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142dec8)) {
		//       FUN_005555dc(&uStack_68,*(undefined8 *)(lVar7 + 0x40));
		//       uVar5 = FUN_0051f818(uStack_68);
		//       FUN_0051e99c(uVar5,0,0);
		//       func_0x005fd748(&uStack_68);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   FUN_0071808c();
		//   plVar8 = *(long **)(*(long *)(*(long *)puVar2 + 0xb8) + 0x40);
		//   if (plVar8 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar8 + 0x248))(plVar8,*(undefined8 *)(*plVar8 + 0x250));
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   puVar2 = PTR_DAT_0142ee00;
		//   lVar7 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar7 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar8 = (long *)FUN_0070e7c0(lVar7);
		//   if ((int)plVar8 == 6) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((bRam00000000014c8d62 & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//       bRam00000000014c8d62 = 1;
		//     }
		//     lVar7 = **(long **)(*(long *)puVar2 + 0xb8);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uStack_68 = 0;
		//     FUN_0070e2c4(lVar7,&uStack_68);
		//     plVar8 = (long *)func_0x00ba3464(uStack_68 & 0xffffffff,uStack_68._4_4_,plVar4 + 2,0);
		//     if (((ulong)plVar8 & 1) != 0) {
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//         FUN_0051ea2c(0);
		//       }
		//       fVar12 = *(float *)(plVar4 + 8);
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar7 = **(long **)(*(long *)puVar2 + 0xb8);
		//       if (lVar7 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uStack_68 = 0;
		//       FUN_0070e360(lVar7,&uStack_68);
		//       fVar3 = (float)uStack_68;
		//       fVar9 = (float)func_0x00ba33bc(plVar4 + 6,0);
		//       fVar10 = (float)func_0x00ba33bc(plVar4 + 4,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar11 = func_0x00b98cd4(fVar12 + fVar3 * 20.0,0,fVar9 - fVar10,0);
		//       *(undefined4 *)(plVar4 + 8) = uVar11;
		//       fVar12 = *(float *)((long)plVar4 + 0x44);
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar7 = **(long **)(*(long *)puVar2 + 0xb8);
		//       if (lVar7 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uStack_68 = 0;
		//       FUN_0070e360(lVar7,&uStack_68);
		//       fVar3 = uStack_68._4_4_;
		//       fVar9 = (float)func_0x00ba33cc(plVar4 + 6,0);
		//       fVar10 = (float)func_0x00ba33cc(plVar4 + 4,0);
		//       fVar12 = (float)func_0x00b98cd4(fVar12 + fVar3 * 20.0,0,fVar9 - fVar10,0);
		//       *(float *)((long)plVar4 + 0x44) = fVar12;
		//       if (*(float *)(plVar4 + 8) < 0.0) {
		//         *(undefined4 *)(plVar4 + 8) = 0;
		//       }
		//       if (fVar12 < 0.0) {
		//         *(undefined4 *)((long)plVar4 + 0x44) = 0;
		//       }
		//       *(undefined1 *)(plVar4 + 9) = 1;
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar7 = **(long **)(*(long *)puVar2 + 0xb8);
		//       if (lVar7 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       plVar8 = (long *)FUN_007110b0(lVar7);
		//     }
		//   }
		//   return plVar8;
		// }
	}

	// RVA: 0x71C2E8
	public void LookAt(Vector2 lookPoint) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$LookAt @ 0x71C2E8
		// // void BaseObject__LookAt (BaseObject_o* __this, UnityEngine_Vector2_o lookPoint, const MethodInfo* method);
		//
		// void FUN_0071c2e8(long param_1)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   float fVar3;
		//   int iVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   undefined8 uVar8;
		//   long in_x9;
		//   uint in_w11;
		//   long unaff_x19;
		//   long *plVar9;
		//   long *plVar10;
		//   float fVar11;
		//   float fVar12;
		//   undefined4 uVar13;
		//   float fVar14;
		//   undefined4 uStack000000000000000c;
		//   undefined8 uStack_68;
		//
		//   if ((*(byte *)(param_1 + 0x120) <= in_w11) &&
		//      (*(long *)(*(long *)(in_x9 + 200) + (ulong)*(byte *)(param_1 + 0x120) * 8 + -8) == param_1)) {
		//     *(undefined4 *)(unaff_x19 + 0x60) = 0;
		//     puVar2 = PTR_DAT_0143e520;
		//     lVar6 = *(long *)PTR_DAT_0143e520;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar6 = *(long *)puVar2;
		//     }
		//     lVar6 = *(long *)(*(long *)(lVar6 + 0xb8) + 0x10);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar9 = *(long **)(lVar6 + 0x18);
		//     if (plVar9 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar9 + 600))(plVar9);
		//     lVar6 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(long *)(lVar6 + 0x10) = unaff_x19;
		//     return;
		//   }
		//   uVar7 = FUN_0070ed34();
		//   FUN_004e25e0(uVar7,0);
		//   uStack000000000000000c = FUN_0070e7c0(uVar7);
		//   uVar7 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0143fed0,&stack0x0000000c);
		//   uVar7 = func_0x00bdc19c(*(undefined8 *)PTR_DAT_0145a9c8,uVar7,0);
		//   uVar8 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//   func_0x009de5b8(uVar8,uVar7,0);
		//   FUN_0051e99c(uVar8,0,*(undefined8 *)PTR_DAT_0145dfd8);
		//   FUN_00557724();
		//   if ((bRam00000000014c8e87 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142a848);
		//     bRam00000000014c8e87 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0143e520 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143e520 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_0071c4c4();
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if ((bRam00000000014c8e1b & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014243d0);
		//     bRam00000000014c8e1b = 1;
		//   }
		//   FUN_00711e58();
		//   puVar2 = PTR_DAT_0145a070;
		//   lVar6 = *(long *)PTR_DAT_0145a070;
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar6 = *(long *)puVar2;
		//   }
		//   plVar9 = *(long **)(*(long *)(lVar6 + 0xb8) + 0x40);
		//   if (plVar9 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar9 = (long *)(**(code **)(*plVar9 + 0x238))(plVar9,*(undefined8 *)(*plVar9 + 0x240));
		//   if (plVar9 != (long *)0x0) {
		//     lVar6 = *plVar9;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_0142dec8 + 0x120);
		//     if ((*(byte *)(lVar6 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar6 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142dec8)) {
		//       FUN_005555dc(&uStack_68,*(undefined8 *)(lVar6 + 0x40));
		//       uVar7 = FUN_0051f818(uStack_68);
		//       FUN_0051e99c(uVar7,0,0);
		//       func_0x005fd748(&uStack_68);
		//       plVar9 = (long *)0x0;
		//     }
		//   }
		//   FUN_0071808c();
		//   plVar10 = *(long **)(*(long *)(*(long *)puVar2 + 0xb8) + 0x40);
		//   if (plVar10 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar10 + 0x248))(plVar10,*(undefined8 *)(*plVar10 + 0x250));
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   puVar2 = PTR_DAT_0142ee00;
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar4 = FUN_0070e7c0(lVar6);
		//   if (iVar4 == 6) {
		//     if (plVar9 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((bRam00000000014c8d62 & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//       bRam00000000014c8d62 = 1;
		//     }
		//     lVar6 = **(long **)(*(long *)puVar2 + 0xb8);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uStack_68 = 0;
		//     FUN_0070e2c4(lVar6,&uStack_68);
		//     uVar5 = func_0x00ba3464(uStack_68 & 0xffffffff,uStack_68._4_4_,plVar9 + 2,0);
		//     if ((uVar5 & 1) != 0) {
		//       if (plVar9 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//         FUN_0051ea2c(0);
		//       }
		//       fVar14 = *(float *)(plVar9 + 8);
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar6 = **(long **)(*(long *)puVar2 + 0xb8);
		//       if (lVar6 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uStack_68 = 0;
		//       FUN_0070e360(lVar6,&uStack_68);
		//       fVar3 = (float)uStack_68;
		//       fVar11 = (float)func_0x00ba33bc(plVar9 + 6,0);
		//       fVar12 = (float)func_0x00ba33bc(plVar9 + 4,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar13 = func_0x00b98cd4(fVar14 + fVar3 * 20.0,0,fVar11 - fVar12,0);
		//       *(undefined4 *)(plVar9 + 8) = uVar13;
		//       fVar14 = *(float *)((long)plVar9 + 0x44);
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar6 = **(long **)(*(long *)puVar2 + 0xb8);
		//       if (lVar6 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uStack_68 = 0;
		//       FUN_0070e360(lVar6,&uStack_68);
		//       fVar3 = uStack_68._4_4_;
		//       fVar11 = (float)func_0x00ba33cc(plVar9 + 6,0);
		//       fVar12 = (float)func_0x00ba33cc(plVar9 + 4,0);
		//       fVar14 = (float)func_0x00b98cd4(fVar14 + fVar3 * 20.0,0,fVar11 - fVar12,0);
		//       *(float *)((long)plVar9 + 0x44) = fVar14;
		//       if (*(float *)(plVar9 + 8) < 0.0) {
		//         *(undefined4 *)(plVar9 + 8) = 0;
		//       }
		//       if (fVar14 < 0.0) {
		//         *(undefined4 *)((long)plVar9 + 0x44) = 0;
		//       }
		//       *(undefined1 *)(plVar9 + 9) = 1;
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar6 = **(long **)(*(long *)puVar2 + 0xb8);
		//       if (lVar6 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_007110b0(lVar6);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x71C388
	public void LookAt(Vector2 lookPoint, float y) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$LookAt @ 0x71C388
		// // void BaseObject__LookAt (BaseObject_o* __this, UnityEngine_Vector2_o lookPoint, float y, const MethodInfo* method);
		//
		// void FUN_0071c388(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x71C410
	public float Distance(Vector3 v) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$Distance @ 0x71C410
		// // float BaseObject__Distance (BaseObject_o* __this, UnityEngine_Vector3_o v, const MethodInfo* method);
		//
		// void FUN_0071c410(undefined8 param_1)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   float fVar3;
		//   int iVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   ulong uVar7;
		//   long *plVar8;
		//   long *plVar9;
		//   float fVar10;
		//   float fVar11;
		//   undefined4 uVar12;
		//   float fVar13;
		//   undefined8 uStack_68;
		//
		//   func_0x009de5b8();
		//   FUN_0051e99c(param_1,0,*(undefined8 *)PTR_DAT_0145dfd8);
		//   FUN_00557724();
		//   if ((bRam00000000014c8e87 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142a848);
		//     bRam00000000014c8e87 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0143e520 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143e520 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_0071c4c4();
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if ((bRam00000000014c8e1b & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014243d0);
		//     bRam00000000014c8e1b = 1;
		//   }
		//   FUN_00711e58();
		//   puVar2 = PTR_DAT_0145a070;
		//   lVar5 = *(long *)PTR_DAT_0145a070;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar5 = *(long *)puVar2;
		//   }
		//   plVar8 = *(long **)(*(long *)(lVar5 + 0xb8) + 0x40);
		//   if (plVar8 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar8 = (long *)(**(code **)(*plVar8 + 0x238))(plVar8,*(undefined8 *)(*plVar8 + 0x240));
		//   if (plVar8 != (long *)0x0) {
		//     lVar5 = *plVar8;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_0142dec8 + 0x120);
		//     if ((*(byte *)(lVar5 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar5 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142dec8)) {
		//       FUN_005555dc(&uStack_68,*(undefined8 *)(lVar5 + 0x40));
		//       uVar6 = FUN_0051f818(uStack_68);
		//       FUN_0051e99c(uVar6,0,0);
		//       func_0x005fd748(&uStack_68);
		//       plVar8 = (long *)0x0;
		//     }
		//   }
		//   FUN_0071808c();
		//   plVar9 = *(long **)(*(long *)(*(long *)puVar2 + 0xb8) + 0x40);
		//   if (plVar9 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar9 + 0x248))(plVar9,*(undefined8 *)(*plVar9 + 0x250));
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   puVar2 = PTR_DAT_0142ee00;
		//   lVar5 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar4 = FUN_0070e7c0(lVar5);
		//   if (iVar4 == 6) {
		//     if (plVar8 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((bRam00000000014c8d62 & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//       bRam00000000014c8d62 = 1;
		//     }
		//     lVar5 = **(long **)(*(long *)puVar2 + 0xb8);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uStack_68 = 0;
		//     FUN_0070e2c4(lVar5,&uStack_68);
		//     uVar7 = func_0x00ba3464(uStack_68 & 0xffffffff,uStack_68._4_4_,plVar8 + 2,0);
		//     if ((uVar7 & 1) != 0) {
		//       if (plVar8 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//         FUN_0051ea2c(0);
		//       }
		//       fVar13 = *(float *)(plVar8 + 8);
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar5 = **(long **)(*(long *)puVar2 + 0xb8);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uStack_68 = 0;
		//       FUN_0070e360(lVar5,&uStack_68);
		//       fVar3 = (float)uStack_68;
		//       fVar10 = (float)func_0x00ba33bc(plVar8 + 6,0);
		//       fVar11 = (float)func_0x00ba33bc(plVar8 + 4,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar12 = func_0x00b98cd4(fVar13 + fVar3 * 20.0,0,fVar10 - fVar11,0);
		//       *(undefined4 *)(plVar8 + 8) = uVar12;
		//       fVar13 = *(float *)((long)plVar8 + 0x44);
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar5 = **(long **)(*(long *)puVar2 + 0xb8);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uStack_68 = 0;
		//       FUN_0070e360(lVar5,&uStack_68);
		//       fVar3 = uStack_68._4_4_;
		//       fVar10 = (float)func_0x00ba33cc(plVar8 + 6,0);
		//       fVar11 = (float)func_0x00ba33cc(plVar8 + 4,0);
		//       fVar13 = (float)func_0x00b98cd4(fVar13 + fVar3 * 20.0,0,fVar10 - fVar11,0);
		//       *(float *)((long)plVar8 + 0x44) = fVar13;
		//       if (*(float *)(plVar8 + 8) < 0.0) {
		//         *(undefined4 *)(plVar8 + 8) = 0;
		//       }
		//       if (fVar13 < 0.0) {
		//         *(undefined4 *)((long)plVar8 + 0x44) = 0;
		//       }
		//       *(undefined1 *)(plVar8 + 9) = 1;
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar5 = **(long **)(*(long *)puVar2 + 0xb8);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_007110b0(lVar5);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x71C4C4
	public float Distance(Vector2 v) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$Distance @ 0x71C4C4
		// // float BaseObject__Distance (BaseObject_o* __this, UnityEngine_Vector2_o v, const MethodInfo* method);
		//
		// void FUN_0071c4c4(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   undefined8 *puVar6;
		//   long lVar7;
		//   ulong uVar8;
		//   uint *puVar9;
		//   long *plVar10;
		//   undefined8 uStack_28;
		//
		//   if ((bRam00000000014c8ea3 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142f808);
		//     bRam00000000014c8ea3 = 1;
		//   }
		//   puVar2 = PTR_DAT_0143e520;
		//   lVar4 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar4 = *(long *)puVar2;
		//   }
		//   lVar4 = *(long *)(*(long *)(lVar4 + 0xb8) + 0x10);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar10 = *(long **)(lVar4 + 0x18);
		//   if (plVar10 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = (**(code **)(*plVar10 + 0x1c8))(plVar10,*(undefined8 *)(*plVar10 + 0x1d0));
		//   if (iVar3 != 0) {
		//     lVar4 = *(long *)puVar2;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar4 = *(long *)puVar2;
		//     }
		//     lVar4 = *(long *)(*(long *)(lVar4 + 0xb8) + 0x10);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar10 = *(long **)(lVar4 + 0x18);
		//     if (plVar10 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar10 + 0x248))(plVar10,*(undefined8 *)(*plVar10 + 0x250));
		//     lVar4 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar10 = *(long **)(lVar4 + 0x18);
		//     if (plVar10 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar3 = (**(code **)(*plVar10 + 0x1c8))(plVar10,*(undefined8 *)(*plVar10 + 0x1d0));
		//     lVar4 = *(long *)puVar2;
		//     if (iVar3 < 1) {
		//       if (((*(ushort *)(lVar4 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar4);
		//         lVar4 = *(long *)puVar2;
		//       }
		//       lVar4 = *(long *)(*(long *)(lVar4 + 0xb8) + 0x10);
		//       uVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142fea0);
		//       FUN_0071d814();
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined8 *)(lVar4 + 0x10) = uVar5;
		//     }
		//     else {
		//       if (((*(ushort *)(lVar4 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar4);
		//         lVar4 = *(long *)puVar2;
		//       }
		//       lVar4 = *(long *)(*(long *)(lVar4 + 0xb8) + 0x10);
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       plVar10 = *(long **)(lVar4 + 0x18);
		//       if (plVar10 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       plVar10 = (long *)(**(code **)(*plVar10 + 0x238))(plVar10,*(undefined8 *)(*plVar10 + 0x240));
		//       if (plVar10 != (long *)0x0) {
		//         lVar7 = *plVar10;
		//         bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//         if ((*(byte *)(lVar7 + 0x120) < bVar1) ||
		//            (*(long *)(*(long *)(lVar7 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142fea0))
		//         {
		//           FUN_005555dc(&uStack_28,*(undefined8 *)(lVar7 + 0x40));
		//           uVar5 = FUN_0051f818(uStack_28);
		//           FUN_0051e99c(uVar5,0,0);
		//           func_0x005fd748(&uStack_28);
		//           plVar10 = (long *)0x0;
		//         }
		//       }
		//       *(long **)(lVar4 + 0x10) = plVar10;
		//     }
		//     return;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_014422f0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_014422f0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar5 = *(undefined8 *)PTR_DAT_0143b990;
		//   if ((bRam00000000014f2fc5 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01427700,0);
		//     bRam00000000014f2fc5 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_014422f0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_014422f0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   plVar10 = (long *)func_0x00c2b720();
		//   if (plVar10 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar10;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar8 = 0;
		//     puVar9 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(puVar9 + -2) == *(long *)PTR_DAT_01429070) {
		//         puVar6 = (undefined8 *)(lVar4 + (ulong)*puVar9 * 0x10 + 0x128);
		//         goto code_r0x00c2bb60;
		//       }
		//       uVar8 = uVar8 + 1;
		//       puVar9 = puVar9 + 4;
		//     } while (uVar8 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar6 = (undefined8 *)FUN_004ebb78(plVar10,*(long *)PTR_DAT_01429070,0);
		// code_r0x00c2bb60:
		//                     /* WARNING: Could not recover jumptable at 0x00c2bb78. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar6)(plVar10,0,uVar5,puVar6[1]);
		//   return;
		// }
	}

	// RVA: 0x719904
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseObject$$.ctor @ 0x719904
		// // void BaseObject___ctor (BaseObject_o* __this, const MethodInfo* method);
		//
		// undefined4
		// FUN_00719904(undefined1 param_1 [16],undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//             undefined4 param_5,undefined4 param_6)
		//
		// {
		//   undefined4 uStack0000000000000008;
		//   undefined4 uStack000000000000000c;
		//
		//   uStack0000000000000008 = param_3;
		//   uStack000000000000000c = param_4;
		//   if ((bRam00000000014c8de8 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01460f40);
		//     bRam00000000014c8de8 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00711bf8(param_5,param_6,&stack0x00000000);
		//   return 0;
		// }
	}
}
