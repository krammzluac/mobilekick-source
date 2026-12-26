.class public final Lcom/google/android/gms/games/internal/zzd;
.super Ljava/lang/Object;
.source "com.google.android.gms:play-services-games@@19.0.0"


# direct methods
.method public static zza(Landroid/os/Bundle;)I
    .locals 12
    .param p0    # Landroid/os/Bundle;
        .annotation build Landroidx/annotation/Nullable;
        .end annotation
    .end param

    .prologue
    const/4 v7, 0x1

    const/4 v5, 0x0

    .line 87
    if-nez p0, :cond_0

    move v0, v5

    .line 139
    :goto_0
    return v0

    .line 89
    :cond_0
    invoke-virtual {p0}, Landroid/os/Bundle;->size()I

    move-result v0

    .line 90
    if-nez v0, :cond_1

    move v0, v5

    .line 91
    goto :goto_0

    .line 92
    :cond_1
    invoke-virtual {p0}, Landroid/os/Bundle;->keySet()Ljava/util/Set;

    move-result-object v1

    new-array v0, v0, [Ljava/lang/String;

    invoke-interface {v1, v0}, Ljava/util/Set;->toArray([Ljava/lang/Object;)[Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Ljava/lang/String;

    .line 93
    invoke-static {v0}, Ljava/util/Arrays;->sort([Ljava/lang/Object;)V

    .line 95
    array-length v10, v0

    move v9, v5

    move v1, v7

    :goto_1
    if-ge v9, v10, :cond_e

    aget-object v2, v0, v9

    .line 96
    mul-int/lit8 v4, v1, 0x1f

    .line 97
    invoke-virtual {p0, v2}, Landroid/os/Bundle;->get(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    .line 98
    if-eqz v1, :cond_11

    .line 99
    instance-of v2, v1, Landroid/os/Bundle;

    if-eqz v2, :cond_2

    .line 100
    check-cast v1, Landroid/os/Bundle;

    invoke-static {v1}, Lcom/google/android/gms/games/internal/zzd;->zza(Landroid/os/Bundle;)I

    move-result v1

    add-int/2addr v1, v4

    .line 138
    :goto_2
    add-int/lit8 v2, v9, 0x1

    move v9, v2

    goto :goto_1

    .line 101
    :cond_2
    instance-of v2, v1, [B

    if-eqz v2, :cond_3

    .line 102
    check-cast v1, [B

    invoke-static {v1}, Ljava/util/Arrays;->hashCode([B)I

    move-result v1

    add-int/2addr v1, v4

    goto :goto_2

    .line 103
    :cond_3
    instance-of v2, v1, [C

    if-eqz v2, :cond_4

    .line 104
    check-cast v1, [C

    invoke-static {v1}, Ljava/util/Arrays;->hashCode([C)I

    move-result v1

    add-int/2addr v1, v4

    goto :goto_2

    .line 105
    :cond_4
    instance-of v2, v1, [S

    if-eqz v2, :cond_5

    .line 106
    check-cast v1, [S

    invoke-static {v1}, Ljava/util/Arrays;->hashCode([S)I

    move-result v1

    add-int/2addr v1, v4

    goto :goto_2

    .line 107
    :cond_5
    instance-of v2, v1, [F

    if-eqz v2, :cond_6

    .line 108
    check-cast v1, [F

    invoke-static {v1}, Ljava/util/Arrays;->hashCode([F)I

    move-result v1

    add-int/2addr v1, v4

    goto :goto_2

    .line 109
    :cond_6
    instance-of v2, v1, [Ljava/lang/CharSequence;

    if-eqz v2, :cond_7

    .line 110
    check-cast v1, [Ljava/lang/CharSequence;

    invoke-static {v1}, Ljava/util/Arrays;->hashCode([Ljava/lang/Object;)I

    move-result v1

    add-int/2addr v1, v4

    goto :goto_2

    .line 111
    :cond_7
    instance-of v2, v1, [Ljava/lang/Object;

    if-eqz v2, :cond_a

    .line 112
    check-cast v1, [Ljava/lang/Object;

    .line 114
    array-length v11, v1

    move v6, v5

    move v8, v7

    :goto_3
    if-ge v6, v11, :cond_9

    aget-object v2, v1, v6

    .line 115
    mul-int/lit8 v3, v8, 0x1f

    .line 116
    instance-of v8, v2, Landroid/os/Bundle;

    if-eqz v8, :cond_8

    .line 117
    check-cast v2, Landroid/os/Bundle;

    invoke-static {v2}, Lcom/google/android/gms/games/internal/zzd;->zza(Landroid/os/Bundle;)I

    move-result v2

    add-int/2addr v2, v3

    .line 120
    :goto_4
    add-int/lit8 v3, v6, 0x1

    move v6, v3

    move v8, v2

    goto :goto_3

    .line 118
    :cond_8
    if-eqz v2, :cond_10

    .line 119
    invoke-virtual {v2}, Ljava/lang/Object;->hashCode()I

    move-result v2

    add-int/2addr v2, v3

    goto :goto_4

    .line 122
    :cond_9
    add-int v1, v4, v8

    goto :goto_2

    .line 123
    :cond_a
    instance-of v2, v1, Landroid/util/SparseArray;

    if-eqz v2, :cond_d

    .line 124
    check-cast v1, Landroid/util/SparseArray;

    .line 125
    invoke-virtual {v1}, Landroid/util/SparseArray;->size()I

    move-result v8

    move v6, v5

    move v2, v7

    .line 127
    :goto_5
    if-ge v6, v8, :cond_c

    .line 128
    mul-int/lit8 v2, v2, 0x1f

    invoke-virtual {v1, v6}, Landroid/util/SparseArray;->keyAt(I)I

    move-result v3

    add-int/2addr v2, v3

    mul-int/lit8 v3, v2, 0x1f

    .line 129
    invoke-virtual {v1, v6}, Landroid/util/SparseArray;->valueAt(I)Ljava/lang/Object;

    move-result-object v2

    .line 130
    instance-of v11, v2, Landroid/os/Bundle;

    if-eqz v11, :cond_b

    .line 131
    check-cast v2, Landroid/os/Bundle;

    invoke-static {v2}, Lcom/google/android/gms/games/internal/zzd;->zza(Landroid/os/Bundle;)I

    move-result v2

    add-int/2addr v2, v3

    .line 134
    :goto_6
    add-int/lit8 v3, v6, 0x1

    move v6, v3

    goto :goto_5

    .line 132
    :cond_b
    if-eqz v2, :cond_f

    .line 133
    invoke-virtual {v2}, Ljava/lang/Object;->hashCode()I

    move-result v2

    add-int/2addr v2, v3

    goto :goto_6

    .line 136
    :cond_c
    add-int v1, v4, v2

    goto/16 :goto_2

    .line 137
    :cond_d
    invoke-virtual {v1}, Ljava/lang/Object;->hashCode()I

    move-result v1

    add-int/2addr v1, v4

    goto/16 :goto_2

    :cond_e
    move v0, v1

    .line 139
    goto/16 :goto_0

    :cond_f
    move v2, v3

    goto :goto_6

    :cond_10
    move v2, v3

    goto :goto_4

    :cond_11
    move v1, v4

    goto/16 :goto_2
.end method

.method public static zza(Landroid/os/Bundle;Landroid/os/Bundle;)Z
    .locals 10
    .param p0    # Landroid/os/Bundle;
        .annotation build Landroidx/annotation/Nullable;
        .end annotation
    .end param
    .param p1    # Landroid/os/Bundle;
        .annotation build Landroidx/annotation/Nullable;
        .end annotation
    .end param

    .prologue
    const/4 v4, 0x1

    const/4 v5, 0x0

    .line 1
    if-ne p0, p1, :cond_0

    move v0, v4

    .line 86
    :goto_0
    return v0

    .line 3
    :cond_0
    if-eqz p0, :cond_1

    if-nez p1, :cond_2

    :cond_1
    move v0, v5

    .line 4
    goto :goto_0

    .line 5
    :cond_2
    invoke-virtual {p0}, Landroid/os/Bundle;->size()I

    move-result v0

    invoke-virtual {p1}, Landroid/os/Bundle;->size()I

    move-result v1

    if-eq v0, v1, :cond_3

    move v0, v5

    .line 6
    goto :goto_0

    .line 7
    :cond_3
    invoke-virtual {p0}, Landroid/os/Bundle;->keySet()Ljava/util/Set;

    move-result-object v0

    .line 8
    invoke-virtual {p1}, Landroid/os/Bundle;->keySet()Ljava/util/Set;

    move-result-object v1

    invoke-interface {v0, v1}, Ljava/util/Set;->equals(Ljava/lang/Object;)Z

    move-result v1

    if-nez v1, :cond_4

    move v0, v5

    .line 9
    goto :goto_0

    .line 10
    :cond_4
    invoke-interface {v0}, Ljava/util/Set;->iterator()Ljava/util/Iterator;

    move-result-object v7

    :cond_5
    invoke-interface {v7}, Ljava/util/Iterator;->hasNext()Z

    move-result v0

    if-eqz v0, :cond_24

    invoke-interface {v7}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/String;

    .line 11
    invoke-virtual {p0, v0}, Landroid/os/Bundle;->get(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    .line 12
    invoke-virtual {p1, v0}, Landroid/os/Bundle;->get(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    .line 13
    if-nez v1, :cond_6

    .line 14
    if-eqz v2, :cond_5

    move v0, v5

    .line 15
    goto :goto_0

    .line 16
    :cond_6
    instance-of v0, v1, Landroid/os/Bundle;

    if-eqz v0, :cond_8

    .line 17
    instance-of v0, v2, Landroid/os/Bundle;

    if-eqz v0, :cond_7

    move-object v0, v1

    check-cast v0, Landroid/os/Bundle;

    move-object v1, v2

    check-cast v1, Landroid/os/Bundle;

    invoke-static {v0, v1}, Lcom/google/android/gms/games/internal/zzd;->zza(Landroid/os/Bundle;Landroid/os/Bundle;)Z

    move-result v0

    if-nez v0, :cond_5

    :cond_7
    move v0, v5

    .line 18
    goto :goto_0

    .line 19
    :cond_8
    instance-of v0, v1, [B

    if-eqz v0, :cond_a

    .line 20
    instance-of v0, v2, [B

    if-eqz v0, :cond_9

    check-cast v1, [B

    check-cast v2, [B

    invoke-static {v1, v2}, Ljava/util/Arrays;->equals([B[B)Z

    move-result v0

    if-nez v0, :cond_5

    :cond_9
    move v0, v5

    .line 21
    goto :goto_0

    .line 22
    :cond_a
    instance-of v0, v1, [C

    if-eqz v0, :cond_c

    .line 23
    instance-of v0, v2, [C

    if-eqz v0, :cond_b

    check-cast v1, [C

    check-cast v2, [C

    invoke-static {v1, v2}, Ljava/util/Arrays;->equals([C[C)Z

    move-result v0

    if-nez v0, :cond_5

    :cond_b
    move v0, v5

    .line 24
    goto :goto_0

    .line 25
    :cond_c
    instance-of v0, v1, [S

    if-eqz v0, :cond_e

    .line 26
    instance-of v0, v2, [S

    if-eqz v0, :cond_d

    check-cast v1, [S

    check-cast v2, [S

    .line 27
    invoke-static {v1, v2}, Ljava/util/Arrays;->equals([S[S)Z

    move-result v0

    if-nez v0, :cond_5

    :cond_d
    move v0, v5

    .line 28
    goto/16 :goto_0

    .line 29
    :cond_e
    instance-of v0, v1, [F

    if-eqz v0, :cond_10

    .line 30
    instance-of v0, v2, [F

    if-eqz v0, :cond_f

    check-cast v1, [F

    check-cast v2, [F

    .line 31
    invoke-static {v1, v2}, Ljava/util/Arrays;->equals([F[F)Z

    move-result v0

    if-nez v0, :cond_5

    :cond_f
    move v0, v5

    .line 32
    goto/16 :goto_0

    .line 33
    :cond_10
    instance-of v0, v1, [Ljava/lang/CharSequence;

    if-eqz v0, :cond_12

    .line 34
    instance-of v0, v2, [Ljava/lang/CharSequence;

    if-eqz v0, :cond_11

    check-cast v1, [Ljava/lang/CharSequence;

    check-cast v2, [Ljava/lang/CharSequence;

    .line 35
    invoke-static {v1, v2}, Ljava/util/Arrays;->equals([Ljava/lang/Object;[Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_5

    :cond_11
    move v0, v5

    .line 36
    goto/16 :goto_0

    .line 37
    :cond_12
    instance-of v0, v1, [Ljava/lang/Object;

    if-eqz v0, :cond_1a

    .line 38
    instance-of v0, v2, [Ljava/lang/Object;

    if-eqz v0, :cond_13

    check-cast v1, [Landroid/os/Parcelable;

    check-cast v2, [Landroid/os/Parcelable;

    .line 40
    if-eq v1, v2, :cond_19

    .line 41
    array-length v8, v1

    .line 42
    array-length v0, v2

    if-eq v0, v8, :cond_14

    move v0, v5

    .line 57
    :goto_1
    if-nez v0, :cond_5

    :cond_13
    move v0, v5

    .line 58
    goto/16 :goto_0

    :cond_14
    move v6, v5

    .line 44
    :goto_2
    if-ge v6, v8, :cond_19

    .line 45
    aget-object v0, v1, v6

    .line 46
    aget-object v3, v2, v6

    .line 47
    if-nez v0, :cond_15

    .line 48
    if-eqz v3, :cond_18

    move v0, v5

    .line 49
    goto :goto_1

    .line 50
    :cond_15
    instance-of v9, v0, Landroid/os/Bundle;

    if-eqz v9, :cond_17

    .line 51
    instance-of v9, v3, Landroid/os/Bundle;

    if-eqz v9, :cond_16

    check-cast v0, Landroid/os/Bundle;

    check-cast v3, Landroid/os/Bundle;

    invoke-static {v0, v3}, Lcom/google/android/gms/games/internal/zzd;->zza(Landroid/os/Bundle;Landroid/os/Bundle;)Z

    move-result v0

    if-nez v0, :cond_18

    :cond_16
    move v0, v5

    .line 52
    goto :goto_1

    .line 53
    :cond_17
    invoke-virtual {v0, v3}, Ljava/lang/Object;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_18

    move v0, v5

    .line 54
    goto :goto_1

    .line 55
    :cond_18
    add-int/lit8 v0, v6, 0x1

    move v6, v0

    goto :goto_2

    :cond_19
    move v0, v4

    .line 56
    goto :goto_1

    .line 59
    :cond_1a
    instance-of v0, v1, Landroid/util/SparseArray;

    if-eqz v0, :cond_23

    .line 60
    instance-of v0, v2, Landroid/util/SparseArray;

    if-eqz v0, :cond_1b

    check-cast v1, Landroid/util/SparseArray;

    check-cast v2, Landroid/util/SparseArray;

    .line 62
    if-eq v1, v2, :cond_22

    .line 63
    invoke-virtual {v1}, Landroid/util/SparseArray;->size()I

    move-result v8

    .line 64
    invoke-virtual {v2}, Landroid/util/SparseArray;->size()I

    move-result v0

    if-eq v0, v8, :cond_1c

    move v0, v5

    .line 81
    :goto_3
    if-nez v0, :cond_5

    :cond_1b
    move v0, v5

    .line 82
    goto/16 :goto_0

    :cond_1c
    move v6, v5

    .line 66
    :goto_4
    if-ge v6, v8, :cond_22

    .line 67
    invoke-virtual {v1, v6}, Landroid/util/SparseArray;->keyAt(I)I

    move-result v0

    invoke-virtual {v2, v6}, Landroid/util/SparseArray;->keyAt(I)I

    move-result v3

    if-eq v0, v3, :cond_1d

    move v0, v5

    .line 68
    goto :goto_3

    .line 69
    :cond_1d
    invoke-virtual {v1, v6}, Landroid/util/SparseArray;->valueAt(I)Ljava/lang/Object;

    move-result-object v0

    .line 70
    invoke-virtual {v2, v6}, Landroid/util/SparseArray;->valueAt(I)Ljava/lang/Object;

    move-result-object v3

    .line 71
    if-nez v0, :cond_1e

    .line 72
    if-eqz v3, :cond_21

    move v0, v5

    .line 73
    goto :goto_3

    .line 74
    :cond_1e
    instance-of v9, v0, Landroid/os/Bundle;

    if-eqz v9, :cond_20

    .line 75
    instance-of v9, v3, Landroid/os/Bundle;

    if-eqz v9, :cond_1f

    check-cast v0, Landroid/os/Bundle;

    check-cast v3, Landroid/os/Bundle;

    invoke-static {v0, v3}, Lcom/google/android/gms/games/internal/zzd;->zza(Landroid/os/Bundle;Landroid/os/Bundle;)Z

    move-result v0

    if-nez v0, :cond_21

    :cond_1f
    move v0, v5

    .line 76
    goto :goto_3

    .line 77
    :cond_20
    invoke-virtual {v0, v3}, Ljava/lang/Object;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_21

    move v0, v5

    .line 78
    goto :goto_3

    .line 79
    :cond_21
    add-int/lit8 v0, v6, 0x1

    move v6, v0

    goto :goto_4

    :cond_22
    move v0, v4

    .line 80
    goto :goto_3

    .line 83
    :cond_23
    invoke-virtual {v1, v2}, Ljava/lang/Object;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_5

    move v0, v5

    .line 84
    goto/16 :goto_0

    :cond_24
    move v0, v4

    .line 86
    goto/16 :goto_0
.end method
