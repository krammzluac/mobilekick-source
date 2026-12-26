// ===== malloc @ 00011168 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void * malloc(size_t __size)

{
  void *pvVar1;
  
  pvVar1 = (void *)(*(code *)PTR_malloc_0001604c)();
  return pvVar1;
}


// ===== __aeabi_memcpy @ 00011174 =====

void __aeabi_memcpy(void)

{
  (*(code *)PTR___aeabi_memcpy_00016050)();
  return;
}


// ===== snprintf @ 00011180 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int snprintf(char *__s,size_t __maxlen,char *__format,...)

{
  int iVar1;
  
  iVar1 = (*(code *)PTR_snprintf_00016054)();
  return iVar1;
}


// ===== dlopen @ 0001118c =====

void dlopen(void)

{
  (*(code *)PTR_dlopen_00016058)();
  return;
}


// ===== dlsym @ 00011198 =====

void dlsym(void)

{
  (*(code *)PTR_dlsym_0001605c)();
  return;
}


// ===== dlerror @ 000111a4 =====

void dlerror(void)

{
  (*(code *)PTR_dlerror_00016060)();
  return;
}


// ===== free @ 000111b0 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void free(void *__ptr)

{
  (*(code *)PTR_free_00016064)();
  return;
}


// ===== __stack_chk_fail @ 000111bc =====

void __stack_chk_fail(void)

{
  (*(code *)PTR___stack_chk_fail_00016068)();
  return;
}


// ===== dlclose @ 000111c8 =====

void dlclose(void)

{
  (*(code *)PTR_dlclose_0001606c)();
  return;
}


// ===== open @ 000111d4 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int open(char *__file,int __oflag,...)

{
  int iVar1;
  
  iVar1 = (*(code *)PTR_open_00016070)();
  return iVar1;
}


// ===== read @ 000111e0 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

ssize_t read(int __fd,void *__buf,size_t __nbytes)

{
  ssize_t sVar1;
  
  sVar1 = (*(code *)PTR_read_00016074)();
  return sVar1;
}


// ===== __errno @ 000111ec =====

void __errno(void)

{
  (*(code *)PTR___errno_00016078)();
  return;
}


// ===== close @ 000111f8 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int close(int __fd)

{
  int iVar1;
  
  iVar1 = (*(code *)PTR_close_0001607c)();
  return iVar1;
}


// ===== strtol @ 00011204 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

long strtol(char *__nptr,char **__endptr,int __base)

{
  long lVar1;
  
  lVar1 = (*(code *)PTR_strtol_00016080)();
  return lVar1;
}


// ===== memcmp @ 00011210 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int memcmp(void *__s1,void *__s2,size_t __n)

{
  int iVar1;
  
  iVar1 = (*(code *)PTR_memcmp_00016084)();
  return iVar1;
}


// ===== strlen @ 0001121c =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

size_t strlen(char *__s)

{
  size_t sVar1;
  
  sVar1 = (*(code *)PTR_strlen_00016088)();
  return sVar1;
}


// ===== strcmp @ 00011228 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int strcmp(char *__s1,char *__s2)

{
  int iVar1;
  
  iVar1 = (*(code *)PTR_strcmp_0001608c)();
  return iVar1;
}


// ===== pthread_once @ 00011234 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int pthread_once(pthread_once_t *__once_control,__init_routine *__init_routine)

{
  int iVar1;
  
  iVar1 = (*(code *)PTR_pthread_once_00016090)();
  return iVar1;
}


// ===== memmem @ 00011240 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void * memmem(void *__haystack,size_t __haystacklen,void *__needle,size_t __needlelen)

{
  void *pvVar1;
  
  pvVar1 = (void *)(*(code *)PTR_memmem_00016094)();
  return pvVar1;
}


// ===== memchr @ 0001124c =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void * memchr(void *__s,int __c,size_t __n)

{
  void *pvVar1;
  
  pvVar1 = (void *)(*(code *)PTR_memchr_00016098)();
  return pvVar1;
}


// ===== __gnu_Unwind_Find_exidx @ 00011258 =====

void __gnu_Unwind_Find_exidx(void)

{
  (*(code *)PTR___gnu_Unwind_Find_exidx_0001609c)();
  return;
}


// ===== __gnu_Unwind_Restore_VFP_D @ 00011264 =====

void __gnu_Unwind_Restore_VFP_D(void)

{
  (*(code *)PTR___gnu_Unwind_Restore_VFP_D_000160a0)();
  return;
}


// ===== __gnu_Unwind_Restore_VFP @ 00011270 =====

void __gnu_Unwind_Restore_VFP(void)

{
  (*(code *)PTR___gnu_Unwind_Restore_VFP_000160a4)();
  return;
}


// ===== __gnu_Unwind_Restore_VFP_D_16_to_31 @ 0001127c =====

void __gnu_Unwind_Restore_VFP_D_16_to_31(void)

{
  (*(code *)PTR___gnu_Unwind_Restore_VFP_D_16_to_31_000160a8)();
  return;
}


// ===== __gnu_Unwind_Restore_WMMXD @ 00011288 =====

void __gnu_Unwind_Restore_WMMXD(void)

{
  (*(code *)PTR___gnu_Unwind_Restore_WMMXD_000160ac)();
  return;
}


// ===== __gnu_Unwind_Restore_WMMXC @ 00011294 =====

void __gnu_Unwind_Restore_WMMXC(void)

