using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using SecretHistories.Enums;
using SecretHistories.Spheres;
using SecretHistories.UI;

namespace SortFixer;

public class SortConfig
{
    private ConfigEntry<bool> MemoriesSortType;
    private ConfigEntry<bool> AbilitiesSortType;
    private ConfigEntry<bool> SkillsSortType;
    private ConfigEntry<bool> MiscSortType;

    private ConfigEntry<bool> MemoriesAutoSort;
    private ConfigEntry<bool> AbilitiesAutoSort;
    private ConfigEntry<bool> SkillsAutoSort;
    private ConfigEntry<bool> MiscAutoSort;

    private ConfigEntry<bool> MemoriesCardsOnTop;
    private ConfigEntry<bool> AbilitiesCardsOnTop;
    private ConfigEntry<bool> SkillsCardsOnTop;
    private ConfigEntry<bool> MiscCardsOnTop;

    public SortConfig(ConfigFile srcConfig)
    {
        MemoriesSortType = srcConfig.Bind(
            "Sort.Memories",
            "SortByLevel",
            true,
            "Sort Section by Level or Label"
        );
        MemoriesAutoSort = srcConfig.Bind(
            "Sort.Memories",
            "AutoSort",
            true,
            "Keep Section sorted when cards are added or removed"
        );
        MemoriesCardsOnTop = srcConfig.Bind(
            "Sort.Memories",
            "EarlierOnTop",
            true,
            "Earlier Cards on Top when Sorting"
        );

        AbilitiesSortType = srcConfig.Bind(
            "Sort.Abilities",
            "SortByLevel",
            true,
            "Sort Section by Level or Label"
        );
        AbilitiesAutoSort = srcConfig.Bind(
            "Sort.Abilities",
            "AutoSort",
            true,
            "Keep Section sorted when cards are added or removed"
        );
        AbilitiesCardsOnTop = srcConfig.Bind(
            "Sort.Abilities",
            "EarlierOnTop",
            true,
            "Earlier Cards on Top when Sorting"
        );

        SkillsSortType = srcConfig.Bind(
            "Sort.Skills",
            "SortByLevel",
            true,
            "Sort Section by Level or Label"
        );
        SkillsAutoSort = srcConfig.Bind(
            "Sort.Skills",
            "AutoSort",
            true,
            "Keep Section sorted when cards are added or removed"
        );
        SkillsCardsOnTop = srcConfig.Bind(
            "Sort.Skills",
            "EarlierOnTop",
            false,
            "Earlier Cards on Top when Sorting"
        );

        MiscSortType = srcConfig.Bind(
            "Sort.Misc",
            "SortByLevel",
            true,
            "Sort Section by Level or Label"
        );
        MiscAutoSort = srcConfig.Bind(
            "Sort.Misc",
            "AutoSort",
            true,
            "Keep Section sorted when cards are added or removed"
        );
        MiscCardsOnTop = srcConfig.Bind(
            "Sort.Misc",
            "EarlierOnTop",
            true,
            "Earlier Cards on Top when Sorting"
        );
    }

    public bool ToggleAutoSort(string id)
    {
        if (id == "hand.memories")
        {
            MemoriesAutoSort.Value = !MemoriesAutoSort.Value;
            return MemoriesAutoSort.Value;
        }
        else if (id == "hand.abilities")
        {
            AbilitiesAutoSort.Value = !AbilitiesAutoSort.Value;
            return AbilitiesAutoSort.Value;
        }
        else if (id == "hand.skills")
        {
            SkillsAutoSort.Value = !SkillsAutoSort.Value;
            return SkillsAutoSort.Value;
        }
        else if (id == "hand.misc")
        {
            MiscAutoSort.Value = !MiscAutoSort.Value;
            return MiscAutoSort.Value;
        }
        //Plugin.logger.LogInfo("UNKONWN ID: " + id);
        return false;
    }

    public bool ToggleSortType(string id)
    {
        if (id == "hand.memories")
        {
            MemoriesSortType.Value = !MemoriesSortType.Value;
            return MemoriesSortType.Value;
        }
        else if (id == "hand.abilities")
        {
            AbilitiesSortType.Value = !AbilitiesSortType.Value;
            return AbilitiesSortType.Value;
        }
        else if (id == "hand.skills")
        {
            SkillsSortType.Value = !SkillsSortType.Value;
            return SkillsSortType.Value;
        }
        else if (id == "hand.misc")
        {
            MiscSortType.Value = !MiscSortType.Value;
            return MiscSortType.Value;
        }
        //Plugin.logger.LogInfo("UNKONWN ID: " + id);
        return false;
    }

    public bool IsAutoSortActive(string id)
    {
        if (id == "hand.memories")
        {
            return MemoriesAutoSort.Value;
        }
        else if (id == "hand.abilities")
        {
            return AbilitiesAutoSort.Value;
        }
        else if (id == "hand.skills")
        {
            return SkillsAutoSort.Value;
        }
        else if (id == "hand.misc")
        {
            return MiscAutoSort.Value;
        }
        //Plugin.logger.LogInfo("UNKONWN ID: " + id);
        return false;
    }

    public bool GetSortType(string id)
    {
        if (id == "hand.memories")
        {
            return MemoriesSortType.Value;
        }
        else if (id == "hand.abilities")
        {
            return AbilitiesSortType.Value;
        }
        else if (id == "hand.skills")
        {
            return SkillsSortType.Value;
        }
        else if (id == "hand.misc")
        {
            return MiscSortType.Value;
        }
        //Plugin.logger.LogInfo("UNKONWN ID: " + id);
        return false;
    }
    

    public bool GetEarlierCardsOnTop(string id)
    {
        if (id == "hand.memories")
        {
            return MemoriesCardsOnTop.Value;
        }
        else if (id == "hand.abilities")
        {
            return AbilitiesCardsOnTop.Value;
        }
        else if (id == "hand.skills")
        {
            return SkillsCardsOnTop.Value;
        }
        else if (id == "hand.misc")
        {
            return MiscCardsOnTop.Value;
        }
        //Plugin.logger.LogInfo("UNKONWN ID: " + id);
        return false;
    }
}
