using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

namespace PlayerEncumbranceBar.Utils;

public static class GameUtils
{
    public static float GetCurrentWeight(Inventory inventory, SkillManager skills)
    {
        return skills.StrengthBuffElite.Value ? inventory.TotalWeightEliteSkill.Value : inventory.TotalWeight.Value;
    }

    public static Vector2 GetBaseOverweightLimits()
    {
        return Singleton<GlobalConfiguration>.Instance.Stamina.BaseOverweightLimits;
    }

    public static Vector2 GetWalkOverweightLimits()
    {
        return Singleton<GlobalConfiguration>.Instance.Stamina.WalkOverweightLimits;
    }

    public static RectTransform GetRectTransform(this GameObject gameObject)
    {
        return gameObject.transform.TryCast<RectTransform>();
    }

    public static RectTransform GetRectTransform(this Component component)
    {
        return component.transform.TryCast<RectTransform>();
    }

    public static void ResetTransform(this GameObject gameObject)
    {
        gameObject.transform.localPosition = Vector3.zero;
        gameObject.transform.localRotation = Quaternion.identity;
		    gameObject.transform.localScale = Vector3.one;
    }
}
