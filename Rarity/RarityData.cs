using System.Collections.Generic;
using UnityEngine;

public static class RarityData
{
    public static readonly Dictionary<Rarity, LocalizedText> data = new()
    {
        {
            Rarity.Common, new LocalizedText
            {
                Korean = "일반", English = "Common",
            }
        },
        {
            Rarity.Rare, new LocalizedText
            {
                Korean = "희귀", English = "Rare",
            }
        },
        {
            Rarity.Epic, new LocalizedText
            {
                Korean = "에픽", English = "Epic",
            }
        },
        {
            Rarity.Legendary, new LocalizedText
            {
                Korean = "전설", English = "Legendary",
            }
        },
    };
}
