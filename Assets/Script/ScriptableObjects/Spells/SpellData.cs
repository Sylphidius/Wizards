using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpellData", menuName = "Scriptable Objects/SpellData")]
public class SpellData : ScriptableObject
{
    public List<SpellActionData> actions;
    public List<Team> allowedTargets;
    public bool selfTarget;
    [Tooltip("Pression dépensée par le lanceur à chaque lancement (0 = gratuit).")]
    public int pressureCost;

    public int PressureCost => Mathf.Max(pressureCost, 0);

    // Le lanceur a-t-il assez de pression pour lancer ce sort ?
    public bool HasEnoughPressure(ICharacter user)
    {
        return user.CurrentPressure >= PressureCost;
    }
    public bool ActivateSpell(ICharacter user, ICharacter target)
    {
        if (!HasEnoughPressure(user))
        {
            Debug.Log(name + ": not enough pressure (" + user.CurrentPressure + "/" + PressureCost + ")");
            return false;
        }

        // La dépense a lieu avant les effets : un sort peut ainsi en regagner
        if (PressureCost > 0)
            user.RemovePressure(PressureCost);

        actions.ForEach(x => x.Act(user, target));
        return true;
    }
    public bool IsValidTarget(ICharacter user, ICharacter target)
    {
        return allowedTargets.Contains(target.GetTeam()) || selfTarget && target == user;
    }
}
