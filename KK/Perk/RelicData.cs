using UnityEngine;
using System.Collections.Generic;

public static class RelicDataTracker {
    // Index 0: Active | Index 1, 2: Passive
    //main perk
    public static BasePerkSO[] StarterPerks = new BasePerkSO[3];

    //buff/debuff
    public static List<BasePerkSO> InGameStatusEffects = new List<BasePerkSO>();

    public static void SetStarterPerk(int index, BasePerkSO perk) {
        if (index >= 0 && index < 3) StarterPerks[index] = perk;
    }

    public static void ClearInGameEffects() {
        InGameStatusEffects.Clear();
    }
}