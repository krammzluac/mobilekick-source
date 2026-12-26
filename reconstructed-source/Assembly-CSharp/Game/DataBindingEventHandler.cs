// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3901 | Namespace: (global) | Type: DataBindingEventHandler
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public sealed class DataBindingEventHandler : MulticastDelegate
{
	// Methods

	// RVA: 0x7224EC
	public void .ctor(object object, IntPtr method) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataBindingEventHandler$$.ctor @ 0x7224EC
		// // void DataBindingEventHandler___ctor (DataBindingEventHandler_o* __this, Il2CppObject* object, intptr_t method, const MethodInfo* method);
		//
		// long FUN_007224ec(undefined4 *param_1)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x19 + 0xecb) = 1;
		//   puVar1 = PTR_DAT_01437c48;
		//   lVar2 = **(long **)(*(long *)PTR_DAT_01437c48 + 0xb8);
		//   if (lVar2 == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     **(undefined8 **)(*(long *)puVar1 + 0xb8) = uVar3;
		//     lVar2 = **(long **)(*(long *)puVar1 + 0xb8);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_007225f4(lVar2,*(undefined8 *)PTR_DAT_01427818);
		//     lVar2 = **(long **)(*(long *)puVar1 + 0xb8);
		//   }
		//   return lVar2;
		// }
	}

	// RVA: 0x7224FC
	public virtual void Invoke(object sender) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataBindingEventHandler$$Invoke @ 0x7224FC
		// // void DataBindingEventHandler__Invoke (DataBindingEventHandler_o* __this, Il2CppObject* sender, const MethodInfo* method);
		//
		// long FUN_007224fc(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//
		//   puVar1 = PTR_DAT_01437c48;
		//   lVar2 = **(long **)(*(long *)PTR_DAT_01437c48 + 0xb8);
		//   if (lVar2 == 0) {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01446000);
		//     FUN_0072257c();
		//     **(undefined8 **)(*(long *)puVar1 + 0xb8) = uVar3;
		//     lVar2 = **(long **)(*(long *)puVar1 + 0xb8);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_007225f4(lVar2,*(undefined8 *)PTR_DAT_01427818);
		//     lVar2 = **(long **)(*(long *)puVar1 + 0xb8);
		//   }
		//   return lVar2;
		// }
	}

	// RVA: 0x722C30
	public virtual IAsyncResult BeginInvoke(object sender, AsyncCallback callback, object object) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataBindingEventHandler$$BeginInvoke @ 0x722C30
		// // System_IAsyncResult_o* DataBindingEventHandler__BeginInvoke (DataBindingEventHandler_o* __this, Il2CppObject* sender, System_AsyncCallback_o* callback, Il2CppObject* object, const MethodInfo* method);
		//
		// void FUN_00722c30(undefined1 param_1 [16],undefined8 param_2,undefined1 param_3 [16],
		//                  undefined8 param_4)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long lVar6;
		//   undefined8 *unaff_x23;
		//   uint uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//
		//   FUN_0051ea2c(0);
		//   FUN_007225f4();
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x60);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0142e270;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_0142e270,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x60);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x68);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01457ac8;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01457ac8,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x68);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x70);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01433ca8;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01433ca8,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x70);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x78);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01436b10;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01436b10,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x78);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x80);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0144fe70;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_0144fe70,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x80);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01438798;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01438798,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x90);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01449918;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01449918,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x90);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x98);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01460450;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01460450,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x98);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xa0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_014425c0;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_014425c0,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xa0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xa8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01443a50;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01443a50,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xa8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xb0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01459570;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01459570,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xb0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xb8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0142be58;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_0142be58,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xb8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   uVar9 = (undefined4)param_4;
		//   uVar8 = (undefined4)param_2;
		//   lVar3 = *(long *)(unaff_x19 + 0xc0);
		//   if (lVar3 != 0) {
		//     uVar7 = 0;
		//     while( true ) {
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = (undefined4)param_4;
		//       uVar8 = (undefined4)param_2;
		//       if (*(int *)(lVar3 + 0x18) <= (int)uVar7) break;
		//       lVar3 = *(long *)(unaff_x19 + 0xc0);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = (long)(int)uVar7;
		//       if (*(uint *)(lVar3 + 0x18) <= uVar7) {
		//         uVar4 = FUN_0051f84c();
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if (*(long *)(lVar3 + lVar6 * 8 + 0x20) != 0) {
		//         lVar5 = *(long *)(unaff_x19 + 0xc0);
		//         lVar3 = *(long *)(unaff_x19 + 0xd0);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		//           uVar4 = FUN_0051f84c();
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar5 = *(long *)(lVar5 + lVar6 * 8 + 0x20);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = FUN_00716afc(lVar5);
		//         lVar5 = *(long *)(unaff_x19 + 0xc0);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         uVar2 = *(undefined8 *)(lVar5 + lVar6 * 8 + 0x20);
		//         if (lVar3 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         func_0x00db25d4(lVar3,uVar4,uVar2,*unaff_x23);
		//       }
		//       lVar3 = *(long *)(unaff_x19 + 0xc0);
		//       uVar7 = uVar7 + 1;
		//     }
		//   }
		//   lVar3 = FUN_007224cc();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   FUN_00723178(lVar3,1);
		//   lVar3 = FUN_007224cc();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = FUN_007231ec(lVar3);
		//   func_0x00c29d94(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack0000000000000004 = uVar8;
		//   uStack000000000000000c = uVar9;
		//   FUN_00725988(lVar3);
		//   return;
		// }
	}

	// RVA: 0x722C54
	public virtual void EndInvoke(IAsyncResult result) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataBindingEventHandler$$EndInvoke @ 0x722C54
		// // void DataBindingEventHandler__EndInvoke (DataBindingEventHandler_o* __this, System_IAsyncResult_o* result, const MethodInfo* method);
		//
		// void FUN_00722c54(undefined1 param_1 [16],undefined8 param_2,undefined1 param_3 [16],
		//                  undefined8 param_4)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long lVar6;
		//   undefined8 *unaff_x23;
		//   uint uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//
		//   FUN_0051ea2c();
		//   puVar1 = PTR_DAT_0142e270;
		//   func_0x00db25d4();
		//   lVar3 = *(long *)(unaff_x19 + 0x60);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x68);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01457ac8;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01457ac8,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x68);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x70);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01433ca8;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01433ca8,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x70);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x78);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01436b10;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01436b10,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x78);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x80);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0144fe70;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_0144fe70,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x80);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01438798;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01438798,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x90);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01449918;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01449918,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x90);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x98);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01460450;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01460450,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0x98);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xa0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_014425c0;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_014425c0,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xa0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xa8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01443a50;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01443a50,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xa8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xb0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01459570;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_01459570,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xb0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   lVar3 = *(long *)(unaff_x19 + 0xd0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0xb8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_0142be58;
		//   func_0x00db25d4(lVar3,*(undefined8 *)PTR_DAT_0142be58,uVar4,*unaff_x23);
		//   lVar3 = *(long *)(unaff_x19 + 0xb8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007225f4(lVar3,*(undefined8 *)puVar1);
		//   uVar9 = (undefined4)param_4;
		//   uVar8 = (undefined4)param_2;
		//   lVar3 = *(long *)(unaff_x19 + 0xc0);
		//   if (lVar3 != 0) {
		//     uVar7 = 0;
		//     while( true ) {
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = (undefined4)param_4;
		//       uVar8 = (undefined4)param_2;
		//       if (*(int *)(lVar3 + 0x18) <= (int)uVar7) break;
		//       lVar3 = *(long *)(unaff_x19 + 0xc0);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = (long)(int)uVar7;
		//       if (*(uint *)(lVar3 + 0x18) <= uVar7) {
		//         uVar4 = FUN_0051f84c();
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if (*(long *)(lVar3 + lVar6 * 8 + 0x20) != 0) {
		//         lVar5 = *(long *)(unaff_x19 + 0xc0);
		//         lVar3 = *(long *)(unaff_x19 + 0xd0);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		//           uVar4 = FUN_0051f84c();
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar5 = *(long *)(lVar5 + lVar6 * 8 + 0x20);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = FUN_00716afc(lVar5);
		//         lVar5 = *(long *)(unaff_x19 + 0xc0);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         uVar2 = *(undefined8 *)(lVar5 + lVar6 * 8 + 0x20);
		//         if (lVar3 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         func_0x00db25d4(lVar3,uVar4,uVar2,*unaff_x23);
		//       }
		//       lVar3 = *(long *)(unaff_x19 + 0xc0);
		//       uVar7 = uVar7 + 1;
		//     }
		//   }
		//   lVar3 = FUN_007224cc();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   FUN_00723178(lVar3,1);
		//   lVar3 = FUN_007224cc();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = FUN_007231ec(lVar3);
		//   func_0x00c29d94(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack0000000000000004 = uVar8;
		//   uStack000000000000000c = uVar9;
		//   FUN_00725988(lVar3);
		//   return;
		// }
	}
}