{
                    /* WARNING: Could not recover jumptable at 0x0001129c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)PTR___gnu_Unwind_Restore_WMMXC_000160b0)();
  return;
}


// ===== abort @ 000112a0 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void abort(void)

{
  (*(code *)PTR_abort_000160b4)();
  return;
}


// ===== restore_core_regs @ 000112ac =====

void restore_core_regs(void)

{
  (*(code *)PTR_restore_core_regs_000160b8)();
  return;
}


// ===== memcpy @ 000112b8 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void * memcpy(void *__dest,void *__src,size_t __n)

{
  void *pvVar1;
  
  pvVar1 = (void *)(*(code *)PTR_memcpy_000160bc)();
  return pvVar1;
}


// ===== __gnu_Unwind_RaiseException @ 000112c4 =====

void __gnu_Unwind_RaiseException(void)

{
  (*(code *)PTR___gnu_Unwind_RaiseException_000160c0)();
  return;
}


// ===== _Unwind_VRS_Get @ 000112d0 =====

void _Unwind_VRS_Get(void)

{
  (*(code *)PTR__Unwind_VRS_Get_000160c4)();
  return;
}


// ===== _Unwind_VRS_Set @ 000112dc =====

void _Unwind_VRS_Set(void)

{
  (*(code *)PTR__Unwind_VRS_Set_000160c8)();
  return;
}


// ===== __cxa_begin_cleanup @ 000112e8 =====

void __cxa_begin_cleanup(void)

{
  (*(code *)PTR___cxa_begin_cleanup_000160cc)();
  return;
}


// ===== __cxa_type_match @ 000112f4 =====

void __cxa_type_match(void)

{
  (*(code *)PTR___cxa_type_match_000160d0)();
  return;
}


// ===== __gnu_unwind_execute @ 00011300 =====

void __gnu_unwind_execute(void)

{
  (*(code *)PTR___gnu_unwind_execute_000160d4)();
  return;
}


// ===== __gnu_Unwind_Save_VFP_D @ 0001130c =====

void __gnu_Unwind_Save_VFP_D(void)

{
  (*(code *)PTR___gnu_Unwind_Save_VFP_D_000160d8)();
  return;
}


// ===== __gnu_Unwind_Save_VFP @ 00011318 =====

void __gnu_Unwind_Save_VFP(void)

{
  (*(code *)PTR___gnu_Unwind_Save_VFP_000160dc)();
  return;
}


// ===== __gnu_Unwind_Save_VFP_D_16_to_31 @ 00011324 =====

void __gnu_Unwind_Save_VFP_D_16_to_31(void)

{
  (*(code *)PTR___gnu_Unwind_Save_VFP_D_16_to_31_000160e0)();
  return;
}


// ===== __gnu_Unwind_Save_WMMXD @ 00011330 =====

void __gnu_Unwind_Save_WMMXD(void)

{
  (*(code *)PTR___gnu_Unwind_Save_WMMXD_000160e4)();
  return;
}


// ===== __gnu_Unwind_Save_WMMXC @ 0001133c =====

void __gnu_Unwind_Save_WMMXC(void)

{
  (*(code *)PTR___gnu_Unwind_Save_WMMXC_000160e8)();
  return;
}


// ===== __gnu_Unwind_Resume @ 00011348 =====

void __gnu_Unwind_Resume(void)

{
  (*(code *)PTR___gnu_Unwind_Resume_000160ec)();
  return;
}


// ===== __gnu_Unwind_Resume_or_Rethrow @ 00011354 =====

void __gnu_Unwind_Resume_or_Rethrow(void)

{
  (*(code *)PTR___gnu_Unwind_Resume_or_Rethrow_000160f0)();
  return;
}


// ===== __gnu_Unwind_ForcedUnwind @ 00011360 =====

void __gnu_Unwind_ForcedUnwind(void)

{
  (*(code *)PTR___gnu_Unwind_ForcedUnwind_000160f4)();
  return;
}


// ===== __gnu_Unwind_Backtrace @ 0001136c =====

void __gnu_Unwind_Backtrace(void)

{
  (*(code *)PTR___gnu_Unwind_Backtrace_000160f8)();
  return;
}


// ===== _Unwind_VRS_Pop @ 00011378 =====

void _Unwind_VRS_Pop(void)

{
  (*DAT_000160fc)();
  return;
}


// ===== _FINI_0 @ 00011384 =====

void _FINI_0(void)

{
  (*(code *)PTR___cxa_finalize_00016048)((int)&DAT_00011390 + DAT_00011390);
  return;
}


// ===== JNI_OnLoad @ 00011394 =====

/* WARNING: Restarted to delay deadcode elimination for space: stack */

undefined4 JNI_OnLoad(int *param_1)

{
  undefined4 uVar1;
  int iVar2;
  int *local_c;
  
  local_c = (int *)0x0;
  (**(code **)(*param_1 + 0x10))(param_1,&local_c,0);
  uVar1 = (**(code **)(*local_c + 0x18))(local_c,"com/unity3d/player/NativeLoader");
  iVar2 = (**(code **)(*local_c + 0x35c))(local_c,uVar1,DAT_00011440 + 0x113e8,2);
  if (iVar2 < 0) {
    (**(code **)(*local_c + 0x48))(local_c,"com/unity3d/player/NativeLoader");
    return 0xffffffff;
  }
  return 0x10006;
}


// ===== FUN_00011444 @ 00011444 =====

void FUN_00011444(int *param_1,undefined4 param_2,undefined4 param_3)

{
  uint uVar1;
  int iVar2;
  void *__ptr;
  undefined4 uVar3;
  code *pcVar4;
  int iVar5;
  char *__s;
  undefined4 local_c28;
  char acStack_c24 [1024];
  char acStack_824 [2048];
  int local_24;
  
  local_24 = **(int **)(DAT_00011634 + 0x11460);
  uVar1 = FUN_000126bc();
  iVar2 = 0;
  if ((uVar1 & 4) == 0) goto LAB_00011614;
  iVar2 = (**(code **)(*param_1 + 0x2a0))(param_1,param_3);
  __ptr = malloc(iVar2 + 1U);
  uVar3 = (**(code **)(*param_1 + 0x2a4))(param_1,param_3,0);
  __aeabi_memcpy(__ptr,uVar3,iVar2 + 1U);
  (**(code **)(*param_1 + 0x2a8))(param_1,param_3,uVar3);
  if (*(int *)(DAT_00011638 + 0x114ec) == 0) {
    iVar2 = (**(code **)(*param_1 + 0x36c))(param_1,&local_c28);
    if (iVar2 < 0) {
      pcVar4 = *(code **)(*param_1 + 0x48);
      __s = (char *)(DAT_00011698 + 0x115b8);
    }
    else {
      snprintf(acStack_824,0x7ff,"%s/%s",__ptr,"libunity.so");
      iVar2 = dlopen(acStack_824,1);
      if ((iVar2 == 0) && (iVar2 = dlopen("libunity.so",1), iVar2 == 0)) {
        uVar3 = dlerror();
        __s = acStack_c24;
        snprintf(__s,0x400,"Unable to load library: %s [%s]",acStack_824,uVar3);
        pcVar4 = *(code **)(*param_1 + 0x48);
      }
      else {
        pcVar4 = (code *)dlsym(iVar2,"JNI_OnLoad");
        if ((pcVar4 == (code *)0x0) || (iVar5 = (*pcVar4)(local_c28,0), iVar5 < 0x10007)) {
          *(int *)(DAT_00011674 + 0x115c4) = iVar2;
          goto LAB_000115fc;
        }
        pcVar4 = *(code **)(*param_1 + 0x48);
        __s = "Unsupported VM version";
      }
    }
    (*pcVar4)(param_1,__s);
  }
LAB_000115fc:
  free(__ptr);
  iVar2 = *(int *)(DAT_0001169c + 0x11610);
  if (iVar2 != 0) {
    iVar2 = 1;
  }
LAB_00011614:
  if (**(int **)(DAT_000116a0 + 0x11624) != local_24) {
                    /* WARNING: Subroutine does not return */
    __stack_chk_fail(iVar2);
  }
  return;
}


// ===== FUN_000116a4 @ 000116a4 =====

undefined4 FUN_000116a4(int *param_1)

{
  int iVar1;
  code *pcVar2;
  int iVar3;
  undefined4 local_14;
  
  iVar3 = *(int *)(DAT_0001173c + 0x116bc);
  if (iVar3 != 0) {
    *(undefined4 *)(DAT_00011740 + 0x116d0) = 0;
    iVar1 = (**(code **)(*param_1 + 0x36c))(param_1,&local_14);
    if (iVar1 < 0) {
      (**(code **)(*param_1 + 0x48))(param_1,DAT_00011754 + 0x1172c);
    }
    else {
      pcVar2 = (code *)dlsym(iVar3,"JNI_OnUnload");
      if (pcVar2 != (code *)0x0) {
        (*pcVar2)(local_14,0);
      }
      dlclose(iVar3);
    }
  }
  return 1;
}


// ===== FUN_00011758 @ 00011758 =====

/* WARNING: Removing unreachable block (ram,0x00011bfc) */

void FUN_00011758(void)

{
  int *piVar1;
  int iVar2;
  ssize_t sVar3;
  void *__ptr;
  uint uVar4;
  char *pcVar5;
  long lVar6;
  char *pcVar7;
  code *pcVar8;
  uint uVar9;
  uint *puVar10;
  byte *__s;
  byte *pbVar11;
  char cVar12;
  undefined4 uVar13;
  int extraout_r1;
  char *pcVar14;
  char *pcVar15;
  uint uVar16;
  byte *pbVar17;
  uint uVar18;
  int iVar19;
  char cVar20;
  char cVar21;
  int iVar22;
  char *pcVar23;
  size_t sVar24;
  void *pvVar25;
  byte *pbVar26;
  int iVar27;
  int iVar28;
  bool bVar29;
  uint local_12c;
  char *local_128;
  uint local_124;
  int local_28;
  
  iVar22 = DAT_00012618;
  iVar28 = DAT_00012614;
  iVar2 = DAT_00012610;
  piVar1 = *(int **)(DAT_00012608 + 0x11780);
  *(undefined1 *)(DAT_0001260c + 0x11784) = 1;
  *(undefined4 *)(iVar22 + 0x1178c) = 1;
  *(undefined1 *)(iVar2 + 0x11790) = 1;
  sVar24 = 0;
  local_28 = *piVar1;
  *(undefined4 *)(iVar28 + 0x11788) = 0;
  *(undefined4 *)(iVar28 + 0x1178c) = 0;
  iVar2 = open("/proc/cpuinfo",0);
  if (-1 < iVar2) {
    do {
      while( true ) {
        sVar3 = read(iVar2,&local_128,0x100);
        if (-1 < sVar3) break;
        piVar1 = (int *)__errno();
        if (*piVar1 != 4) goto LAB_000117f0;
      }
      sVar24 = sVar3 + sVar24;
    } while (sVar3 != 0);
LAB_000117f0:
    close(iVar2);
    if ((-1 < (int)sVar24) && (__ptr = malloc(sVar24), __ptr != (void *)0x0)) {
      iVar28 = 0;
      iVar2 = open("/proc/cpuinfo",0);
      if (-1 < iVar2) {
        do {
          while( true ) {
            if ((int)sVar24 <= iVar28) goto LAB_000118b4;
            sVar3 = read(iVar2,(void *)((int)__ptr + iVar28),sVar24 - iVar28);
            if (-1 < sVar3) break;
            piVar1 = (int *)__errno();
            if (*piVar1 != 4) {
              if (iVar28 != 0) goto LAB_000118b4;
              close(iVar2);
              goto LAB_00011a28;
            }
          }
          iVar28 = sVar3 + iVar28;
        } while (sVar3 != 0);
LAB_000118b4:
        close(iVar2);
        if (-1 < iVar28) {
          FUN_000127ec(&local_128,"/sys/devices/system/cpu/present");
          FUN_000127ec(&local_12c,"/sys/devices/system/cpu/possible");
          local_12c = (uint)local_128 & local_12c;
          uVar4 = local_12c - (local_12c >> 1 & 0x55555555);
          uVar4 = (uVar4 & 0x33333333) + (uVar4 >> 2 & 0x33333333);
          uVar4 = (uVar4 + (uVar4 >> 4) & 0xf0f0f0f) * 0x1010101 >> 0x18;
          if (local_12c == 0) {
            uVar4 = 1;
          }
          *(uint *)(DAT_0001261c + 0x1193c) = uVar4;
          pcVar14 = "CPU architecture";
          pcVar5 = (char *)FUN_000126f0(__ptr,iVar28);
          if (pcVar5 != (char *)0x0) {
            pcVar14 = (char *)0xa;
            lVar6 = strtol(pcVar5,&local_128,10);
            if ((6 < lVar6) && (pcVar5 < local_128)) {
              pcVar14 = "Processor";
              pcVar7 = (char *)FUN_000126f0(__ptr,iVar28);
              if (pcVar7 != (char *)0x0) {
                cVar20 = *pcVar7;
                pcVar15 = pcVar7;
                if (cVar20 == '\0') {
                  free(pcVar7);
                }
                else {
                  do {
                    while (pcVar23 = pcVar15, cVar20 == '\t' || cVar20 == ' ') {
                      cVar20 = pcVar15[1];
                      pcVar15 = pcVar15 + 1;
                    }
                    while ((cVar20 != '\0' && (cVar20 != '\t' && cVar20 != ' '))) {
                      cVar20 = pcVar23[1];
                      pcVar23 = pcVar23 + 1;
                    }
                    if ((int)pcVar23 - (int)pcVar15 == 5) {
                      pcVar14 = (char *)0x5;
                      iVar2 = memcmp(pcVar15,"(v6l)",5);
                      if (iVar2 == 0) {
                        free(pcVar7);
                        goto joined_r0x000125f8;
                      }
                    }
                    pcVar15 = pcVar23;
                  } while (cVar20 != '\0');
                  free(pcVar7);
                }
              }
              *(uint *)(DAT_00012620 + 0x11a5c) = *(uint *)(DAT_00012620 + 0x11a5c) | 1;
            }
joined_r0x000125f8:
            if (5 < lVar6) {
              *(uint *)(DAT_00012624 + 0x11a78) = *(uint *)(DAT_00012624 + 0x11a78) | 8;
            }
            free(pcVar5);
          }
          dlerror();
          iVar2 = dlopen("libc.so",0);
          if (iVar2 != 0) {
            pcVar8 = (code *)dlsym(iVar2,"getauxval");
            if (pcVar8 == (code *)0x0) {
              dlclose(iVar2);
            }
            else {
              uVar4 = (*pcVar8)(0x10);
              dlclose(iVar2);
              if (uVar4 != 0) goto LAB_00012144;
            }
          }
          pcVar14 = (char *)(DAT_0001263c + 0x11af0);
          do {
            iVar2 = open(pcVar14,0);
            if (iVar2 != -1) {
              if (-1 < iVar2) {
                goto LAB_00011b28;
              }
              break;
            }
            piVar1 = (int *)__errno();
          } while (*piVar1 == 4);
          goto LAB_00011ba8;
        }
      }
LAB_00011a28:
      if (**(int **)(DAT_000126b4 + 0x11a38) == local_28) goto LAB_000125dc;
      goto LAB_0001189c;
    }
  }
  if (**(int **)(DAT_000126b8 + 0x11890) == local_28) {
    return;
  }
  goto LAB_0001189c;
  while (piVar1 = (int *)__errno(), *piVar1 == 4) {
LAB_00011b28:
    pcVar14 = (char *)0x8;
    sVar3 = read(iVar2,&local_128,8);
    if (sVar3 != -1) {
      uVar4 = 0;
      if (sVar3 < 1) goto LAB_00011b98;
      if (local_128 == (char *)0x0) {
        if (local_124 == 0) goto LAB_00011b98;
      }
      else {
        uVar4 = local_124;
        if (local_128 == (char *)0x10) goto LAB_00011b98;
      }
      goto LAB_00011b28;
    }
  }
  uVar4 = 0;
LAB_00011b98:
  close(iVar2);
  if (uVar4 == 0) {
LAB_00011ba8:
    pcVar14 = (char *)FUN_000126f0(__ptr,iVar28,"CPU architecture");
    if (pcVar14 != (char *)0x0) {
      lVar6 = strtol(pcVar14,(char **)0x0,10);
      free(pcVar14);
      if (lVar6 < 8) goto LAB_00011c00;
      uVar4 = 0x73040;
      uVar9 = 0x10000;
      goto LAB_0001214c;
    }
LAB_00011c00:
    pcVar5 = (char *)FUN_000126f0(__ptr,iVar28,"Features");
    if (pcVar5 != (char *)0x0) {
      cVar21 = *pcVar5;
      pcVar14 = pcVar5;
      cVar20 = cVar21;
      if (cVar21 == '\0') {
        free(pcVar5);
      }
      else {
        do {
          while (pcVar7 = pcVar14, cVar20 == '\t' || cVar20 == ' ') {
            pcVar14 = pcVar14 + 1;
            cVar20 = *pcVar14;
          }
          while ((cVar20 != '\0' && (cVar20 != '\t' && cVar20 != ' '))) {
            cVar20 = pcVar7[1];
            pcVar7 = pcVar7 + 1;
          }
          pcVar15 = pcVar5;
          cVar12 = cVar21;
          if (((int)pcVar7 - (int)pcVar14 == 3) &&
             (iVar2 = memcmp(pcVar14,&DAT_0001205c,3), iVar2 == 0)) {
            uVar4 = 0x40;
            goto LAB_00011d08;
          }
          pcVar14 = pcVar7;
        } while (cVar20 != '\0');
        uVar4 = 0;
LAB_00011d08:
        do {
          while (pcVar14 = pcVar15, cVar12 == '\t' || cVar12 == ' ') {
            pcVar15 = pcVar15 + 1;
            cVar12 = *pcVar15;
          }
          while ((cVar12 != '\0' && (cVar12 != '\t' && cVar12 != ' '))) {
            cVar12 = pcVar14[1];
            pcVar14 = pcVar14 + 1;
          }
          if (((int)pcVar14 - (int)pcVar15 == 5) && (iVar2 = memcmp(pcVar15,"vfpv3",5), iVar2 == 0))
          {
            uVar4 = uVar4 | 0x2000;
            break;
          }
          pcVar15 = pcVar14;
        } while (cVar12 != '\0');
        pvVar25 = (void *)(DAT_00012640 + 0x11da0);
        pcVar14 = pcVar5;
        cVar20 = cVar21;
        do {
          while (pcVar7 = pcVar14, cVar20 == '\t' || cVar20 == ' ') {
            pcVar14 = pcVar14 + 1;
            cVar20 = *pcVar14;
          }
          while ((cVar20 != '\0' && (cVar20 != '\t' && cVar20 != ' '))) {
            cVar20 = pcVar7[1];
            pcVar7 = pcVar7 + 1;
          }
          if (((int)pcVar7 - (int)pcVar14 == 8) && (iVar2 = memcmp(pcVar14,pvVar25,8), iVar2 == 0))
          {
            uVar4 = uVar4 | 0x4000;
            break;
          }
          pcVar14 = pcVar7;
        } while (cVar20 != '\0');
        pvVar25 = (void *)(DAT_00012644 + 0x11e28);
        pcVar14 = pcVar5;
        cVar20 = cVar21;
        do {
          while (pcVar7 = pcVar14, cVar20 == '\t' || cVar20 == ' ') {
            pcVar14 = pcVar14 + 1;
            cVar20 = *pcVar14;
          }
          while ((cVar20 != '\0' && (cVar20 != '\t' && cVar20 != ' '))) {
            cVar20 = pcVar7[1];
            pcVar7 = pcVar7 + 1;
          }
          pcVar15 = pcVar5;
          cVar12 = cVar21;
          if (((int)pcVar7 - (int)pcVar14 == 5) && (iVar2 = memcmp(pcVar14,pvVar25,5), iVar2 == 0))
          {
            uVar4 = uVar4 | 0x10000;
            break;
          }
          pcVar14 = pcVar7;
        } while (cVar20 != '\0');
        do {
          while (pcVar14 = pcVar15, cVar12 == '\t' || cVar12 == ' ') {
            pcVar15 = pcVar15 + 1;
            cVar12 = *pcVar15;
          }
          while ((cVar12 != '\0' && (cVar12 != '\t' && cVar12 != ' '))) {
            cVar12 = pcVar14[1];
            pcVar14 = pcVar14 + 1;
          }
          bVar29 = (int)pcVar14 - (int)pcVar15 == 4;
          if (bVar29) {
            pcVar15 = *(char **)pcVar15;
          }
          if (bVar29 && pcVar15 == (char *)0x6e6f656e) {
            uVar4 = uVar4 | 0x1000;
            break;
          }
          pcVar15 = pcVar14;
        } while (cVar12 != '\0');
        pvVar25 = (void *)(DAT_00012648 + 0x11f30);
        pcVar14 = pcVar5;
        cVar20 = cVar21;
        do {
          while (pcVar7 = pcVar14, cVar20 == '\t' || cVar20 == ' ') {
            pcVar14 = pcVar14 + 1;
            cVar20 = *pcVar14;
          }
          while ((cVar20 != '\0' && (cVar20 != '\t' && cVar20 != ' '))) {
            cVar20 = pcVar7[1];
            pcVar7 = pcVar7 + 1;
          }
          if (((int)pcVar7 - (int)pcVar14 == 5) && (iVar2 = memcmp(pcVar14,pvVar25,5), iVar2 == 0))
          {
            uVar4 = uVar4 | 0x20000;
            break;
          }
          pcVar14 = pcVar7;
        } while (cVar20 != '\0');
        pvVar25 = (void *)(DAT_0001264c + 0x11fb0);
        pcVar14 = pcVar5;
        cVar20 = cVar21;
        do {
          while (pcVar7 = pcVar14, cVar20 == '\t' || cVar20 == ' ') {
            pcVar14 = pcVar14 + 1;
            cVar20 = *pcVar14;
          }
          while ((cVar20 != '\0' && (cVar20 != '\t' && cVar20 != ' '))) {
            cVar20 = pcVar7[1];
            pcVar7 = pcVar7 + 1;
          }
          pcVar15 = pcVar5;
          cVar12 = cVar21;
          if (((int)pcVar7 - (int)pcVar14 == 5) && (iVar2 = memcmp(pcVar14,pvVar25,5), iVar2 == 0))
          {
            uVar4 = uVar4 | 0x40000;
            break;
          }
          pcVar14 = pcVar7;
        } while (cVar20 != '\0');
        do {
          while (pcVar7 = pcVar15, cVar12 == '\t' || cVar12 == ' ') {
            pcVar15 = pcVar15 + 1;
            cVar12 = *pcVar15;
          }
          while ((cVar12 != '\0' && (cVar12 != '\t' && cVar12 != ' '))) {
            cVar12 = pcVar7[1];
            pcVar7 = pcVar7 + 1;
          }
          bVar29 = (int)pcVar7 - (int)pcVar15 == 4;
          pcVar14 = pcVar15;
          if (bVar29) {
            pcVar14 = *(char **)pcVar15;
          }
          if (bVar29 && pcVar14 == (char *)0x76696469) {
            uVar4 = uVar4 | 0x60000;
            break;
          }
          pcVar15 = pcVar7;
        } while (cVar12 != '\0');
        pvVar25 = (void *)(DAT_00012650 + 0x120b0);
        pcVar7 = pcVar5;
        do {
          while (pcVar15 = pcVar7, cVar21 == '\t' || cVar21 == ' ') {
            cVar21 = pcVar7[1];
            pcVar7 = pcVar7 + 1;
          }
          while ((cVar21 != '\0' && (cVar21 != '\t' && cVar21 != ' '))) {
            cVar21 = pcVar15[1];
            pcVar15 = pcVar15 + 1;
          }
          if ((int)pcVar15 - (int)pcVar7 == 6) {
            pcVar14 = (char *)0x6;
            iVar2 = memcmp(pcVar7,pvVar25,6);
            if (iVar2 == 0) {
              free(pcVar5);
              uVar4 = uVar4 | 0x200;
              goto LAB_00012144;
            }
          }
          pcVar7 = pcVar15;
        } while (cVar21 != '\0');
        free(pcVar5);
        if (uVar4 != 0) goto LAB_00012144;
      }
    }
  }
  else {
LAB_00012144:
    uVar9 = uVar4 & 0x10000;
    if (uVar9 != 0) {
LAB_0001214c:
      pcVar14 = (char *)(*(uint *)(DAT_00012654 + 0x12158) | 0xc2);
      *(uint *)(DAT_00012654 + 0x12158) = (uint)pcVar14;
    }
    bVar29 = (uVar4 & 0x6000) != 0;
    if (bVar29) {
      pcVar14 = DAT_00012658;
    }
    if (bVar29) {
      *(uint *)(pcVar14 + 0x12178) = *(uint *)(pcVar14 + 0x12178) | 2;
    }
    if ((uVar4 & 0x40) != 0) {
      uVar18 = 0x10;
      uVar16 = *(uint *)(DAT_0001265c + 0x12198);
      if ((uVar16 & 1) != 0) {
        uVar18 = 2;
      }
      *(uint *)(DAT_0001265c + 0x12198) = uVar18 | uVar16;
    }
    iVar2 = DAT_00012664;
    uVar18 = *(uint *)(DAT_00012660 + 0x121c0);
    uVar13 = *(undefined4 *)(DAT_00012660 + 0x121c4);
    uVar16 = uVar18;
    if ((uVar4 & 0x1000) != 0) {
      *(uint *)(DAT_00012664 + 0x121e4) = uVar18 | 0x26;
      *(undefined4 *)(iVar2 + 0x121e8) = uVar13;
      iVar2 = DAT_00012668;
      uVar16 = uVar18 | 0x26;
      if (uVar9 != 0) {
        *(uint *)(DAT_00012668 + 0x12200) = uVar18 | 0x126;
        *(undefined4 *)(iVar2 + 0x12204) = uVar13;
        uVar16 = uVar18 | 0x126;
      }
    }
    iVar2 = DAT_0001266c;
    uVar9 = uVar16 & 2;
    if (uVar9 != 0) {
      uVar16 = uVar16 | 0x11;
    }
    uVar16 = uVar16 | (uVar4 & 0x20000) >> 8 | (uVar4 & 0x40000) >> 8;
    if (((uVar4 & 0x40000) != 0 || uVar9 != 0) || ((uVar4 & 0x20000) != 0)) {
      *(uint *)(DAT_0001266c + 0x12238) = uVar16;
      *(undefined4 *)(iVar2 + 0x1223c) = uVar13;
    }
    iVar2 = DAT_00012670;
    if ((uVar4 & 0x200) != 0) {
      *(uint *)(DAT_00012670 + 0x1224c) = uVar16 | 0x800;
      *(undefined4 *)(iVar2 + 0x12250) = uVar13;
    }
  }
  dlerror();
  iVar22 = 0;
  iVar2 = dlopen("libc.so",0);
  if (iVar2 != 0) {
    pcVar8 = (code *)dlsym(iVar2,"getauxval");
    if (pcVar8 == (code *)0x0) {
      dlclose(iVar2);
    }
    else {
      uVar4 = (*pcVar8)(0x1a);
      dlclose(iVar2);
      if (uVar4 != 0) {
        if ((uVar4 & 1) != 0) {
          *(uint *)(DAT_00012674 + 0x122b8) = *(uint *)(DAT_00012674 + 0x122b8) | 0x1000;
        }
        if ((uVar4 & 2) != 0) {
          *(uint *)(DAT_00012678 + 0x122d8) = *(uint *)(DAT_00012678 + 0x122d8) | 0x2000;
        }
        if ((uVar4 & 4) != 0) {
          *(uint *)(DAT_0001267c + 0x122f8) = *(uint *)(DAT_0001267c + 0x122f8) | 0x4000;
        }
        if ((uVar4 & 8) != 0) {
          *(uint *)(DAT_00012680 + 0x12318) = *(uint *)(DAT_00012680 + 0x12318) | 0x8000;
        }
        if ((uVar4 & 0x10) != 0) {
          *(uint *)(DAT_00012684 + 0x12334) = *(uint *)(DAT_00012684 + 0x12334) | 0x10000;
        }
      }
    }
  }
  iVar27 = DAT_00012688 + 0x1235c;
  iVar2 = DAT_0001268c + 0x12364;
  puVar10 = (uint *)(DAT_00012690 + 0x1236c);
  do {
    __s = (byte *)FUN_000126f0(__ptr,iVar28,*(undefined4 *)(iVar27 + iVar22 * 8));
    if (__s != (byte *)0x0) {
      sVar24 = strlen((char *)__s);
      pbVar17 = __s + sVar24;
      uVar4 = (uint)*__s;
      if ((uVar4 == 0x30) && ((__s[1] | 0x20) == 0x78)) {
        if (2 < (int)sVar24) {
          iVar19 = 2;
          uVar9 = 0;
          do {
            uVar16 = (uint)__s[iVar19];
            uVar4 = uVar16 - 0x30;
            if (9 < uVar4) {
              uVar4 = uVar16 - 0x61;
              if (5 < uVar4) {
                uVar4 = uVar16 - 0x41;
              }
              if (5 < uVar4) break;
              uVar4 = uVar4 + 10;
            }
            iVar19 = iVar19 + 1;
            uVar9 = uVar4 + uVar9 * 0x10;
          } while (iVar19 < (int)sVar24);
          if ((iVar19 != 2) && (__s + 2 < __s + iVar19)) {
LAB_000124d4:
            iVar19 = iVar2 + iVar22 * 8;
            *puVar10 = *puVar10 |
                       ((1 << *(sbyte *)(iVar19 + 6)) - 1U & uVar9) << *(sbyte *)(iVar19 + 5);
          }
        }
      }
      else {
        pbVar26 = __s;
        if (iVar22 == 3) {
          if (0 < (int)sVar24) {
            uVar4 = uVar4 - 0x30;
            uVar9 = 0;
            if (uVar4 < 10) {
              uVar9 = 0;
              pbVar11 = __s + 1;
              do {
                pbVar26 = pbVar11;
                pbVar11 = (byte *)(uVar9 * 5);
                uVar9 = uVar4 + uVar9 * 10;
                if (pbVar26 < pbVar17) {
                  pbVar11 = pbVar26 + 1;
                  uVar4 = *pbVar26 - 0x30;
                }
              } while (pbVar26 < pbVar17 && uVar4 < 10);
            }
LAB_000124c0:
            if ((pbVar26 != __s) && (__s < pbVar26)) goto LAB_000124d4;
          }
        }
        else if (0 < (int)sVar24) {
          uVar9 = 0;
          do {
            pbVar11 = pbVar26 + 1;
            uVar16 = uVar4 - 0x30;
            if (9 < uVar16) {
              uVar16 = uVar4 - 0x61;
              if (5 < uVar16) {
                uVar16 = uVar4 - 0x41;
              }
              if (5 < uVar16) goto LAB_000124c0;
              uVar16 = uVar16 + 10;
            }
            uVar9 = uVar16 + uVar9 * 0x10;
            pbVar26 = pbVar11;
            if (pbVar17 <= pbVar11) goto LAB_000124c0;
            uVar4 = (uint)*pbVar11;
          } while( true );
        }
      }
      free(__s);
    }
    iVar22 = iVar22 + 1;
  } while (iVar22 != 4);
  if (*(uint *)(DAT_00012694 + 0x1252c) >> 1 == 0x28800379) {
    *(uint *)(DAT_00012698 + 0x1253c) = *(uint *)(DAT_00012698 + 0x1253c) | 0x600;
  }
  pcVar14 = (char *)FUN_000126f0(__ptr,iVar28,DAT_0001269c + 0x12554);
  if (pcVar14 != (char *)0x0) {
    iVar28 = strcmp(pcVar14,(char *)(DAT_000126a0 + 0x12570));
    bVar29 = iVar28 == 0;
    iVar2 = extraout_r1;
    if (bVar29) {
      iVar2 = 0x4100c080;
      iVar28 = *(int *)(DAT_000126a4 + 0x1258c);
    }
    if ((bVar29 && iVar28 == iVar2) && (*(char *)(DAT_000126a8 + 0x1259c) == '\x01')) {
      *(uint *)(DAT_000126ac + 0x125b0) = *(uint *)(DAT_000126ac + 0x125b0) | 0x200;
    }
    free(pcVar14);
  }
  if (**(int **)(DAT_000126b0 + 0x125d0) == local_28) {
LAB_000125dc:
    free(__ptr);
    return;
  }
LAB_0001189c:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}


// ===== FUN_000126bc @ 000126bc =====

undefined8 FUN_000126bc(void)

{
  pthread_once((pthread_once_t *)(DAT_000126e4 + 0x126d0),(__init_routine *)(DAT_000126e8 + 0x126d4)
              );
  return *(undefined8 *)(DAT_000126ec + 0x126e0);
}


// ===== FUN_000126f0 @ 000126f0 =====

void * FUN_000126f0(void *param_1,size_t param_2,char *param_3)

{
  size_t __needlelen;
  void *pvVar1;
  void *pvVar2;
  void *pvVar3;
  int iVar4;
  
  __needlelen = strlen(param_3);
  pvVar1 = memmem(param_1,param_2,param_3,__needlelen);
  if (pvVar1 != (void *)0x0) {
    pvVar3 = (void *)((int)param_1 + param_2);
    do {
      pvVar2 = param_1;
      if ((pvVar1 == param_1) || (pvVar2 = pvVar1, *(char *)((int)pvVar1 + -1) == '\n')) {
        pvVar1 = memchr((void *)((int)pvVar2 + __needlelen),0x3a,
                        (int)pvVar3 - (int)((int)pvVar2 + __needlelen));
        if (pvVar1 == (void *)0x0) {
          return (void *)0x0;
        }
        if (*(char *)((int)pvVar1 + 1) != ' ') {
          return (void *)0x0;
        }
        pvVar1 = (void *)((int)pvVar1 + 2);
        pvVar2 = memchr(pvVar1,10,(int)pvVar3 - (int)pvVar1);
        if (pvVar2 == (void *)0x0) {
          pvVar2 = pvVar3;
        }
        iVar4 = (int)pvVar2 - (int)pvVar1;
        pvVar3 = malloc(iVar4 + 1);
        if (pvVar3 == (void *)0x0) {
          return (void *)0x0;
        }
        __aeabi_memcpy(pvVar3,pvVar1,iVar4);
        *(undefined1 *)((int)pvVar3 + iVar4) = 0;
        return pvVar3;
      }
      pvVar1 = memmem((void *)((int)pvVar1 + __needlelen),
                      (int)pvVar3 - (int)((int)pvVar1 + __needlelen),param_3,__needlelen);
    } while (pvVar1 != (void *)0x0);
  }
  return (void *)0x0;
}


// ===== FUN_000127ec @ 000127ec =====

void FUN_000127ec(uint *param_1,char *param_2)

{
  byte bVar1;
  int iVar2;
  ssize_t sVar3;
  int *piVar4;
  byte *pbVar5;
  uint uVar6;
  uint uVar7;
  byte *pbVar8;
  byte *pbVar9;
  int iVar10;
  byte *__s;
  uint uVar11;
  byte *pbVar12;
  bool bVar13;
  byte local_64 [64];
  int local_24;
  
  iVar10 = 0;
  local_24 = **(int **)(DAT_000129d4 + 0x12808);
  *param_1 = 0;
  iVar2 = open(param_2,0);
  if (-1 < iVar2) {
    do {
      while( true ) {
        if (0x3f < iVar10) {
          close(iVar2);
          goto LAB_00012898;
        }
        sVar3 = read(iVar2,local_64 + iVar10,0x40 - iVar10);
        if (-1 < sVar3) break;
        piVar4 = (int *)__errno();
        if (*piVar4 != 4) {
          if (iVar10 != 0) goto LAB_00012888;
          close(iVar2);
          goto LAB_000129b4;
        }
      }
      iVar10 = sVar3 + iVar10;
    } while (sVar3 != 0);
LAB_00012888:
    close(iVar2);
    if (0 < iVar10) {
LAB_00012898:
      pbVar12 = local_64 + iVar10;
      __s = local_64;
      while (bVar1 = *__s, bVar1 != 10) {
        pbVar5 = (byte *)memchr(__s,0x2c,(int)pbVar12 - (int)__s);
        if (pbVar5 == (byte *)0x0) {
          pbVar5 = pbVar12;
        }
        if ((pbVar5 <= __s) || (uVar7 = bVar1 - 0x30, 9 < uVar7)) break;
        uVar6 = 0;
        pbVar9 = __s;
        do {
          pbVar8 = pbVar9;
          pbVar9 = pbVar8 + 1;
          uVar6 = uVar7 + uVar6 * 10;
          if (pbVar9 < pbVar5) {
            uVar7 = *pbVar9 - 0x30;
          }
        } while (pbVar9 < pbVar5 && uVar7 < 10);
        if (pbVar9 == __s) break;
        uVar7 = uVar6;
        if ((pbVar9 < pbVar5) && (*pbVar9 == 0x2d)) {
          if (pbVar5 <= pbVar8 + 2) break;
          uVar7 = 0;
          iVar2 = 2;
          do {
            uVar11 = pbVar8[iVar2] - 0x30;
            bVar13 = 8 < uVar11;
            if (uVar11 < 10) {
              iVar2 = iVar2 + 1;
              uVar7 = uVar11 + uVar7 * 10;
              bVar13 = pbVar5 <= pbVar8 + iVar2;
            }
          } while (!bVar13);
          if (iVar2 == 2) break;
        }
        if ((int)uVar6 <= (int)uVar7) {
          do {
            if (uVar6 < 0x20) {
              *param_1 = *param_1 | 1 << (uVar6 & 0xff);
            }
            bVar13 = (int)uVar6 < (int)uVar7;
            uVar6 = uVar6 + 1;
          } while (bVar13);
        }
        if (pbVar5 < pbVar12) {
          pbVar5 = pbVar5 + 1;
        }
        __s = pbVar5;
        if (pbVar12 <= pbVar5) break;
      }
    }
  }
LAB_000129b4:
  if (**(int **)(DAT_000129d8 + 0x129c4) == local_24) {
    return;
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}


// ===== FUN_000129dc @ 000129dc =====

int FUN_000129dc(uint *param_1)

{
  uint uVar1;
  
  uVar1 = *param_1;
  if ((uVar1 & 0x40000000) == 0) {
    uVar1 = uVar1 & 0x7fffffff;
  }
  else {
    uVar1 = uVar1 | 0x80000000;
  }
  return (int)param_1 + uVar1;
}


// ===== FUN_000129f4 @ 000129f4 =====

int FUN_000129f4(int param_1,int param_2,uint param_3)

{
  int iVar1;
  uint uVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  
  if (param_2 == 0) {
    return 0;
  }
  iVar6 = 0;
  iVar5 = param_2 + -1;
  do {
    while( true ) {
      iVar1 = (iVar6 + iVar5) / 2;
      iVar4 = param_1 + iVar1 * 8;
      uVar2 = FUN_000129dc(iVar4);
      if (iVar1 == param_2 + -1) break;
      iVar3 = FUN_000129dc(param_1 + iVar1 * 8 + 8);
      if (param_3 < uVar2) goto LAB_00012a58;
      if (param_3 <= iVar3 - 1U) {
        return iVar4;
      }
      iVar6 = iVar1 + 1;
    }
    if (uVar2 <= param_3) {
      return iVar4;
    }
LAB_00012a58:
    if (iVar1 == iVar6) {
      return 0;
    }
    iVar5 = iVar1 + -1;
  } while( true );
}


// ===== FUN_00012a98 @ 00012a98 =====

undefined4 FUN_00012a98(int param_1)

{
  if (param_1 == 1) {
    return *(undefined4 *)(DAT_00012ae0 + 0x12ac8);
  }
  if (param_1 != 2) {
    if (param_1 == 0) {
      return *(undefined4 *)(DAT_00012adc + 0x12abc);
    }
    return 0;
  }
  return *(undefined4 *)(DAT_00012ae4 + 0x12ad4);
}


// ===== FUN_00012ae8 @ 00012ae8 =====

undefined4 FUN_00012ae8(int param_1,int param_2,undefined4 param_3)

{
  int iVar1;
  undefined4 uVar2;
  int iVar3;
  bool bVar4;
  int local_14;
  undefined4 uStack_10;
  
  uStack_10 = param_3;
  if (*(int *)(DAT_00012bdc + 0x12afc) == 0) {
    iVar1 = *(int *)(DAT_00012be4 + 0x12b3c);
    local_14 = *(int *)(DAT_00012be0 + 0x12b38) - iVar1 >> 3;
  }
  else {
    local_14 = param_2;
    iVar1 = __gnu_Unwind_Find_exidx
                      (param_2 + -2,&local_14,param_3,*(int *)(DAT_00012bdc + 0x12afc),param_1);
    if (iVar1 == 0) goto LAB_00012b18;
  }
  iVar1 = FUN_000129f4(iVar1,local_14,param_2 + -2);
  if (iVar1 != 0) {
    uVar2 = FUN_000129dc();
    iVar3 = *(int *)(iVar1 + 4);
    bVar4 = iVar3 == 1;
    if (bVar4) {
      iVar3 = 0;
      *(undefined4 *)(param_1 + 0x10) = 0;
    }
    *(undefined4 *)(param_1 + 0x48) = uVar2;
    if (bVar4) {
      return 5;
    }
    if (iVar3 < 0) {
      *(int *)(param_1 + 0x4c) = iVar1 + 4;
    }
    else {
      uVar2 = FUN_000129dc();
      *(undefined4 *)(param_1 + 0x4c) = uVar2;
    }
    *(uint *)(param_1 + 0x50) = (uint)(iVar3 < 0);
    if (**(int **)(param_1 + 0x4c) < 0) {
      iVar1 = FUN_00012a98((uint)(**(int **)(param_1 + 0x4c) << 4) >> 0x1c);
      *(int *)(param_1 + 0x10) = iVar1;
      if (iVar1 != 0) {
        return 0;
      }
      return 9;
    }
    uVar2 = FUN_000129dc();
    *(undefined4 *)(param_1 + 0x10) = uVar2;
    return 0;
  }
LAB_00012b18:
  *(undefined4 *)(param_1 + 0x10) = 0;
  return 9;
}


// ===== FUN_00012be8 @ 00012be8 =====

void FUN_00012be8(uint *param_1)

{
  if ((*param_1 & 1) == 0) {
    if ((*param_1 & 2) == 0) {
      __gnu_Unwind_Restore_VFP(param_1 + 0x12);
    }
    else {
      __gnu_Unwind_Restore_VFP_D();
    }
  }
  if ((*param_1 & 4) == 0) {
    __gnu_Unwind_Restore_VFP_D_16_to_31(param_1 + 0x34);
  }
  if ((*param_1 & 8) == 0) {
    __gnu_Unwind_Restore_WMMXD(param_1 + 0x54);
  }
  if ((*param_1 & 0x10) != 0) {
    return;
  }
  __gnu_Unwind_Restore_WMMXC(param_1 + 0x74);
  return;
}


// ===== FUN_00012c54 @ 00012c54 =====

undefined4 FUN_00012c54(int *param_1)

{
  undefined4 uVar1;
  
  if (*param_1 == 0) {
    uVar1 = 0;
  }
  else {
    uVar1 = *(undefined4 *)(*param_1 + (int)param_1);
  }
  return uVar1;
}


// ===== FUN_00012c68 @ 00012c68 =====

undefined4 FUN_00012c68(void)

{
  return 9;
}


// ===== FUN_00012c70 @ 00012c70 =====

void FUN_00012c70(void)

{
  return;
}


// ===== FUN_00012c74 @ 00012c74 =====

int FUN_00012c74(int param_1,int param_2)

{
  int iVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  code *pcVar5;
  undefined4 uVar6;
  uint uVar7;
  undefined8 uVar8;
  undefined4 uStack_3f8;
  undefined4 uStack_3f4;
  undefined4 uStack_3f0;
  undefined4 uStack_3ec;
  undefined4 uStack_3e8;
  undefined4 uStack_3e4;
  undefined4 uStack_3e0;
  undefined4 uStack_3dc;
  undefined4 uStack_3d8;
  undefined4 uStack_3d4;
  undefined4 uStack_3d0;
  undefined4 uStack_3cc;
  undefined4 uStack_3c8;
  undefined4 uStack_3c4;
  undefined4 uStack_3c0;
  undefined4 uStack_3bc;
  undefined4 uStack_3b8;
  undefined4 uStack_3b4;
  undefined1 auStack_218 [56];
  undefined4 uStack_1e0;
  int iStack_34;
  int iStack_30;
  undefined4 uStack_2c;
  
  do {
    iVar1 = FUN_00012ae8(param_1,*(undefined4 *)(param_2 + 0x40));
    if (iVar1 != 0) goto LAB_00012c94;
    *(undefined4 *)(param_1 + 0x14) = *(undefined4 *)(param_2 + 0x40);
    iVar1 = param_2;
    iVar2 = (**(code **)(param_1 + 0x10))(1,param_1);
  } while (iVar2 == 8);
  if (iVar2 == 7) {
    FUN_00012c70(0,*(undefined4 *)(param_2 + 0x40));
    uVar8 = restore_core_regs(param_2 + 4);
    iVar3 = (int)((ulonglong)uVar8 >> 0x20);
    iVar2 = (int)uVar8;
    pcVar5 = *(code **)(iVar2 + 0xc);
    uVar6 = *(undefined4 *)(iVar2 + 0x18);
    uStack_3f4 = *(undefined4 *)(iVar3 + 4);
    uStack_3f0 = *(undefined4 *)(iVar3 + 8);
    uStack_3ec = *(undefined4 *)(iVar3 + 0xc);
    uStack_3e8 = *(undefined4 *)(iVar3 + 0x10);
    iVar4 = 0;
    uStack_3e4 = *(undefined4 *)(iVar3 + 0x14);
    uStack_3e0 = *(undefined4 *)(iVar3 + 0x18);
    uStack_3dc = *(undefined4 *)(iVar3 + 0x1c);
    uStack_3d8 = *(undefined4 *)(iVar3 + 0x20);
    uStack_3d4 = *(undefined4 *)(iVar3 + 0x24);
    uStack_3d0 = *(undefined4 *)(iVar3 + 0x28);
    uStack_3cc = *(undefined4 *)(iVar3 + 0x2c);
    uStack_3c8 = *(undefined4 *)(iVar3 + 0x30);
    uStack_3c4 = *(undefined4 *)(iVar3 + 0x34);
    uStack_3c0 = *(undefined4 *)(iVar3 + 0x38);
    uStack_3bc = *(undefined4 *)(iVar3 + 0x3c);
    uStack_3b8 = *(undefined4 *)(iVar3 + 0x40);
    uStack_3f8 = 0;
    uStack_2c = 0;
    iStack_34 = param_2;
    iStack_30 = param_1;
    do {
      iVar3 = FUN_00012ae8(iVar2,uStack_3b8);
      if (iVar1 == 0) {
        uVar7 = 9;
      }
      else {
        uVar7 = 10;
      }
      if (iVar3 == 0) {
        *(undefined4 *)(iVar2 + 0x14) = uStack_3b8;
        memcpy(auStack_218,&uStack_3f8,0x1e0);
        iVar4 = (**(code **)(iVar2 + 0x10))(uVar7,iVar2,auStack_218);
        uStack_3b4 = uStack_1e0;
      }
      else {
        uVar7 = uVar7 | 0x10;
        uStack_3b4 = uStack_3c0;
      }
      iVar1 = (*pcVar5)(1,uVar7,iVar2,iVar2,&uStack_3f8,uVar6);
      if (iVar1 != 0) {
        return 9;
      }
      if (iVar3 != 0) {
        return iVar3;
      }
      memcpy(&uStack_3f8,auStack_218,0x1e0);
      iVar1 = 0;
    } while (iVar4 == 8);
    if (iVar4 == 7) {
      FUN_00012c70(0,uStack_3b8);
      restore_core_regs(&uStack_3f4);
    }
    return 9;
  }
LAB_00012c94:
                    /* WARNING: Subroutine does not return */
  abort();
}


// ===== FUN_00012cd8 @ 00012cd8 =====

int FUN_00012cd8(int param_1,int param_2,int param_3)

{
  int iVar1;
  int iVar2;
  int iVar3;
  code *pcVar4;
  undefined4 uVar5;
  uint uVar6;
  undefined4 local_3e8;
  undefined4 local_3e4;
  undefined4 uStack_3e0;
  undefined4 uStack_3dc;
  undefined4 uStack_3d8;
  undefined4 local_3d4;
  undefined4 uStack_3d0;
  undefined4 uStack_3cc;
  undefined4 uStack_3c8;
  undefined4 local_3c4;
  undefined4 uStack_3c0;
  undefined4 uStack_3bc;
  undefined4 uStack_3b8;
  undefined4 local_3b4;
  undefined4 uStack_3b0;
  undefined4 uStack_3ac;
  undefined4 local_3a8;
  undefined4 local_3a4;
  undefined1 auStack_208 [56];
  undefined4 local_1d0;
  
  pcVar4 = *(code **)(param_1 + 0xc);
  uVar5 = *(undefined4 *)(param_1 + 0x18);
  local_3e4 = *(undefined4 *)(param_2 + 4);
  uStack_3e0 = *(undefined4 *)(param_2 + 8);
  uStack_3dc = *(undefined4 *)(param_2 + 0xc);
  uStack_3d8 = *(undefined4 *)(param_2 + 0x10);
  iVar3 = 0;
  local_3d4 = *(undefined4 *)(param_2 + 0x14);
  uStack_3d0 = *(undefined4 *)(param_2 + 0x18);
  uStack_3cc = *(undefined4 *)(param_2 + 0x1c);
  uStack_3c8 = *(undefined4 *)(param_2 + 0x20);
  local_3c4 = *(undefined4 *)(param_2 + 0x24);
  uStack_3c0 = *(undefined4 *)(param_2 + 0x28);
  uStack_3bc = *(undefined4 *)(param_2 + 0x2c);
  uStack_3b8 = *(undefined4 *)(param_2 + 0x30);
  local_3b4 = *(undefined4 *)(param_2 + 0x34);
  uStack_3b0 = *(undefined4 *)(param_2 + 0x38);
  uStack_3ac = *(undefined4 *)(param_2 + 0x3c);
  local_3a8 = *(undefined4 *)(param_2 + 0x40);
  local_3e8 = 0;
  do {
    iVar1 = FUN_00012ae8(param_1,local_3a8);
    if (param_3 == 0) {
      uVar6 = 9;
    }
    else {
      uVar6 = 10;
    }
    if (iVar1 == 0) {
      *(undefined4 *)(param_1 + 0x14) = local_3a8;
      memcpy(auStack_208,&local_3e8,0x1e0);
      iVar3 = (**(code **)(param_1 + 0x10))(uVar6,param_1,auStack_208);
      local_3a4 = local_1d0;
    }
    else {
      uVar6 = uVar6 | 0x10;
      local_3a4 = uStack_3b0;
    }
    iVar2 = (*pcVar4)(1,uVar6,param_1,param_1,&local_3e8,uVar5);
    if (iVar2 != 0) {
      return 9;
    }
    if (iVar1 != 0) {
      return iVar1;
    }
    memcpy(&local_3e8,auStack_208,0x1e0);
    param_3 = 0;
  } while (iVar3 == 8);
  if (iVar3 == 7) {
    FUN_00012c70(0,local_3a8);
    restore_core_regs(&local_3e4);
  }
  return 9;
}


// ===== _Unwind_GetCFA @ 00012e00 =====

undefined4 _Unwind_GetCFA(int param_1)

{
  return *(undefined4 *)(param_1 + 0x44);
}


// ===== __gnu_Unwind_RaiseException @ 00012e08 =====

undefined4 __gnu_Unwind_RaiseException(int param_1,int param_2)

{
  int iVar1;
  undefined4 local_1f8;
  undefined4 local_1f4;
  undefined4 uStack_1f0;
  undefined4 uStack_1ec;
  undefined4 uStack_1e8;
  undefined4 local_1e4;
  undefined4 uStack_1e0;
  undefined4 uStack_1dc;
  undefined4 uStack_1d8;
  undefined4 local_1d4;
  undefined4 uStack_1d0;
  undefined4 uStack_1cc;
  undefined4 uStack_1c8;
  undefined4 local_1c4;
  undefined4 uStack_1c0;
  undefined4 uStack_1bc;
  undefined4 local_1b8;
  
  *(undefined4 *)(param_2 + 0x40) = *(undefined4 *)(param_2 + 0x3c);
  local_1f4 = *(undefined4 *)(param_2 + 4);
  uStack_1f0 = *(undefined4 *)(param_2 + 8);
  uStack_1ec = *(undefined4 *)(param_2 + 0xc);
  uStack_1e8 = *(undefined4 *)(param_2 + 0x10);
  local_1e4 = *(undefined4 *)(param_2 + 0x14);
  uStack_1e0 = *(undefined4 *)(param_2 + 0x18);
  uStack_1dc = *(undefined4 *)(param_2 + 0x1c);
  uStack_1d8 = *(undefined4 *)(param_2 + 0x20);
  local_1d4 = *(undefined4 *)(param_2 + 0x24);
  uStack_1d0 = *(undefined4 *)(param_2 + 0x28);
  uStack_1cc = *(undefined4 *)(param_2 + 0x2c);
  uStack_1c8 = *(undefined4 *)(param_2 + 0x30);
  local_1c4 = *(undefined4 *)(param_2 + 0x34);
  uStack_1c0 = *(undefined4 *)(param_2 + 0x38);
  uStack_1bc = *(undefined4 *)(param_2 + 0x3c);
  local_1b8 = *(undefined4 *)(param_2 + 0x40);
  local_1f8 = 0xffffffff;
  do {
    iVar1 = FUN_00012ae8(param_1,local_1b8);
    if (iVar1 != 0) {
      return 9;
    }
    iVar1 = (**(code **)(param_1 + 0x10))(0,param_1,&local_1f8);
  } while (iVar1 == 8);
  FUN_00012be8(&local_1f8);
  if (iVar1 == 6) {
    FUN_00012c74(param_1,param_2);
  }
  return 9;
}


// ===== __gnu_Unwind_ForcedUnwind @ 00012eac =====

void __gnu_Unwind_ForcedUnwind(int param_1,undefined4 param_2,undefined4 param_3,int param_4)

{
  undefined4 uVar1;
  
  *(undefined4 *)(param_1 + 0x18) = param_3;
  uVar1 = *(undefined4 *)(param_4 + 0x3c);
  *(undefined4 *)(param_1 + 0xc) = param_2;
  *(undefined4 *)(param_4 + 0x40) = uVar1;
  FUN_00012cd8(param_1,param_4,0);
  return;
}


// ===== __gnu_Unwind_Resume @ 00012ec8 =====

void __gnu_Unwind_Resume(int param_1,int param_2)

{
  int iVar1;
  
  iVar1 = *(int *)(param_1 + 0xc);
  *(undefined4 *)(param_2 + 0x40) = *(undefined4 *)(param_1 + 0x14);
  if (iVar1 == 0) {
    iVar1 = (**(code **)(param_1 + 0x10))(2,param_1,param_2);
    if (iVar1 != 7) {
      if (iVar1 != 8) goto LAB_00012f38;
      FUN_00012c74(param_1,param_2);
    }
    FUN_00012c70(0,*(undefined4 *)(param_2 + 0x40));
    restore_core_regs(param_2 + 4);
  }
  else {
    FUN_00012cd8(param_1,param_2,1);
  }
LAB_00012f38:
                    /* WARNING: Subroutine does not return */
  abort();
}


// ===== __gnu_Unwind_Resume_or_Rethrow @ 00012f3c =====

void __gnu_Unwind_Resume_or_Rethrow(int param_1,int param_2)

{
  if (*(int *)(param_1 + 0xc) == 0) {
    __gnu_Unwind_RaiseException();
    return;
  }
  *(undefined4 *)(param_2 + 0x40) = *(undefined4 *)(param_2 + 0x3c);
  FUN_00012cd8(param_1,param_2,0);
  return;
}


// ===== _Unwind_Complete @ 00012f5c =====

void _Unwind_Complete(void)

{
  return;
}


// ===== _Unwind_DeleteException @ 00012f60 =====

void _Unwind_DeleteException(int param_1)

{
  if (*(code **)(param_1 + 8) == (code *)0x0) {
    return;
  }
                    /* WARNING: Could not recover jumptable at 0x00012f74. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(param_1 + 8))(1,param_1);
  return;
}


// ===== _Unwind_VRS_Get @ 00012f78 =====

undefined4
_Unwind_VRS_Get(int param_1,undefined4 param_2,uint param_3,int param_4,undefined4 *param_5)

{
  bool bVar1;
  
  switch(param_2) {
  case 0:
    bVar1 = param_3 == 0xf;
    if (param_3 < 0x10) {
      bVar1 = param_4 == 0;
    }
    if (bVar1) {
      *param_5 = *(undefined4 *)(param_1 + param_3 * 4 + 4);
      return 0;
    }
    break;
  case 1:
    return 1;
  case 2:
    break;
  case 3:
    return 1;
  case 4:
    return 1;
  }
  return 2;
}


// ===== FUN_00012fd4 @ 00012fd4 =====

undefined4 FUN_00012fd4(undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4)

{
  undefined4 local_c;
  
  local_c = param_4;
  _Unwind_VRS_Get(param_1,0,param_2,0,&local_c,param_2,param_3);
  return local_c;
}


// ===== _Unwind_VRS_Set @ 00012ffc =====

undefined4
_Unwind_VRS_Set(int param_1,undefined4 param_2,uint param_3,int param_4,undefined4 *param_5)

{
  bool bVar1;
  
  switch(param_2) {
  case 0:
    bVar1 = param_3 == 0xf;
    if (param_3 < 0x10) {
      bVar1 = param_4 == 0;
    }
    if (bVar1) {
      *(undefined4 *)(param_1 + param_3 * 4 + 4) = *param_5;
      return 0;
    }
    break;
  case 1:
    return 1;
  case 2:
    break;
  case 3:
    return 1;
  case 4:
    return 1;
  }
  return 2;
}


// ===== FUN_00013058 @ 00013058 =====

void FUN_00013058(undefined4 param_1,undefined4 param_2,undefined4 param_3)

{
  undefined4 local_c;
  
  local_c = param_3;
  _Unwind_VRS_Set(param_1,0,param_2,0,&local_c,param_2,param_3);
  return;
}


// ===== __gnu_Unwind_Backtrace @ 00013084 =====

int __gnu_Unwind_Backtrace(code *param_1,undefined4 param_2,int param_3)

{
  int iVar1;
  undefined1 auStack_250 [16];
  code *local_240;
  undefined4 local_1f8;
  undefined4 local_1f4;
  undefined4 uStack_1f0;
  undefined4 uStack_1ec;
  undefined4 uStack_1e8;
  undefined4 local_1e4;
  undefined4 uStack_1e0;
  undefined4 uStack_1dc;
  undefined4 uStack_1d8;
  undefined4 local_1d4;
  undefined4 uStack_1d0;
  undefined4 uStack_1cc;
  undefined4 uStack_1c8;
  undefined4 local_1c4;
  undefined4 uStack_1c0;
  undefined4 uStack_1bc;
  undefined4 local_1b8;
  
  *(undefined4 *)(param_3 + 0x40) = *(undefined4 *)(param_3 + 0x3c);
  local_1f4 = *(undefined4 *)(param_3 + 4);
  uStack_1f0 = *(undefined4 *)(param_3 + 8);
  uStack_1ec = *(undefined4 *)(param_3 + 0xc);
  uStack_1e8 = *(undefined4 *)(param_3 + 0x10);
  local_1e4 = *(undefined4 *)(param_3 + 0x14);
  uStack_1e0 = *(undefined4 *)(param_3 + 0x18);
  uStack_1dc = *(undefined4 *)(param_3 + 0x1c);
  uStack_1d8 = *(undefined4 *)(param_3 + 0x20);
  local_1d4 = *(undefined4 *)(param_3 + 0x24);
  uStack_1d0 = *(undefined4 *)(param_3 + 0x28);
  uStack_1cc = *(undefined4 *)(param_3 + 0x2c);
  uStack_1c8 = *(undefined4 *)(param_3 + 0x30);
  local_1c4 = *(undefined4 *)(param_3 + 0x34);
  uStack_1c0 = *(undefined4 *)(param_3 + 0x38);
  uStack_1bc = *(undefined4 *)(param_3 + 0x3c);
  local_1b8 = *(undefined4 *)(param_3 + 0x40);
  local_1f8 = 0xffffffff;
  do {
    iVar1 = FUN_00012ae8(auStack_250,local_1b8);
    if (iVar1 != 0) {
LAB_000130e8:
      iVar1 = 9;
      break;
    }
    FUN_00013058(&local_1f8,0xc,auStack_250);
    iVar1 = (*param_1)(&local_1f8,param_2);
    if (iVar1 != 0) goto LAB_000130e8;
    iVar1 = (*local_240)(8,auStack_250,&local_1f8);
  } while ((iVar1 - 5U & 0xfffffffb) != 0);
  FUN_00012be8(&local_1f8);
  return iVar1;
}


// ===== __aeabi_unwind_cpp_pr0 @ 00013538 =====

/* WARNING: Removing unreachable block (ram,0x000131fc) */
/* WARNING: Removing unreachable block (ram,0x00013194) */
/* WARNING: Removing unreachable block (ram,0x0001319c) */
/* WARNING: Removing unreachable block (ram,0x000134a0) */
/* WARNING: Removing unreachable block (ram,0x00013200) */

undefined4 __aeabi_unwind_cpp_pr0(uint param_1,int *param_2,undefined4 param_3)

{
  ushort uVar1;
  bool bVar2;
  bool bVar3;
  uint uVar4;
  int *piVar5;
  undefined4 uVar6;
  int iVar7;
  uint uVar8;
  uint *puVar9;
  uint uVar10;
  int iVar11;
  uint uVar12;
  uint *puVar13;
  int *piStack_38;
  int iStack_34;
  uint *puStack_30;
  undefined1 uStack_2c;
  undefined1 uStack_2b;
  
  puStack_30 = (uint *)((int *)param_2[0x13] + 1);
  uVar10 = param_1 & 3;
  iStack_34 = *(int *)param_2[0x13] << 8;
  uStack_2b = 0;
  uStack_2c = 3;
  puVar13 = puStack_30;
  if (uVar10 == 2) {
    puVar13 = (uint *)param_2[0xe];
  }
  if ((param_2[0x14] & 1U) == 0) {
    bVar3 = false;
LAB_000131e0:
    do {
      while( true ) {
        if (*puVar13 == 0) goto LAB_00013498;
        uVar1 = *(ushort *)((int)puVar13 + 2);
        puVar9 = puVar13 + 1;
        uVar8 = *puVar13;
        uVar12 = (uVar1 & 0xfffffffe) + param_2[0x12];
        uVar4 = FUN_00012fd4(param_3,0xf);
        if (uVar4 < uVar12) {
          bVar2 = false;
        }
        else if (uVar4 < uVar12 + ((ushort)uVar8 & 0xfffffffe)) {
          bVar2 = true;
        }
        else {
          bVar2 = false;
        }
        uVar8 = (ushort)uVar8 & 1 | (uVar1 & 1) << 1;
        if (uVar8 != 1) break;
        if (uVar10 == 0) {
          if (bVar2) {
            uVar8 = *puVar9;
            if (puVar13[2] == 0xfffffffe) {
              return 9;
            }
            piStack_38 = param_2 + 0x16;
            iVar7 = 1;
            if (puVar13[2] == 0xffffffff) {
LAB_00013308:
              iVar11 = FUN_00012fd4(param_3,0xd);
              piVar5 = param_2;
              if (iVar7 != 2) {
                piVar5 = piStack_38;
              }
              param_2[8] = iVar11;
              if (iVar7 == 2) {
                piVar5 = piVar5 + 0xb;
                *piVar5 = (int)piStack_38;
              }
LAB_00013520:
              param_2[9] = (int)piVar5;
              param_2[10] = (int)puVar9;
              return 6;
            }
            uVar6 = FUN_00012c54(puVar13 + 2);
            iVar7 = __cxa_type_match(param_2,uVar6,uVar8 >> 0x1f);
            if (iVar7 != 0) goto LAB_00013308;
          }
        }
        else {
          iVar11 = param_2[8];
          iVar7 = FUN_00012fd4(param_3,0xd);
          if ((iVar11 == iVar7) && (puVar9 == (uint *)param_2[10])) {
            uVar6 = FUN_000129dc(puVar9);
            FUN_00013058(param_3,0xf,uVar6);
LAB_00013468:
            uVar6 = 0;
            piVar5 = param_2;
            goto LAB_000134f8;
          }
        }
        puVar13 = puVar13 + 3;
      }
      if (uVar8 != 0) {
        if (uVar8 != 2) {
          return 9;
        }
        uVar8 = *puVar9 & 0x7fffffff;
        if (uVar10 == 0) {
          if (bVar2) {
            uVar4 = ((param_1 ^ 8) << 0x1c) >> 0x1f;
            if (uVar8 == 0) {
              uVar4 = 1;
            }
            if (uVar4 != 0) {
              uVar4 = 0;
              do {
                if (uVar4 == uVar8) {
                  iVar7 = FUN_00012fd4(param_3,0xd);
                  param_2[8] = iVar7;
                  piVar5 = piStack_38;
                  goto LAB_00013520;
                }
                uVar4 = uVar4 + 1;
                piStack_38 = param_2 + 0x16;
                uVar6 = FUN_00012c54(puVar9 + uVar4);
                iVar7 = __cxa_type_match(param_2,uVar6,0,&piStack_38);
              } while (iVar7 == 0);
            }
          }
        }
        else {
          iVar11 = param_2[8];
          iVar7 = FUN_00012fd4(param_3,0xd);
          if ((iVar11 == iVar7) && (puVar9 == (uint *)param_2[10])) {
            param_2[10] = uVar8;
            param_2[0xc] = 4;
            param_2[0xb] = 0;
            param_2[0xd] = (int)(puVar13 + 2);
            if ((int)*puVar9 < 0) {
              uVar6 = FUN_000129dc(puVar9 + uVar8 + 1);
              FUN_00013058(param_3,0xf,uVar6);
              goto LAB_00013468;
            }
            bVar3 = true;
          }
        }
        if ((int)*puVar9 < 0) {
          puVar9 = puVar13 + 2;
        }
        puVar13 = puVar9 + uVar8 + 1;
        goto LAB_000131e0;
      }
      if (uVar10 == 0) {
        bVar2 = false;
      }
      puVar13 = puVar13 + 2;
    } while (!bVar2);
    piVar5 = (int *)FUN_000129dc(puVar9);
    param_2[0xe] = (int)puVar13;
    iVar7 = __cxa_begin_cleanup(param_2);
    if (iVar7 == 0) {
      return 9;
    }
    uVar6 = 0xf;
  }
  else {
    bVar3 = false;
LAB_00013498:
    iVar7 = __gnu_unwind_execute(param_3,&iStack_34);
    if (iVar7 != 0) {
      return 9;
    }
    if (!bVar3) {
      return 8;
    }
    uVar6 = FUN_00012fd4(param_3,0xf);
    FUN_00013058(param_3,0xe,uVar6);
    uVar6 = 0xf;
    piVar5 = *(int **)(DAT_00013534 + 0x134fc);
  }
LAB_000134f8:
  FUN_00013058(param_3,uVar6,piVar5);
  return 7;
}


// ===== __aeabi_unwind_cpp_pr1 @ 00013540 =====

/* WARNING: Removing unreachable block (ram,0x000131fc) */
/* WARNING: Removing unreachable block (ram,0x0001317c) */
/* WARNING: Removing unreachable block (ram,0x000134a0) */
/* WARNING: Removing unreachable block (ram,0x00013200) */

undefined4 __aeabi_unwind_cpp_pr1(uint param_1,int *param_2,undefined4 param_3)

{
  ushort uVar1;
  bool bVar2;
  bool bVar3;
  uint uVar4;
  int *piVar5;
  undefined4 uVar6;
  int iVar7;
  uint uVar8;
  uint *puVar9;
  uint uVar10;
  int iVar11;
  uint uVar12;
  uint *puVar13;
  int *piStack_38;
  int iStack_34;
  uint *puStack_30;
  undefined1 uStack_2c;
  undefined1 uStack_2b;
  
  puStack_30 = (uint *)param_2[0x13] + 1;
  uVar10 = param_1 & 3;
  uVar8 = *(uint *)param_2[0x13];
  uStack_2b = (undefined1)(uVar8 >> 0x10);
  iStack_34 = uVar8 << 0x10;
  uStack_2c = 2;
  puVar13 = puStack_30 + (uVar8 >> 0x10 & 0xff);
  if (uVar10 == 2) {
    puVar13 = (uint *)param_2[0xe];
  }
  if ((param_2[0x14] & 1U) == 0) {
    bVar3 = false;
LAB_000131e0:
    do {
      while( true ) {
        if (*puVar13 == 0) goto LAB_00013498;
        uVar1 = *(ushort *)((int)puVar13 + 2);
        puVar9 = puVar13 + 1;
        uVar8 = *puVar13;
        uVar12 = (uVar1 & 0xfffffffe) + param_2[0x12];
        uVar4 = FUN_00012fd4(param_3,0xf);
        if (uVar4 < uVar12) {
          bVar2 = false;
        }
        else if (uVar4 < uVar12 + ((ushort)uVar8 & 0xfffffffe)) {
          bVar2 = true;
        }
        else {
          bVar2 = false;
        }
        uVar8 = (ushort)uVar8 & 1 | (uVar1 & 1) << 1;
        if (uVar8 != 1) break;
        if (uVar10 == 0) {
          if (bVar2) {
            uVar8 = *puVar9;
            if (puVar13[2] == 0xfffffffe) {
              return 9;
            }
            piStack_38 = param_2 + 0x16;
            iVar7 = 1;
            if (puVar13[2] == 0xffffffff) {
LAB_00013308:
              iVar11 = FUN_00012fd4(param_3,0xd);
              piVar5 = param_2;
              if (iVar7 != 2) {
                piVar5 = piStack_38;
              }
              param_2[8] = iVar11;
              if (iVar7 == 2) {
                piVar5 = piVar5 + 0xb;
                *piVar5 = (int)piStack_38;
              }
LAB_00013520:
              param_2[9] = (int)piVar5;
              param_2[10] = (int)puVar9;
              return 6;
            }
            uVar6 = FUN_00012c54(puVar13 + 2);
            iVar7 = __cxa_type_match(param_2,uVar6,uVar8 >> 0x1f);
            if (iVar7 != 0) goto LAB_00013308;
          }
        }
        else {
          iVar11 = param_2[8];
          iVar7 = FUN_00012fd4(param_3,0xd);
          if ((iVar11 == iVar7) && (puVar9 == (uint *)param_2[10])) {
            uVar6 = FUN_000129dc(puVar9);
            FUN_00013058(param_3,0xf,uVar6);
LAB_00013468:
            uVar6 = 0;
            piVar5 = param_2;
            goto LAB_000134f8;
          }
        }
        puVar13 = puVar13 + 3;
      }
      if (uVar8 != 0) {
        if (uVar8 != 2) {
          return 9;
        }
        uVar8 = *puVar9 & 0x7fffffff;
        if (uVar10 == 0) {
          if (bVar2) {
            uVar4 = ((param_1 ^ 8) << 0x1c) >> 0x1f;
            if (uVar8 == 0) {
              uVar4 = 1;
            }
            if (uVar4 != 0) {
              uVar4 = 0;
              do {
                if (uVar4 == uVar8) {
                  iVar7 = FUN_00012fd4(param_3,0xd);
                  param_2[8] = iVar7;
                  piVar5 = piStack_38;
                  goto LAB_00013520;
                }
                uVar4 = uVar4 + 1;
                piStack_38 = param_2 + 0x16;
                uVar6 = FUN_00012c54(puVar9 + uVar4);
                iVar7 = __cxa_type_match(param_2,uVar6,0,&piStack_38);
              } while (iVar7 == 0);
            }
          }
        }
        else {
          iVar11 = param_2[8];
          iVar7 = FUN_00012fd4(param_3,0xd);
          if ((iVar11 == iVar7) && (puVar9 == (uint *)param_2[10])) {
            param_2[10] = uVar8;
            param_2[0xc] = 4;
            param_2[0xb] = 0;
            param_2[0xd] = (int)(puVar13 + 2);
            if ((int)*puVar9 < 0) {
              uVar6 = FUN_000129dc(puVar9 + uVar8 + 1);
              FUN_00013058(param_3,0xf,uVar6);
              goto LAB_00013468;
            }
            bVar3 = true;
          }
        }
        if ((int)*puVar9 < 0) {
          puVar9 = puVar13 + 2;
        }
        puVar13 = puVar9 + uVar8 + 1;
        goto LAB_000131e0;
      }
      if (uVar10 == 0) {
        bVar2 = false;
      }
      puVar13 = puVar13 + 2;
    } while (!bVar2);
    piVar5 = (int *)FUN_000129dc(puVar9);
    param_2[0xe] = (int)puVar13;
    iVar7 = __cxa_begin_cleanup(param_2);
    if (iVar7 == 0) {
      return 9;
    }
    uVar6 = 0xf;
  }
  else {
    bVar3 = false;
LAB_00013498:
    iVar7 = __gnu_unwind_execute(param_3,&iStack_34);
    if (iVar7 != 0) {
      return 9;
    }
    if (!bVar3) {
      return 8;
    }
    uVar6 = FUN_00012fd4(param_3,0xf);
    FUN_00013058(param_3,0xe,uVar6);
    uVar6 = 0xf;
    piVar5 = *(int **)(DAT_00013534 + 0x134fc);
  }
LAB_000134f8:
  FUN_00013058(param_3,uVar6,piVar5);
  return 7;
}


// ===== __aeabi_unwind_cpp_pr2 @ 00013548 =====

/* WARNING: Removing unreachable block (ram,0x00013204) */
/* WARNING: Removing unreachable block (ram,0x0001317c) */
/* WARNING: Removing unreachable block (ram,0x000134a0) */
/* WARNING: Removing unreachable block (ram,0x00013208) */
/* WARNING: Removing unreachable block (ram,0x0001320c) */

undefined4 __aeabi_unwind_cpp_pr2(uint param_1,int *param_2,undefined4 param_3)

{
  bool bVar1;
  bool bVar2;
  uint uVar3;
  int *piVar4;
  undefined4 uVar5;
  int iVar6;
  uint uVar7;
  uint *puVar8;
  uint uVar9;
  uint uVar10;
  int iVar11;
  uint uVar12;
  uint *puVar13;
  int *local_38;
  int local_34;
  uint *local_30;
  undefined1 local_2c;
  undefined1 local_2b;
  
  local_30 = (uint *)param_2[0x13] + 1;
  uVar9 = param_1 & 3;
  uVar7 = *(uint *)param_2[0x13];
  local_2b = (undefined1)(uVar7 >> 0x10);
  local_34 = uVar7 << 0x10;
  local_2c = 2;
  puVar13 = local_30 + (uVar7 >> 0x10 & 0xff);
  if (uVar9 == 2) {
    puVar13 = (uint *)param_2[0xe];
  }
  if ((param_2[0x14] & 1U) == 0) {
    bVar2 = false;
LAB_000131e0:
    do {
      while( true ) {
        uVar7 = *puVar13;
        if (uVar7 == 0) goto LAB_00013498;
        uVar10 = puVar13[1];
        puVar8 = puVar13 + 2;
        uVar12 = (uVar10 & 0xfffffffe) + param_2[0x12];
        uVar3 = FUN_00012fd4(param_3,0xf);
        if (uVar3 < uVar12) {
          bVar1 = false;
        }
        else if (uVar3 < uVar12 + (uVar7 & 0xfffffffe)) {
          bVar1 = true;
        }
        else {
          bVar1 = false;
        }
        uVar7 = uVar7 & 1 | (uVar10 & 1) << 1;
        if (uVar7 != 1) break;
        if (uVar9 == 0) {
          if (bVar1) {
            uVar7 = *puVar8;
            if (puVar13[3] == 0xfffffffe) {
              return 9;
            }
            local_38 = param_2 + 0x16;
            iVar6 = 1;
            if (puVar13[3] == 0xffffffff) {
LAB_00013308:
              iVar11 = FUN_00012fd4(param_3,0xd);
              piVar4 = param_2;
              if (iVar6 != 2) {
                piVar4 = local_38;
              }
              param_2[8] = iVar11;
              if (iVar6 == 2) {
                piVar4 = piVar4 + 0xb;
                *piVar4 = (int)local_38;
              }
LAB_00013520:
              param_2[9] = (int)piVar4;
              param_2[10] = (int)puVar8;
              return 6;
            }
            uVar5 = FUN_00012c54(puVar13 + 3);
            iVar6 = __cxa_type_match(param_2,uVar5,uVar7 >> 0x1f);
            if (iVar6 != 0) goto LAB_00013308;
          }
        }
        else {
          iVar11 = param_2[8];
          iVar6 = FUN_00012fd4(param_3,0xd);
          if ((iVar11 == iVar6) && (puVar8 == (uint *)param_2[10])) {
            uVar5 = FUN_000129dc(puVar8);
            FUN_00013058(param_3,0xf,uVar5);
LAB_00013468:
            uVar5 = 0;
            piVar4 = param_2;
            goto LAB_000134f8;
          }
        }
        puVar13 = puVar13 + 4;
      }
      if (uVar7 != 0) {
        if (uVar7 != 2) {
          return 9;
        }
        uVar7 = *puVar8 & 0x7fffffff;
        if (uVar9 == 0) {
          if (bVar1) {
            uVar3 = ((param_1 ^ 8) << 0x1c) >> 0x1f;
            if (uVar7 == 0) {
              uVar3 = 1;
            }
            if (uVar3 != 0) {
              uVar3 = 0;
              do {
                if (uVar3 == uVar7) {
                  iVar6 = FUN_00012fd4(param_3,0xd);
                  param_2[8] = iVar6;
                  piVar4 = local_38;
                  goto LAB_00013520;
                }
                uVar3 = uVar3 + 1;
                local_38 = param_2 + 0x16;
                uVar5 = FUN_00012c54(puVar8 + uVar3);
                iVar6 = __cxa_type_match(param_2,uVar5,0,&local_38);
              } while (iVar6 == 0);
            }
          }
        }
        else {
          iVar11 = param_2[8];
          iVar6 = FUN_00012fd4(param_3,0xd);
          if ((iVar11 == iVar6) && (puVar8 == (uint *)param_2[10])) {
            param_2[10] = uVar7;
            param_2[0xc] = 4;
            param_2[0xb] = 0;
            param_2[0xd] = (int)(puVar13 + 3);
            if ((int)*puVar8 < 0) {
              uVar5 = FUN_000129dc(puVar8 + uVar7 + 1);
              FUN_00013058(param_3,0xf,uVar5);
              goto LAB_00013468;
            }
            bVar2 = true;
          }
        }
        if ((int)*puVar8 < 0) {
          puVar8 = puVar13 + 3;
        }
        puVar13 = puVar8 + uVar7 + 1;
        goto LAB_000131e0;
      }
      if (uVar9 == 0) {
        bVar1 = false;
      }
      puVar13 = puVar13 + 3;
    } while (!bVar1);
    piVar4 = (int *)FUN_000129dc(puVar8);
    param_2[0xe] = (int)puVar13;
    iVar6 = __cxa_begin_cleanup(param_2);
    if (iVar6 == 0) {
      return 9;
    }
    uVar5 = 0xf;
  }
  else {
    bVar2 = false;
LAB_00013498:
    iVar6 = __gnu_unwind_execute(param_3,&local_34);
    if (iVar6 != 0) {
      return 9;
    }
    if (!bVar2) {
      return 8;
    }
    uVar5 = FUN_00012fd4(param_3,0xf);
    FUN_00013058(param_3,0xe,uVar5);
    uVar5 = 0xf;
    piVar4 = *(int **)(DAT_00013534 + 0x134fc);
  }
LAB_000134f8:
  FUN_00013058(param_3,uVar5,piVar4);
  return 7;
}


// ===== _Unwind_VRS_Pop @ 00013550 =====

/* WARNING: Type propagation algorithm not settling */

undefined4 _Unwind_VRS_Pop(uint *param_1,undefined4 param_2,uint param_3,uint param_4)

{
  undefined4 uVar1;
  uint *puVar2;
  uint uVar3;
  undefined4 *puVar4;
  int iVar5;
  uint uVar6;
  undefined4 *puVar7;
  uint uVar8;
  uint uVar9;
  undefined4 *puVar10;
  uint uVar11;
  bool bVar12;
  undefined4 auStack_1ac [33];
  undefined1 auStack_128 [124];
  undefined4 auStack_ac [36];
  
  switch(param_2) {
  case 0:
    if (param_4 != 0) {
      return 2;
    }
    iVar5 = 1;
    puVar2 = (uint *)param_1[0xe];
    do {
      if ((param_3 & 0xffff & 1 << (iVar5 - 1U & 0xff)) != 0) {
        uVar6 = *puVar2;
        puVar2 = puVar2 + 1;
        param_1[iVar5] = uVar6;
      }
      iVar5 = iVar5 + 1;
    } while (iVar5 != 0x11);
    if ((param_3 & 0x2000) != 0) {
      return 0;
    }
    param_1[0xe] = (uint)puVar2;
    return 0;
  case 1:
    if ((param_4 & 0xfffffffb) != 1) {
      return 2;
    }
    uVar6 = param_3 >> 0x10;
    param_3 = param_3 & 0xffff;
    uVar8 = param_3 + uVar6;
    if (param_4 == 1) {
      if (0x10 < uVar8) {
        return 2;
      }
      if (0xf < uVar6) {
        return 2;
      }
      uVar9 = 0;
      uVar8 = 1;
    }
    else {
      if (0x20 < uVar8) {
        return 2;
      }
      uVar9 = param_3;
      if (uVar6 < 0x10) {
        if (uVar8 < 0x11) {
          uVar9 = 0;
          uVar8 = uVar9;
          goto LAB_0001361c;
        }
        uVar9 = uVar8 - 0x10;
      }
      uVar8 = 0;
    }
LAB_0001361c:
    uVar11 = uVar9;
    if (uVar9 != 0) {
      uVar11 = 1;
    }
    if (param_4 != 5 && uVar9 != 0) {
      return 2;
    }
    if ((uVar6 < 0x10) && (uVar3 = *param_1, (uVar3 & 1) != 0)) {
      *param_1 = uVar3 & 0xfffffffe;
      if (param_4 != 5) {
        *param_1 = uVar3 & 0xfffffffc;
        __gnu_Unwind_Save_VFP(param_1 + 0x12);
        goto LAB_00013684;
      }
      *param_1 = uVar3 & 0xfffffffe | 2;
      __gnu_Unwind_Save_VFP_D();
      if (uVar11 != 0) goto LAB_0001368c;
LAB_0001366c:
      __gnu_Unwind_Save_VFP_D(auStack_ac + 1);
LAB_000136b8:
      if (uVar11 == 0) goto LAB_000136cc;
      __gnu_Unwind_Save_VFP_D_16_to_31(auStack_128);
    }
    else {
LAB_00013684:
      if (uVar11 == 0) {
        if (uVar8 != 0) {
          __gnu_Unwind_Save_VFP(auStack_ac + 1);
          goto LAB_000136cc;
        }
        if (0xf < uVar6) goto LAB_000136cc;
        goto LAB_0001366c;
      }
LAB_0001368c:
      if ((*param_1 & 4) != 0) {
        *param_1 = *param_1 & 0xfffffffb;
        __gnu_Unwind_Save_VFP_D_16_to_31(param_1 + 0x34);
      }
      if (uVar8 == 0) {
        if (uVar6 < 0x10) goto LAB_0001366c;
        goto LAB_000136b8;
      }
      __gnu_Unwind_Save_VFP(auStack_ac + 1);
    }
    param_3 = 0x10 - uVar6;
LAB_000136cc:
    puVar4 = (undefined4 *)param_1[0xe];
    if (0 < (int)param_3) {
      for (iVar5 = 0; iVar5 != param_3 * 2; iVar5 = iVar5 + 1) {
        auStack_ac[uVar6 * 2 + iVar5 + 1U] = puVar4[iVar5];
      }
      puVar4 = puVar4 + iVar5;
    }
    if (uVar11 != 0) {
      puVar10 = puVar4 + uVar9 * 2;
      uVar9 = uVar6;
      if (uVar6 < 0x10) {
        uVar9 = 0x10;
      }
      puVar7 = auStack_1ac + uVar9 * 2;
      for (; puVar4 != puVar10; puVar4 = puVar4 + 1) {
        puVar7 = puVar7 + 1;
        *puVar7 = *puVar4;
      }
    }
    if (uVar8 != 0) {
      puVar4 = puVar4 + 1;
    }
    param_1[0xe] = (uint)puVar4;
    if (uVar8 == 0) {
      if (uVar6 < 0x10) {
        __gnu_Unwind_Restore_VFP_D(auStack_ac + 1);
      }
      if (uVar11 != 0) {
        __gnu_Unwind_Restore_VFP_D_16_to_31(auStack_128);
      }
    }
    else {
      __gnu_Unwind_Restore_VFP(auStack_ac + 1);
    }
    return 0;
  case 2:
    break;
  case 3:
    if (param_4 == 3) {
      if ((param_3 & 0xffff) + (param_3 >> 0x10) < 0x11) {
        if ((*param_1 & 8) != 0) {
          *param_1 = *param_1 & 0xfffffff7;
          __gnu_Unwind_Save_WMMXD(param_1 + 0x54);
        }
        puVar7 = auStack_ac + (param_3 >> 0x10) * 2;
        __gnu_Unwind_Save_WMMXD(auStack_ac + 1);
        puVar4 = (undefined4 *)param_1[0xe];
        puVar10 = puVar4 + (param_3 & 0xffff) * 2;
        for (; puVar4 != puVar10; puVar4 = puVar4 + 1) {
          puVar7 = puVar7 + 1;
          *puVar7 = *puVar4;
        }
        param_1[0xe] = (uint)puVar4;
        __gnu_Unwind_Restore_WMMXD(auStack_ac + 1);
        return 0;
      }
    }
    break;
  case 4:
    bVar12 = param_3 == 0x10;
    if (param_3 < 0x11) {
      bVar12 = param_4 == 0;
    }
    if (bVar12) {
      if ((*param_1 & 0x10) != 0) {
        *param_1 = *param_1 & 0xffffffef;
        __gnu_Unwind_Save_WMMXC(param_1 + 0x74);
      }
      puVar10 = auStack_ac + 1;
      __gnu_Unwind_Save_WMMXC(puVar10);
      puVar4 = (undefined4 *)param_1[0xe];
      uVar6 = 0;
      do {
        if ((param_3 & 1 << (uVar6 & 0xff)) != 0) {
          uVar1 = *puVar4;
          puVar4 = puVar4 + 1;
          puVar10[uVar6] = uVar1;
        }
        uVar6 = uVar6 + 1;
      } while (uVar6 != 4);
      param_1[0xe] = (uint)puVar4;
      __gnu_Unwind_Restore_WMMXC(puVar10);
      return 0;
    }
  }
  return 2;
}


// ===== restore_core_regs @ 000138b0 =====

undefined8 restore_core_regs(undefined8 *param_1)

{
  return *param_1;
}


// ===== __gnu_Unwind_Restore_VFP @ 000138c4 =====

undefined8 __gnu_Unwind_Restore_VFP(undefined8 *param_1)

{
  return *param_1;
}


// ===== __gnu_Unwind_Save_VFP @ 000138cc =====

void __gnu_Unwind_Save_VFP(undefined8 *param_1)

{
  undefined8 in_d0;
  undefined8 in_d1;
  undefined8 in_d2;
  undefined8 in_d3;
  undefined8 in_d4;
  undefined8 in_d5;
  undefined8 in_d6;
  undefined8 in_d7;
  undefined8 unaff_d8;
  undefined8 unaff_d9;
  undefined8 unaff_d10;
  undefined8 unaff_d11;
  undefined8 unaff_d12;
  undefined8 unaff_d13;
  undefined8 unaff_d14;
  undefined8 unaff_d15;
  
  *param_1 = in_d0;
  param_1[1] = in_d1;
  param_1[2] = in_d2;
  param_1[3] = in_d3;
  param_1[4] = in_d4;
  param_1[5] = in_d5;
  param_1[6] = in_d6;
  param_1[7] = in_d7;
  param_1[8] = unaff_d8;
  param_1[9] = unaff_d9;
  param_1[10] = unaff_d10;
  param_1[0xb] = unaff_d11;
  param_1[0xc] = unaff_d12;
  param_1[0xd] = unaff_d13;
  param_1[0xe] = unaff_d14;
  param_1[0xf] = unaff_d15;
  return;
}


// ===== __gnu_Unwind_Restore_VFP_D @ 000138d4 =====

undefined8 __gnu_Unwind_Restore_VFP_D(undefined8 *param_1)

{
  return *param_1;
}


// ===== __gnu_Unwind_Save_VFP_D @ 000138dc =====

void __gnu_Unwind_Save_VFP_D(undefined8 *param_1)

{
  undefined8 in_d0;
  undefined8 in_d1;
  undefined8 in_d2;
  undefined8 in_d3;
  undefined8 in_d4;
  undefined8 in_d5;
  undefined8 in_d6;
  undefined8 in_d7;
  undefined8 unaff_d8;
  undefined8 unaff_d9;
  undefined8 unaff_d10;
  undefined8 unaff_d11;
  undefined8 unaff_d12;
  undefined8 unaff_d13;
  undefined8 unaff_d14;
  undefined8 unaff_d15;
  
  *param_1 = in_d0;
  param_1[1] = in_d1;
  param_1[2] = in_d2;
  param_1[3] = in_d3;
  param_1[4] = in_d4;
  param_1[5] = in_d5;
  param_1[6] = in_d6;
  param_1[7] = in_d7;
  param_1[8] = unaff_d8;
  param_1[9] = unaff_d9;
  param_1[10] = unaff_d10;
  param_1[0xb] = unaff_d11;
  param_1[0xc] = unaff_d12;
  param_1[0xd] = unaff_d13;
  param_1[0xe] = unaff_d14;
  param_1[0xf] = unaff_d15;
  return;
}


// ===== __gnu_Unwind_Restore_VFP_D_16_to_31 @ 000138e4 =====

void __gnu_Unwind_Restore_VFP_D_16_to_31(void)

{
  return;
}


// ===== __gnu_Unwind_Save_VFP_D_16_to_31 @ 000138ec =====

void __gnu_Unwind_Save_VFP_D_16_to_31(undefined8 *param_1)

{
  undefined8 in_d16;
  undefined8 in_d17;
  undefined8 in_d18;
  undefined8 in_d19;
  undefined8 in_d20;
  undefined8 in_d21;
  undefined8 in_d22;
  undefined8 in_d23;
  undefined8 in_d24;
  undefined8 in_d25;
  undefined8 in_d26;
  undefined8 in_d27;
  undefined8 in_d28;
  undefined8 in_d29;
  undefined8 in_d30;
  undefined8 in_d31;
  
  *param_1 = in_d16;
  param_1[1] = in_d17;
  param_1[2] = in_d18;
  param_1[3] = in_d19;
  param_1[4] = in_d20;
  param_1[5] = in_d21;
  param_1[6] = in_d22;
  param_1[7] = in_d23;
  param_1[8] = in_d24;
  param_1[9] = in_d25;
  param_1[10] = in_d26;
  param_1[0xb] = in_d27;
  param_1[0xc] = in_d28;
  param_1[0xd] = in_d29;
  param_1[0xe] = in_d30;
  param_1[0xf] = in_d31;
  return;
}


// ===== __gnu_Unwind_Restore_WMMXD @ 000138f4 =====

int __gnu_Unwind_Restore_WMMXD(int param_1)

{
  undefined4 in_cr0;
  undefined4 in_cr1;
  undefined4 in_cr2;
  undefined4 in_cr3;
  undefined4 in_cr4;
  undefined4 in_cr5;
  undefined4 in_cr6;
  undefined4 in_cr7;
  undefined4 in_cr8;
  undefined4 in_cr9;
  undefined4 in_cr10;
  undefined4 in_cr11;
  undefined4 in_cr12;
  undefined4 in_cr13;
  undefined4 in_cr14;
  undefined4 in_cr15;
  
  coprocessor_loadlong(1,in_cr0,param_1);
  coprocessor_loadlong(1,in_cr1,param_1 + 8);
  coprocessor_loadlong(1,in_cr2,param_1 + 0x10);
  coprocessor_loadlong(1,in_cr3,param_1 + 0x18);
  coprocessor_loadlong(1,in_cr4,param_1 + 0x20);
  coprocessor_loadlong(1,in_cr5,param_1 + 0x28);
  coprocessor_loadlong(1,in_cr6,param_1 + 0x30);
  coprocessor_loadlong(1,in_cr7,param_1 + 0x38);
  coprocessor_loadlong(1,in_cr8,param_1 + 0x40);
  coprocessor_loadlong(1,in_cr9,param_1 + 0x48);
  coprocessor_loadlong(1,in_cr10,param_1 + 0x50);
  coprocessor_loadlong(1,in_cr11,param_1 + 0x58);
  coprocessor_loadlong(1,in_cr12,param_1 + 0x60);
  coprocessor_loadlong(1,in_cr13,param_1 + 0x68);
  coprocessor_loadlong(1,in_cr14,param_1 + 0x70);
  coprocessor_loadlong(1,in_cr15,param_1 + 0x78);
  return param_1 + 0x80;
}


// ===== __gnu_Unwind_Save_WMMXD @ 00013938 =====

int __gnu_Unwind_Save_WMMXD(int param_1)

{
  undefined4 in_cr0;
  undefined4 in_cr1;
  undefined4 in_cr2;
  undefined4 in_cr3;
  undefined4 in_cr4;
  undefined4 in_cr5;
  undefined4 in_cr6;
  undefined4 in_cr7;
  undefined4 in_cr8;
  undefined4 in_cr9;
  undefined4 in_cr10;
  undefined4 in_cr11;
  undefined4 in_cr12;
  undefined4 in_cr13;
  undefined4 in_cr14;
  undefined4 in_cr15;
  
  coprocessor_storelong(1,in_cr0,param_1);
  coprocessor_storelong(1,in_cr1,param_1 + 8);
  coprocessor_storelong(1,in_cr2,param_1 + 0x10);
  coprocessor_storelong(1,in_cr3,param_1 + 0x18);
  coprocessor_storelong(1,in_cr4,param_1 + 0x20);
  coprocessor_storelong(1,in_cr5,param_1 + 0x28);
  coprocessor_storelong(1,in_cr6,param_1 + 0x30);
  coprocessor_storelong(1,in_cr7,param_1 + 0x38);
  coprocessor_storelong(1,in_cr8,param_1 + 0x40);
  coprocessor_storelong(1,in_cr9,param_1 + 0x48);
  coprocessor_storelong(1,in_cr10,param_1 + 0x50);
  coprocessor_storelong(1,in_cr11,param_1 + 0x58);
  coprocessor_storelong(1,in_cr12,param_1 + 0x60);
  coprocessor_storelong(1,in_cr13,param_1 + 0x68);
  coprocessor_storelong(1,in_cr14,param_1 + 0x70);
  coprocessor_storelong(1,in_cr15,param_1 + 0x78);
  return param_1 + 0x80;
}


// ===== __gnu_Unwind_Restore_WMMXC @ 0001397c =====

int __gnu_Unwind_Restore_WMMXC(int param_1)

{
  undefined4 in_cr8;
  undefined4 in_cr9;
  undefined4 in_cr10;
  undefined4 in_cr11;
  
  coprocessor_load2(1,in_cr8,param_1);
  coprocessor_load2(1,in_cr9,param_1 + 4);
  coprocessor_load2(1,in_cr10,param_1 + 8);
  coprocessor_load2(1,in_cr11,param_1 + 0xc);
  return param_1 + 0x10;
}


// ===== __gnu_Unwind_Save_WMMXC @ 00013990 =====

int __gnu_Unwind_Save_WMMXC(int param_1)

{
  undefined4 in_cr8;
  undefined4 in_cr9;
  undefined4 in_cr10;
  undefined4 in_cr11;
  
  coprocessor_store2(1,in_cr8,param_1);
  coprocessor_store2(1,in_cr9,param_1 + 4);
  coprocessor_store2(1,in_cr10,param_1 + 8);
  coprocessor_store2(1,in_cr11,param_1 + 0xc);
  return param_1 + 0x10;
}


// ===== _Unwind_RaiseException @ 000139a4 =====

void _Unwind_RaiseException
               (undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4)

{
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined4 uStack_38;
  undefined4 uStack_34;
  
  uStack_44 = 0;
  uStack_40 = param_1;
  uStack_3c = param_2;
  uStack_38 = param_3;
  uStack_34 = param_4;
  __gnu_Unwind_RaiseException(param_1,&uStack_44,param_3,0,param_3);
  return;
}


// ===== _Unwind_Resume @ 000139c8 =====

void _Unwind_Resume(undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4)

{
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined4 uStack_38;
  undefined4 uStack_34;
  
  uStack_44 = 0;
  uStack_40 = param_1;
  uStack_3c = param_2;
  uStack_38 = param_3;
  uStack_34 = param_4;
  __gnu_Unwind_Resume(param_1,&uStack_44,param_3,0,param_3);
  return;
}


// ===== _Unwind_Resume_or_Rethrow @ 000139ec =====

void _Unwind_Resume_or_Rethrow
               (undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4)

{
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined4 uStack_38;
  undefined4 uStack_34;
  
  uStack_44 = 0;
  uStack_40 = param_1;
  uStack_3c = param_2;
  uStack_38 = param_3;
  uStack_34 = param_4;
  __gnu_Unwind_Resume_or_Rethrow(param_1,&uStack_44,param_3,0,param_3);
  return;
}


// ===== _Unwind_ForcedUnwind @ 00013a10 =====

void _Unwind_ForcedUnwind(void)

{
  __gnu_Unwind_ForcedUnwind();
  return;
}


// ===== _Unwind_Backtrace @ 00013a34 =====

void _Unwind_Backtrace(undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4)

{
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined4 uStack_38;
  undefined4 uStack_34;
  
  uStack_44 = 0;
  uStack_40 = param_1;
  uStack_3c = param_2;
  uStack_38 = param_3;
  uStack_34 = param_4;
  __gnu_Unwind_Backtrace(param_1,param_2,&uStack_44,0,param_3);
  return;
}


// ===== FUN_00013a58 @ 00013a58 =====

uint FUN_00013a58(uint *param_1)

{
  char cVar1;
  uint *puVar2;
  uint uVar3;
  
  if ((char)param_1[2] == '\0') {
    if (*(char *)((int)param_1 + 9) == '\0') {
      return 0xb0;
    }
    *(char *)((int)param_1 + 9) = *(char *)((int)param_1 + 9) + -1;
    puVar2 = (uint *)param_1[1];
    param_1[1] = (uint)(puVar2 + 1);
    *param_1 = *puVar2;
    cVar1 = '\x03';
  }
  else {
    cVar1 = (char)param_1[2] + -1;
  }
  *(char *)(param_1 + 2) = cVar1;
  uVar3 = *param_1;
  *param_1 = uVar3 << 8;
  return uVar3 >> 0x18;
}


// ===== FUN_00013ab8 @ 00013ab8 =====

undefined4 FUN_00013ab8(undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4)

{
  undefined4 local_c;
  
  local_c = param_4;
  _Unwind_VRS_Get(param_1,0,0xc,0,&local_c,param_2,param_3);
  return local_c;
}


// ===== thunk_FUN_00013ab8 @ 00013ae0 =====

undefined4
thunk_FUN_00013ab8(undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4)

{
  undefined4 uStack_c;
  
  uStack_c = param_4;
  _Unwind_VRS_Get(param_1,0,0xc,0,&uStack_c,param_2,param_3);
  return uStack_c;
}


// ===== __gnu_unwind_execute @ 00013ae4 =====

undefined4 __gnu_unwind_execute(undefined4 param_1,undefined4 param_2)

{
  uint uVar1;
  undefined4 uVar2;
  uint uVar3;
  undefined4 uVar4;
  bool bVar5;
  int iVar6;
  int local_24 [2];
  
  bVar5 = false;
LAB_00013af8:
  do {
    while( true ) {
      uVar1 = FUN_00013a58(param_2);
      if (uVar1 == 0xb0) {
        if (!bVar5) {
          _Unwind_VRS_Get(param_1,0,0xe,0,local_24);
          _Unwind_VRS_Set(param_1,0,0xf,0,local_24);
        }
        return 0;
      }
      if ((uVar1 & 0x80) != 0) break;
      _Unwind_VRS_Get(param_1,0,0xd,0,local_24);
      iVar6 = (uVar1 & 0x3f) * 4 + 4;
      if ((uVar1 & 0x40) != 0) {
        iVar6 = -iVar6;
      }
      local_24[0] = local_24[0] + iVar6;
LAB_00013c2c:
      _Unwind_VRS_Set(param_1,0,0xd,0,local_24);
    }
    uVar3 = uVar1 & 0xf0;
    if (uVar3 == 0x80) {
      uVar3 = FUN_00013a58(param_2);
      uVar3 = uVar3 | uVar1 << 8;
      if (uVar3 == 0x8000) {
        return 9;
      }
      uVar3 = uVar3 << 4;
      iVar6 = _Unwind_VRS_Pop(param_1,0,uVar3 & 0xffff,0);
      if (iVar6 != 0) {
        return 9;
      }
      if ((uVar3 & 0x8000) != 0) {
        bVar5 = true;
      }
      goto LAB_00013af8;
    }
    if (uVar3 == 0x90) {
      if ((uVar1 & 0xd) == 0xd) {
        return 9;
      }
      _Unwind_VRS_Get(param_1,0,uVar1 & 0xf,0,local_24);
      goto LAB_00013c2c;
    }
    if (uVar3 == 0xa0) {
      uVar3 = 0xff0 >> (~uVar1 & 7) & 0xff0;
      uVar2 = 0;
      uVar4 = uVar2;
      if ((uVar1 & 8) != 0) {
        uVar3 = uVar3 | 0x4000;
      }
    }
    else if (uVar3 == 0xb0) {
      if (uVar1 == 0xb1) {
        uVar3 = FUN_00013a58(param_2);
        if (uVar3 == 0) {
          return 9;
        }
        if ((uVar3 & 0xf0) != 0) {
          return 9;
        }
        uVar2 = 0;
        uVar4 = uVar2;
      }
      else {
        if (uVar1 == 0xb2) {
          _Unwind_VRS_Get(param_1,0,0xd,0,local_24);
          uVar1 = FUN_00013a58(param_2);
          uVar3 = 2;
          while ((uVar1 & 0x80) != 0) {
            local_24[0] = local_24[0] + ((uVar1 & 0x7f) << (uVar3 & 0xff));
            uVar3 = uVar3 + 7;
            uVar1 = FUN_00013a58(param_2);
          }
          local_24[0] = local_24[0] + 0x204 + ((uVar1 & 0x7f) << (uVar3 & 0xff));
          goto LAB_00013c2c;
        }
        if (uVar1 == 0xb3) {
          uVar1 = FUN_00013a58(param_2);
          uVar2 = 1;
          goto LAB_00013d88;
        }
        if ((uVar1 & 0xfc) == 0xb4) {
          return 9;
        }
        uVar2 = 1;
        uVar3 = (uVar1 & 7) + 1 | 0x80000;
        uVar4 = uVar2;
      }
    }
    else if (uVar3 == 0xc0) {
      if (uVar1 == 0xc6) {
        uVar1 = FUN_00013a58(param_2);
        uVar2 = 3;
LAB_00013d88:
        uVar3 = (uVar1 & 0xf) + 1 | (uVar1 & 0xf0) << 0xc;
        uVar4 = uVar2;
      }
      else if (uVar1 == 199) {
        uVar3 = FUN_00013a58(param_2);
        if (uVar3 == 0) {
          return 9;
        }
        if ((uVar3 & 0xf0) != 0) {
          return 9;
        }
        uVar2 = 4;
        uVar4 = 0;
      }
      else {
        if ((uVar1 & 0xf8) != 0xc0) {
          if (uVar1 == 200) {
            uVar1 = FUN_00013a58(param_2);
            uVar3 = (uVar1 & 0xf) + 1 | ((uVar1 & 0xf0) + 0x10) * 0x1000;
          }
          else {
            if (uVar1 != 0xc9) {
              return 9;
            }
            uVar1 = FUN_00013a58(param_2);
            uVar3 = (uVar1 & 0xf) + 1 | (uVar1 & 0xf0) << 0xc;
          }
          goto LAB_00013e5c;
        }
        uVar2 = 3;
        uVar3 = (uVar1 & 0xf) + 1 | 0xa0000;
        uVar4 = uVar2;
      }
    }
    else {
      if ((uVar1 & 0xf8) != 0xd0) {
        return 9;
      }
      uVar3 = (uVar1 & 7) + 1 | 0x80000;
LAB_00013e5c:
      uVar2 = 1;
      uVar4 = 5;
    }
    iVar6 = _Unwind_VRS_Pop(param_1,uVar2,uVar3,uVar4);
    if (iVar6 != 0) {
      return 9;
    }
  } while( true );
}


// ===== __gnu_unwind_frame @ 00013e7c =====

void __gnu_unwind_frame(int param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4)

{
  int iVar1;
  int local_14;
  int local_10;
  undefined1 local_c;
  undefined1 local_b;
  undefined2 uStack_a;
  
  iVar1 = *(int *)(param_1 + 0x4c);
  local_14 = *(int *)(iVar1 + 4) << 8;
  local_10 = iVar1 + 8;
  uStack_a = (undefined2)((uint)param_4 >> 0x10);
  _local_c = CONCAT11(*(undefined1 *)(iVar1 + 7),3);
  __gnu_unwind_execute(param_2,&local_14,3,*(undefined1 *)(iVar1 + 7),param_1);
  return;
}


// ===== _Unwind_GetRegionStart @ 00013ebc =====

undefined4 _Unwind_GetRegionStart(void)

{
  int iVar1;
  
  iVar1 = thunk_FUN_00013ab8();
  return *(undefined4 *)(iVar1 + 0x48);
}


// ===== _Unwind_GetLanguageSpecificData @ 00013ecc =====

int _Unwind_GetLanguageSpecificData(void)

{
  int iVar1;
  
  iVar1 = thunk_FUN_00013ab8();
  return *(int *)(iVar1 + 0x4c) + (uint)*(byte *)(*(int *)(iVar1 + 0x4c) + 7) * 4 + 8;
}


// ===== _Unwind_GetDataRelBase @ 00013ee8 =====

void _Unwind_GetDataRelBase(void)

{
                    /* WARNING: Subroutine does not return */
  abort();
}


// ===== _Unwind_GetTextRelBase @ 00013ef0 =====

void _Unwind_GetTextRelBase(void)

{
                    /* WARNING: Subroutine does not return */
  abort();
}


// ===== __cxa_finalize @ 00017000 =====

/* WARNING: Control flow encountered bad instruction data */

void __cxa_finalize(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== __cxa_atexit @ 00017004 =====

/* WARNING: Control flow encountered bad instruction data */

void __cxa_atexit(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== __aeabi_memcpy @ 00017008 =====

/* WARNING: Control flow encountered bad instruction data */

void __aeabi_memcpy(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== __stack_chk_fail @ 0001700c =====

/* WARNING: Control flow encountered bad instruction data */

void __stack_chk_fail(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== dlclose @ 00017014 =====

/* WARNING: Control flow encountered bad instruction data */

void dlclose(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== dlerror @ 00017018 =====

/* WARNING: Control flow encountered bad instruction data */

void dlerror(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== dlopen @ 0001701c =====

/* WARNING: Control flow encountered bad instruction data */

void dlopen(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== dlsym @ 00017020 =====

/* WARNING: Control flow encountered bad instruction data */

void dlsym(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== free @ 00017024 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void free(void *__ptr)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== malloc @ 00017028 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void * malloc(size_t __size)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== snprintf @ 0001702c =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int snprintf(char *__s,size_t __maxlen,char *__format,...)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== __errno @ 00017030 =====

/* WARNING: Control flow encountered bad instruction data */

void __errno(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== strtol @ 00017034 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

long strtol(char *__nptr,char **__endptr,int __base)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== close @ 00017038 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int close(int __fd)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== read @ 0001703c =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

ssize_t read(int __fd,void *__buf,size_t __nbytes)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== memchr @ 00017040 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void * memchr(void *__s,int __c,size_t __n)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== pthread_once @ 00017044 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int pthread_once(pthread_once_t *__once_control,__init_routine *__init_routine)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== memcmp @ 00017048 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int memcmp(void *__s1,void *__s2,size_t __n)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== strlen @ 0001704c =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

size_t strlen(char *__s)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== memmem @ 00017050 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void * memmem(void *__haystack,size_t __haystacklen,void *__needle,size_t __needlelen)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== strcmp @ 00017054 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int strcmp(char *__s1,char *__s2)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== open @ 00017058 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int open(char *__file,int __oflag,...)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== memcpy @ 0001705c =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void * memcpy(void *__dest,void *__src,size_t __n)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== abort @ 00017060 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void abort(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== __gnu_Unwind_Find_exidx @ 00017064 =====

/* WARNING: Control flow encountered bad instruction data */

void __gnu_Unwind_Find_exidx(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== __cxa_begin_cleanup @ 00017068 =====

/* WARNING: Control flow encountered bad instruction data */

void __cxa_begin_cleanup(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== __cxa_type_match @ 0001706c =====

/* WARNING: Control flow encountered bad instruction data */

void __cxa_type_match(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== __cxa_call_unexpected @ 00017070 =====

/* WARNING: Control flow encountered bad instruction data */

void __cxa_call_unexpected(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


