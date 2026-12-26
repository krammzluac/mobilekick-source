// ===== FUN_00100770 @ 00100770 =====

void FUN_00100770(void)

{
  (*(code *)PTR_00110f40)();
  return;
}


// ===== __cxa_finalize @ 00100790 =====

void __cxa_finalize(void)

{
  (*(code *)PTR___cxa_finalize_00110f48)();
  return;
}


// ===== snprintf @ 001007a0 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int snprintf(char *__s,size_t __maxlen,char *__format,...)

{
  int iVar1;
  
  iVar1 = (*(code *)PTR_snprintf_00110f50)((int)__s);
  return iVar1;
}


// ===== __stack_chk_fail @ 001007b0 =====

void __stack_chk_fail(void)

{
  (*(code *)PTR___stack_chk_fail_00110f58)();
  return;
}


// ===== dlclose @ 001007c0 =====

void dlclose(void)

{
  (*(code *)PTR_dlclose_00110f60)();
  return;
}


// ===== dlsym @ 001007d0 =====

void dlsym(void)

{
  (*(code *)PTR_dlsym_00110f68)();
  return;
}


// ===== dlerror @ 001007e0 =====

void dlerror(void)

{
  (*(code *)PTR_dlerror_00110f70)();
  return;
}


// ===== dlopen @ 001007f0 =====

void dlopen(void)

{
  (*(code *)PTR_dlopen_00110f78)();
  return;
}


// ===== malloc @ 00100800 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void * malloc(size_t __size)

{
  void *pvVar1;
  
  pvVar1 = (void *)(*(code *)PTR_malloc_00110f80)();
  return pvVar1;
}


// ===== memcpy @ 00100810 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void * memcpy(void *__dest,void *__src,size_t __n)

{
  void *pvVar1;
  
  pvVar1 = (void *)(*(code *)PTR_memcpy_00110f88)();
  return pvVar1;
}


// ===== free @ 00100820 =====

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void free(void *__ptr)

{
  (*(code *)PTR_free_00110f90)();
  return;
}


// ===== entry @ 00100830 =====

void entry(void)

{
  __cxa_finalize(&DAT_00110f98);
  return;
}


// ===== JNI_OnLoad @ 0010083c =====

undefined8 JNI_OnLoad(long *param_1)

{
  int iVar1;
  undefined8 uVar2;
  long *local_8;
  
  local_8 = (long *)0x0;
  (**(code **)(*param_1 + 0x20))(param_1,&local_8,0);
  uVar2 = (**(code **)(*local_8 + 0x30))(local_8,"com/unity3d/player/NativeLoader");
  iVar1 = (**(code **)(*local_8 + 0x6b8))(local_8,uVar2,&DAT_00110fa0,2);
  if (-1 < iVar1) {
    return 0x10006;
  }
  (**(code **)(*local_8 + 0x90))(local_8,"com/unity3d/player/NativeLoader");
  return 0xffffffff;
}


// ===== FUN_001008cc @ 001008cc =====

void FUN_001008cc(long *param_1,undefined8 param_2,undefined8 param_3)

{
  long lVar1;
  int iVar2;
  void *__dest;
  void *__src;
  long lVar3;
  code *pcVar4;
  undefined8 uVar5;
  char *pcVar6;
  undefined8 local_c50;
  char acStack_c48 [1024];
  char acStack_848 [2048];
  long local_48;
  
  lVar1 = tpidr_el0;
  local_48 = *(long *)(lVar1 + 0x28);
  iVar2 = (**(code **)(*param_1 + 0x540))(param_1,param_3);
  __dest = malloc((long)(iVar2 + 1));
  __src = (void *)(**(code **)(*param_1 + 0x548))(param_1,param_3,0);
  memcpy(__dest,__src,(long)(iVar2 + 1));
  (**(code **)(*param_1 + 0x550))(param_1,param_3,__src);
  lVar3 = DAT_00110fd0;
  if (DAT_00110fd0 == 0) {
    iVar2 = (**(code **)(*param_1 + 0x6d8))(param_1,&local_c50);
    if (iVar2 < 0) {
      lVar3 = *param_1;
      pcVar6 = "Unable to retrieve Java VM";
    }
    else {
      snprintf(acStack_848,0x7ff,"%s/%s",__dest,"libunity.so");
      lVar3 = dlopen(acStack_848,1);
      if ((lVar3 == 0) && (lVar3 = dlopen("libunity.so",1), lVar3 == 0)) {
        uVar5 = dlerror();
        snprintf(acStack_c48,0x400,"Unable to load library: %s [%s]",acStack_848,uVar5);
        lVar3 = *param_1;
        pcVar6 = acStack_c48;
      }
      else {
        pcVar4 = (code *)dlsym(lVar3,"JNI_OnLoad");
        if ((pcVar4 == (code *)0x0) || (iVar2 = (*pcVar4)(local_c50,0), iVar2 < 0x10007))
        goto LAB_00100a30;
        lVar3 = *param_1;
        pcVar6 = "Unsupported VM version";
      }
    }
    (**(code **)(lVar3 + 0x90))(param_1,pcVar6);
    lVar3 = DAT_00110fd0;
  }
LAB_00100a30:
  DAT_00110fd0 = lVar3;
  free(__dest);
  if (*(long *)(lVar1 + 0x28) != local_48) {
                    /* WARNING: Subroutine does not return */
    __stack_chk_fail(DAT_00110fd0 != 0);
  }
  return;
}


// ===== FUN_00100a9c @ 00100a9c =====

undefined8 FUN_00100a9c(long *param_1)

{
  long lVar1;
  int iVar2;
  code *pcVar3;
  undefined8 local_18;
  
  lVar1 = DAT_00110fd0;
  if (DAT_00110fd0 != 0) {
    DAT_00110fd0 = 0;
    iVar2 = (**(code **)(*param_1 + 0x6d8))(param_1,&local_18);
    if (iVar2 < 0) {
      (**(code **)(*param_1 + 0x90))(param_1,"Unable to retrieve Java VM");
    }
    else {
      pcVar3 = (code *)dlsym(lVar1,"JNI_OnUnload");
      if (pcVar3 != (code *)0x0) {
        (*pcVar3)(local_18,0);
      }
      dlclose(lVar1);
    }
  }
  return 1;
}


// ===== __cxa_finalize @ 00111000 =====

/* WARNING: Control flow encountered bad instruction data */

void __cxa_finalize(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== snprintf @ 00111008 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int snprintf(char *__s,size_t __maxlen,char *__format,...)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== __stack_chk_fail @ 00111010 =====

/* WARNING: Control flow encountered bad instruction data */

void __stack_chk_fail(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== dlclose @ 00111018 =====

/* WARNING: Control flow encountered bad instruction data */

void dlclose(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== dlsym @ 00111020 =====

/* WARNING: Control flow encountered bad instruction data */

void dlsym(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== dlerror @ 00111028 =====

/* WARNING: Control flow encountered bad instruction data */

void dlerror(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== dlopen @ 00111030 =====

/* WARNING: Control flow encountered bad instruction data */

void dlopen(void)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== malloc @ 00111038 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void * malloc(size_t __size)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== memcpy @ 00111040 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void * memcpy(void *__dest,void *__src,size_t __n)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


// ===== free @ 00111048 =====

/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void free(void *__ptr)

{
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}


