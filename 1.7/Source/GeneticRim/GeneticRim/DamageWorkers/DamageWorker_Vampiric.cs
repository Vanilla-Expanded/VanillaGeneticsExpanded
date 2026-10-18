using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using Verse;

namespace GeneticRim
{

    public class DamageWorker_Vampiric : DamageWorker_Stab
    {


        protected override void ApplySpecialEffectsToPart(Pawn pawn, float totalDamage, DamageInfo dinfo, DamageWorker.DamageResult result)
        {
            base.ApplySpecialEffectsToPart(pawn, totalDamage, dinfo, result);
            Pawn attacker = dinfo.Instigator as Pawn;
            if (attacker != null)
            {
                if (attacker.health != null)
                {
                    if (GetInjuriesTendable(attacker.health.hediffSet.hediffs) != null && GetInjuriesTendable(attacker.health.hediffSet.hediffs).Count() > 0)
                    {
                        foreach (Hediff_Injury injury in GetInjuriesTendable(attacker.health.hediffSet.hediffs))
                        {
                            injury.Severity -= 15f;
                            break;
                        }
                    }
                }
            }
        }

        public static IEnumerable<Hediff_Injury> GetInjuriesTendable(List<Hediff> hediffs)
        {
            int i = 0;
            while (i < hediffs.Count)
            {
                Hediff_Injury hediff_Injury = hediffs[i] as Hediff_Injury;
                if (hediff_Injury != null && hediff_Injury.TendableNow())
                {
                    yield return hediff_Injury;
                }
                int num = i + 1;
                i = num;
            }
        }
    }
}