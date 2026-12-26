// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3874 | Namespace: (global) | Type: RealTimeZone
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[ExecuteInEditMode]
public class RealTimeZone : MonoBehaviour
{
	// Fields
	private LineRenderer _lr; // 0x18
	private List<Vector3> _points; // 0x20
	private bool _visible; // 0x28
	private Vector3 _oldCenter; // 0x2C
	public bool updateLine; // 0x38
	public bool visible; // 0x39
	public string pointName; // 0x40
	public int level; // 0x48

	// Methods

	// RVA: 0x9FC07C
	public virtual void Awake() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] RealTimeZone$$Awake @ 0x9FC07C
		// // public virtual void Awake() { }
		//
		// void FUN_009fc07c(void)
		//
		// {
		//   FUN_009dcac8();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0x9FC17C
	public List<Vector2> GetPoints() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] RealTimeZone$$GetPoints @ 0x9FC17C
		// // public List<Vector2> GetPoints() { }
		//
		// void FUN_009fc17c(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   int in_w8;
		//   long unaff_x19;
		//
		//   if (in_w8 == 0) {
		//     uVar1 = 0;
		//   }
		//   else {
		//     if (((*(byte *)(*(long *)PTR_DAT_01452d70 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01452d70 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar1 = FUN_00bde744(0);
		//   }
		//   lVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01420db0);
		//   FUN_006f7784(lVar2,0);
		//   *(undefined8 *)(lVar2 + 0x20) = uVar1;
		//   *(long *)(unaff_x19 + 0x10) = lVar2;
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_009fba5c(lVar2);
		//   return;
		// }
	}

	// RVA: 0x9FC31C
	public Area2D GetArea() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] RealTimeZone$$GetArea @ 0x9FC31C
		// // public Area2D GetArea() { }
		//
		// void FUN_009fc31c(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x9FC414
	public virtual void Update() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] RealTimeZone$$Update @ 0x9FC414
		// // public virtual void Update() { }
		//
		// undefined8 FUN_009fc414(ulong param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x20;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0143ab10);
		//     *(undefined1 *)(unaff_x20 + 0xe1b) = 1;
		//   }
		//   uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142ab68);
		//   FUN_009fc3b0();
		//   return uVar1;
		// }
	}

	// RVA: 0x9FCA34
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] RealTimeZone$$.ctor @ 0x9FCA34
		// // public void .ctor() { }
		//
		// undefined8 FUN_009fca34(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = thunk_FUN_0052cc84(**(undefined8 **)(param_1 + 0x8a8));
		//   FUN_009fca68();
		//   return uVar1;
		// }
	}
}
