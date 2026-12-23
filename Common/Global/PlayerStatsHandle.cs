using Microsoft.Xna.Framework;
using NotOriginal.Common.Global;
using NotOriginal.Common.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace NotOriginal.Common.Global;
/// <summary>
/// Offer powerful stats modify tool<br/>
/// Direct stats increases is much more efficient than using <see cref="AddStatsToPlayer(PlayerStats, StatModifier)"/> or any of the relate<br/>
/// Due to some system uses <see cref="PlayerStats"/> so the above must be uses for ease of access
/// </summary>
public partial class PlayerStatsHandle : ModPlayer
{
    public bool Get_DidPlayerDodge = false;

    public StatModifier UpdateMovement = new StatModifier();
    public StatModifier UpdateJumpBoost = new StatModifier();
    public StatModifier UpdateHPMax = new StatModifier();
    public StatModifier UpdateHPRegen = new StatModifier();
    public StatModifier UpdateManaMax = new StatModifier();
    public StatModifier UpdateManaRegen = new StatModifier();
    public StatModifier UpdateDefenseBase = new StatModifier();
    public StatModifier ThornAoE = new StatModifier();
    public StatModifier UpdateThorn = new StatModifier();
    public StatModifier UpdateDefEff = new StatModifier();
    public StatModifier UpdateMinion = new StatModifier();
    public StatModifier UpdateSentry = new StatModifier();
    public StatModifier WingUpTime = new StatModifier();
    /// <summary>
    /// This is the debuff buff time modifier for NPC<br/>
    /// this modifier will modify the duration of debuff on NPC<br/>
    /// Not to be confused with <see cref="DebuffBuffTime"/>
    /// </summary>
    public StatModifier DebuffTime = new StatModifier();
    public StatModifier BuffTime = new StatModifier();
    /// <summary>
    /// This is the debuff buff time modifier for player<br/>
    /// this modifier will modify the duration of debuff on player<br/>
    /// Not to be confused with <see cref="DebuffTime"/>
    /// </summary>
    public StatModifier DebuffBuffTime = new StatModifier();
    public StatModifier AttackSpeed = new StatModifier();
    public StatModifier ShieldHealth = new StatModifier();
    public StatModifier ShieldEffectiveness = new StatModifier();
    public StatModifier HealEffectiveness = new StatModifier();
    public StatModifier UpdateFullHPDamage = new StatModifier();
    public StatModifier DebuffDamage = new StatModifier();
    public StatModifier SynergyDamage = new StatModifier();
    public StatModifier Iframe = new StatModifier();
    public StatModifier SkillDuration = new();
    public StatModifier DirectItemDamage = new();
    public StatModifier OnKillHealing = new StatModifier();
    public float Hostile_ProjectileVelocityAddition = 0;
    //public float LuckIncrease = 0; 
    /// <summary>
    /// This is a universal dodge chance that work like <see cref="Player.endurance"/><br/>
    /// Having the chance value over 1f would make it 100% dodge chance<br/>
    /// The dodge immunity frame is <see cref="DodgeTimer"/>
    /// </summary>
    public float DodgeChance = 0;
    /// <summary>
    /// This is the universal dodge timer
    /// </summary>
    public int DodgeTimer = 66;
    /// <summary>
    /// This is a universal life steal that work depend on weapon damage <br/>
    /// This have a forced cool down so that it is not OP <br/>
    /// The cool down are made public and free to be modify cause fun
    /// </summary>
    public StatModifier LifeSteal = StatModifier.Default;
    public StatModifier TakenDamage = StatModifier.Default;
    /// <summary>
    /// This is the public count cool down of <see cref="LifeSteal"/>
    /// </summary>
    public int LifeSteal_CoolDownCounter = 0;
    /// <summary>
    /// This is the count down, by default it set to 1s
    /// </summary>
    public int LifeSteal_CoolDown = 60;
    public float Rapid_LifeRegen = 0;
    public float Rapid_ManaRegen = 0;
    public int Debuff_LifeStruct = 0;
    /// <summary>
    /// This only work if no where in the code don't uses <see cref="NPC.HitModifiers.DisableCrit"/><br/>
    /// Check whenever or not the current hit is critical or not.
    /// </summary>
    public bool ModifyHit_Before_Crit = false;
    /// <summary>
    /// Use this if you want to make a series of item that shoot out all of the effect in the same timeline
    /// </summary>
    public int synchronize_Counter = 0;
    public int TemporaryLife = 0;
    public int TemporaryLife_Counter = 0;
    public int TemporaryLife_Limit = 0;
    public int TemporaryLife_CounterLimit = 120;
    public int TemporaryMana = 0;
    public int TemporaryMana_Counter = 0;
    public int TemporaryMana_Limit = 0;
    public int TemporaryMana_CounterLimit = 120;
    public int NPC_HitCount = 0;
    public float ItemRangeMultiplier = 1;

    public List<int> WhoAmI_Projectile = new();
    public float Chance_ToInstantKill = 0;
    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (LifeSteal_CoolDownCounter <= 0 && LifeSteal.ApplyTo(0) > 0)
        {
            int caculated = (int)Math.Ceiling((LifeSteal - 1).ApplyTo(hit.Damage));
            if (caculated > 0)
            {
                Player.Heal(caculated);
            }
            else
            {
                if (LifeSteal.Base > 0)
                {
                    Player.Heal((int)Math.Ceiling(LifeSteal.Base * LifeSteal.Multiplicative + LifeSteal.Flat));
                }
            }
            LifeSteal_CoolDownCounter = LifeSteal_CoolDown;
        }
    }
    public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
    {
        if (UpdateThorn.ApplyTo(1) > 0)
        {
            NPC.HitInfo newhitinfo = new();
            newhitinfo.Damage = (int)((UpdateThorn - 1).ApplyTo(hurtInfo.Damage) + UpdateThorn.ApplyTo(0));
            newhitinfo.Crit = false;
            newhitinfo.DamageType = DamageClass.Default;
            Player.StrikeNPCDirect(npc, newhitinfo);
            float distance = ThornAoE.ApplyTo(1);
            if (distance > 0)
            {
                Player.Center.LookForHostileNPC(out List<NPC> npclist, distance);
                foreach (var target in npclist)
                {
                    if (target.whoAmI == npc.whoAmI)
                    {
                        continue;
                    }
                    Player.StrikeNPCDirect(target, newhitinfo);
                }
            }
        }
    }
    public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers)
    {
        if (Chance_ToInstantKill > 0)
        {
            if (Main.rand.NextFloat() <= Chance_ToInstantKill)
            {
                modifiers.SetInstantKill();
                return;
            }
        }
        modifiers.SourceDamage = modifiers.SourceDamage.CombineWith(DirectItemDamage);
        if (AlwaysCritValue > 0)
        {
            modifiers.SetCrit();
        }
        else if (AlwaysCritValue < 0)
        {
            modifiers.DisableCrit();
        }
        modifiers.FinalDamage.Flat += target.lifeMax * PercentageDamage;
    }
    public StatModifier UpdateCritDamage = StatModifier.Default;
    public StatModifier Melee_CritDamage = StatModifier.Default;
    public StatModifier Range_CritDamage = StatModifier.Default;
    public StatModifier Magic_CritDamage = StatModifier.Default;
    public StatModifier Summon_CritDamage = StatModifier.Default;
    public StatModifier NonCriticalDamage = StatModifier.Default;
    public StatModifier Melee_NonCritDmg = StatModifier.Default;
    public StatModifier Range_NonCritDmg = StatModifier.Default;
    public StatModifier Magic_NonCritDmg = StatModifier.Default;
    public StatModifier Summon_NonCritDmg = StatModifier.Default;
    public StatModifier MeleeAtkSpeed = StatModifier.Default;
    public StatModifier RangeAtkSpeed = StatModifier.Default;
    public StatModifier MagicAtkSpeed = StatModifier.Default;
    public StatModifier SummonAtkSpeed = StatModifier.Default;
    public StatModifier PiercingDamage = StatModifier.Default;
    /// <summary>
    /// True damage will always deal damage to enemy regardless of defense or DR
    /// </summary>
    public StatModifier TrueDamage = StatModifier.Default;
    /// <summary>
    /// This percentage damage will always deal NPC% health as true damage
    /// </summary>
    public float PercentageDamage = 0;
    public float HealthDamage = 0;
    /// <summary>
    /// Use this to increase the amount of first strike player can hit on NPC
    /// </summary>
    public int HitCountIgnore = 0;
    public float TrueDamage_Melee = 0;
    public float TrueDamage_Range = 0;
    public float TrueDamage_Magic = 0;
    public float TrueDamage_Summon = 0;
    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        if (Chance_ToInstantKill > 0)
        {
            if (Main.rand.NextFloat() <= Chance_ToInstantKill)
            {
                modifiers.SetInstantKill();
                return;
            }
        }
        var item = Player.HeldItem;
        RoguelikeGlobalNPC global = target.GetGlobalNPC<RoguelikeGlobalNPC>();
        if (global.HitCount <= HitCountIgnore)
        {
            modifiers.SourceDamage = modifiers.SourceDamage.CombineWith(UpdateFullHPDamage);
        }
        if (global.Amount_CurrentDebuffInflicted > 0)
        {
            if (DebuffDamage.ApplyTo(1) != 1)
            {
                DebuffDamage *= 1 + global.Amount_CurrentDebuffInflicted * 0.1f;
                modifiers.SourceDamage.Base += DebuffDamage.ApplyTo(Player.GetWeaponDamage(item));
            }
        }
        modifiers.CritDamage = modifiers.CritDamage.CombineWith(UpdateCritDamage);
        modifiers.NonCritDamage = modifiers.NonCritDamage.CombineWith(NonCriticalDamage);

        if (modifiers.DamageType == DamageClass.Melee)
        {
            modifiers.CritDamage = modifiers.CritDamage.CombineWith(Melee_CritDamage);
            modifiers.NonCritDamage = modifiers.NonCritDamage.CombineWith(Melee_NonCritDmg);
            TrueDamage_Melee = Math.Clamp(TrueDamage_Melee, 0, 1f);
            TransferStatsModifier(ref modifiers.SourceDamage, ref modifiers.FinalDamage, TrueDamage_Melee);
        }
        else if (modifiers.DamageType == DamageClass.Ranged)
        {
            modifiers.CritDamage = modifiers.CritDamage.CombineWith(Range_CritDamage);
            modifiers.NonCritDamage = modifiers.NonCritDamage.CombineWith(Range_NonCritDmg);
            TrueDamage_Melee = Math.Clamp(TrueDamage_Range, 0, 1f);
            TransferStatsModifier(ref modifiers.SourceDamage, ref modifiers.FinalDamage, TrueDamage_Range);
        }
        else if (modifiers.DamageType == DamageClass.Magic)
        {
            modifiers.CritDamage = modifiers.CritDamage.CombineWith(Magic_CritDamage);
            modifiers.NonCritDamage = modifiers.NonCritDamage.CombineWith(Magic_NonCritDmg);
            TrueDamage_Melee = Math.Clamp(TrueDamage_Magic, 0, 1f);
            TransferStatsModifier(ref modifiers.SourceDamage, ref modifiers.FinalDamage, TrueDamage_Magic);
        }
        else if (modifiers.DamageType == DamageClass.Summon)
        {
            modifiers.CritDamage = modifiers.CritDamage.CombineWith(Summon_CritDamage);
            modifiers.NonCritDamage = modifiers.NonCritDamage.CombineWith(Summon_NonCritDmg);
            TrueDamage_Melee = Math.Clamp(TrueDamage_Summon, 0, 1f);
            TransferStatsModifier(ref modifiers.SourceDamage, ref modifiers.FinalDamage, TrueDamage_Summon);
        }
        modifiers.FlatBonusDamage += SummonTagDamage.ApplyTo(modifiers.FlatBonusDamage.Value) - modifiers.FlatBonusDamage.Value;

        modifiers.ModifyHitInfo += Modifiers_ModifyHitInfo;


        modifiers.FinalDamage = modifiers.FinalDamage.CombineWith(TrueDamage);

    }
    private void TransferStatsModifier(ref StatModifier stat1, ref StatModifier stat2, float percentage)
    {
        if (percentage >= 1)
        {
            stat2 = stat2.CombineWith(stat1);
            stat1 = StatModifier.Default - 1;
        }
        else
        {
            stat2 = new(stat2.Additive + stat1.Additive * percentage,
                stat2.Multiplicative + stat1.Multiplicative * percentage,
                stat2.Flat + stat1.Flat * percentage,
                stat2.Base + stat1.Base * percentage);
            percentage = 1 - percentage;
            stat1 = new(stat1.Additive * percentage,
                stat1.Multiplicative * percentage,
                stat1.Flat * percentage,
                stat1.Base * percentage);
        }
    }
    public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
    {
        int value = AlwaysCritValue;
        if (proj.TryGetGlobalProjectile(out RoguelikeGlobalProjectile globalProj))
        {
            value += globalProj.SetCrit;
        }
        if (value > 0)
        {
            modifiers.SetCrit();
        }
        else if (value < 0)
        {
            modifiers.DisableCrit();
        }
        if (!proj.minion && proj.penetrate > 1 || proj.penetrate == -1)
        {
            proj.damage = (int)PiercingDamage.ApplyTo(proj.damage);
        }
        if (!proj.minion && !proj.GetGlobalProjectile<RoguelikeGlobalProjectile>().IsFromMinion)
        {
            modifiers.FinalDamage.Flat += target.lifeMax * PercentageDamage;
        }
    }
    private void Modifiers_ModifyHitInfo(ref NPC.HitInfo info)
    {
        ModifyHit_Before_Crit = info.Crit;
        if (info.Crit)
        {
            ModifyHit_Before_Crit = true;
        }
    }
    public override bool FreeDodge(Player.HurtInfo info)
    {
        HasDodgeInThisInstance = info.Dodgeable;
        if (Main.rand.NextFloat() <= DodgeChance)
        {
            Player.immune = true;
            Player.AddImmuneTime(info.CooldownCounter, DodgeTimer);
            HasDodgeInThisInstance = true;
            return true;
        }
        return base.FreeDodge(info);
    }
    public float Rapid_CacheLife;
    public float Rapid_CacheMana;
    public bool ReviveCurse = false;

    public override void PostUpdate()
    {
        Rapid_CacheLife += Rapid_LifeRegen;
        Rapid_CacheMana += Rapid_ManaRegen;
        int life = (int)Rapid_CacheLife;
        int mana = (int)Rapid_CacheMana;
        Player.statLife = Math.Clamp(Player.statLife + life, 1, Player.statLifeMax2);
        Player.statMana = Math.Clamp(Player.statMana + mana, 0, Player.statManaMax2);
        Rapid_CacheLife -= life;
        Rapid_CacheMana -= mana;
    }
    public override void UpdateLifeRegen()
    {
        Player.lifeRegen = (int)UpdateHPRegen.ApplyTo(Player.lifeRegen);
        UpdateHPRegen = StatModifier.Default;
    }
    public void Set_TemporaryMana(int limit, int counterlimit)
    {
        TemporaryMana_Limit += limit;
        if (TemporaryMana_CounterLimit < counterlimit)
        {
            TemporaryMana_CounterLimit = counterlimit;
        }
    }
    public void Set_TemporaryLife(int limit, int counterlimit)
    {
        TemporaryLife_Limit += limit;
        if (TemporaryLife_CounterLimit < counterlimit)
        {
            TemporaryLife_CounterLimit = counterlimit;
        }
    }
    public StatModifier SummonTagDamage = StatModifier.Default;
    public float CurrentMinionAmount = 0;

    public int CappedHealthAmount = -1;
    /// <summary>
    /// Easy check to see did player just healed
    /// </summary>
    /// <returns></returns>
    public bool Check_Heal()
    {
        if (Healed)
        {
            Healed = false;
            return true;
        }
        return false;
    }
    /// <summary>
    /// This field is a easier way to check whenever a player has Healed, however you better refer to <see cref="Check_Heal"/>
    /// </summary>
    public bool Healed = false;

    public const short Default_RelicActivationCap = 10;
    public byte Healed_timeSinceLastHeal = 0;
    /// <summary>
    /// This text right here is a quick note on how to use this field<br/>
    /// <br/>
    /// If you are implementing a dodge mechanic and want that dodge mechanic to sync across the mod to enable special implemention of on dodge effect, then please add this in your <see cref="ModPlayer.FreeDodge(Player.HurtInfo)"/> or <see cref="ModPlayer.ConsumableDodge(Player.HurtInfo)"/> <br/>
    /// After that in <see cref="ModPlayer.PostUpdate"/> write your special effect dodge in the hook and add in this check
    /// </summary>
    public bool HasDodgeInThisInstance = false;
    public override void ResetEffects()
    {
        if (!Player.active)
        {
            return;
        }
        for (int i = WhoAmI_Projectile.Count - 1; i >= 0; i--)
        {
            int whoAmI = WhoAmI_Projectile[i];
            if (whoAmI < 0 || whoAmI >= Main.maxProjectiles)
            {
                WhoAmI_Projectile.RemoveAt(i);
                continue;
            }
            Projectile projectile = Main.projectile[whoAmI];
            if (projectile == null)
            {
                WhoAmI_Projectile.RemoveAt(i);
                continue;
            }
            if (!projectile.active || projectile.timeLeft <= 0)
            {
                WhoAmI_Projectile.RemoveAt(i);
                continue;
            }
        }
        if (Healed_timeSinceLastHeal == 0)
        {
            Healed = false;
        }
        else
        {
            Healed_timeSinceLastHeal = (byte)Math.Clamp(Healed_timeSinceLastHeal - 1, byte.MinValue, byte.MaxValue);
        }
        HasDodgeInThisInstance = false;
        if (!Player.immune)
        {
            Get_DidPlayerDodge = false;
        }
        CurrentMinionAmount = 0;
        for (int i = 0; i < Main.projectile.Length; i++)
        {
            if (Main.projectile[i].minion && Main.projectile[i].active)
            {
                CurrentMinionAmount += Main.projectile[i].minionSlots;
            }
        }
        synchronize_Counter = ModUtils.Safe_SwitchValue(synchronize_Counter, 216000);
        Player.moveSpeed = UpdateMovement.ApplyTo(Player.moveSpeed);
        Player.jumpSpeed = UpdateJumpBoost.ApplyTo(Player.jumpSpeed);
        Player.extraFall += (int)Player.jumpSpeed;
        Player.manaRegen = (int)UpdateManaRegen.ApplyTo(Player.manaRegen);
        Player.statDefense += (int)(UpdateDefenseBase.Base + UpdateDefenseBase.Flat);
        Player.statDefense.AdditiveBonus += UpdateDefenseBase.Additive - 1;
        Player.statDefense.FinalMultiplier *= UpdateDefenseBase.Multiplicative;
        Player.DefenseEffectiveness *= UpdateDefEff.ApplyTo(Player.DefenseEffectiveness.Value);

        TrueDamage_Melee = 0;
        TrueDamage_Range = 0;
        TrueDamage_Magic = 0;
        TrueDamage_Summon = 0;

        Player.maxMinions = (int)UpdateMinion.ApplyTo(Player.maxMinions);
        Player.maxTurrets = (int)UpdateSentry.ApplyTo(Player.maxTurrets);

        if (TemporaryLife > 0)
        {
            if (++TemporaryLife_Counter >= TemporaryLife_CounterLimit)
            {
                TemporaryLife--;
                TemporaryLife_Counter = 0;
            }
            TemporaryLife = Math.Clamp(TemporaryLife, 0, TemporaryLife_Limit);
            TemporaryLife_Limit = 0;
            TemporaryLife_CounterLimit = 0;
        }

        if (TemporaryMana > 0)
        {
            if (++TemporaryMana_Counter >= TemporaryMana_CounterLimit)
            {
                TemporaryMana--;
                TemporaryMana_Counter = 0;
            }
            TemporaryMana = Math.Clamp(TemporaryMana, 0, TemporaryMana_Limit);
            TemporaryMana_Limit = 0;
            TemporaryMana_CounterLimit = 0;
        }
        if (CappedHealthAmount == -1)
        {
            Player.statLifeMax2 = Math.Clamp((int)Math.Ceiling(UpdateHPMax.ApplyTo(Player.statLifeMax2) + TemporaryLife), 1, int.MaxValue);
        }
        else
        {
            Player.statLifeMax2 = Math.Clamp((int)Math.Ceiling(UpdateHPMax.ApplyTo(Player.statLifeMax2) + TemporaryLife), 1, CappedHealthAmount);
        }
        CappedHealthAmount = -1;
        Player.statManaMax2 = Math.Clamp((int)UpdateManaMax.ApplyTo(Player.statManaMax2) + TemporaryMana, 1, int.MaxValue);

        UpdateCritDamage = StatModifier.Default;
        Melee_CritDamage = StatModifier.Default;
        Range_CritDamage = StatModifier.Default;
        Magic_CritDamage = StatModifier.Default;
        Summon_CritDamage = StatModifier.Default;

        NonCriticalDamage = StatModifier.Default;
        Melee_NonCritDmg = StatModifier.Default;
        Range_NonCritDmg = StatModifier.Default;
        Magic_NonCritDmg = StatModifier.Default;
        Summon_NonCritDmg = StatModifier.Default;
        SummonTagDamage = StatModifier.Default;

        MeleeAtkSpeed = StatModifier.Default;
        RangeAtkSpeed = StatModifier.Default;
        MagicAtkSpeed = StatModifier.Default;
        SummonAtkSpeed = StatModifier.Default;

        UpdateFullHPDamage = StatModifier.Default;
        UpdateMinion = StatModifier.Default;
        UpdateSentry = StatModifier.Default;
        UpdateMovement = StatModifier.Default;
        UpdateJumpBoost = StatModifier.Default;
        UpdateHPMax = StatModifier.Default;
        UpdateManaMax = StatModifier.Default;
        UpdateManaRegen = StatModifier.Default;
        UpdateDefenseBase = StatModifier.Default;
        UpdateDefEff = StatModifier.Default;
        ThornAoE = StatModifier.Default - 1;
        UpdateThorn = StatModifier.Default;
        DebuffTime = StatModifier.Default;
        BuffTime = StatModifier.Default;
        DebuffBuffTime = StatModifier.Default;
        ShieldEffectiveness = StatModifier.Default;
        ShieldHealth = StatModifier.Default;
        AttackSpeed = StatModifier.Default;
        HealEffectiveness = StatModifier.Default;
        DebuffDamage = StatModifier.Default - 1;
        SynergyDamage = StatModifier.Default;
        Iframe = StatModifier.Default;
        LifeSteal = StatModifier.Default;
        SkillDuration = StatModifier.Default;
        DirectItemDamage = StatModifier.Default;
        TakenDamage = StatModifier.Default;
        OnKillHealing = StatModifier.Default - 1;
        PiercingDamage = StatModifier.Default;
        WingUpTime = StatModifier.Default;
        DodgeChance = 0;
        DodgeTimer = 44;
        successfullyKillNPCcount = 0;
        LifeSteal_CoolDown = 60;
        Chance_ToInstantKill = 0;
        LifeSteal_CoolDownCounter = ModUtils.CountDown(LifeSteal_CoolDownCounter);
        ModifyHit_Before_Crit = false;
        Rapid_LifeRegen = 0;
        Rapid_ManaRegen = 0;
        ItemRangeMultiplier = 1;

        Reset_ShootRequest();
        ScatterShot = 0;


        PercentageDamage = 0;
        HealthDamage = 0;
        TrueDamage = StatModifier.Default;

        AlwaysCritValue = 0;


        Hostile_ProjectileVelocityAddition = 0;

        if (list_AddBuff == null)
        {
            list_AddBuff = new();
        }
        else
        {
            list_AddBuff.Clear();
        }
    }
    /// <summary>
    /// This value will do a smarter handling of whenever or not should a critical strike be guaranteed or disable<br/>
    /// If this value is <![CDATA[>]]> 0 then the hit will always be critical<br/>
    /// If this value is <![CDATA[<]]> 0 then the hit will never be critical<br/>
    /// If this value is = 0 then the hit will use vanilla critical hit calculation<br/>
    /// </summary>
    public short AlwaysCritValue = 0;
    public override float UseSpeedMultiplier(Item item)
    {
        float useSpeed = base.UseSpeedMultiplier(item);
        StatModifier global = AttackSpeed;
        if (item.DamageType == DamageClass.Melee)
        {
            global = AttackSpeed.CombineWith(MeleeAtkSpeed);
        }
        else if (item.DamageType == DamageClass.Ranged)
        {
            global = AttackSpeed.CombineWith(RangeAtkSpeed);
        }
        else if (item.DamageType == DamageClass.Magic)
        {
            global = AttackSpeed.CombineWith(MagicAtkSpeed);
        }
        else if (item.DamageType == DamageClass.Summon)
        {
            global = AttackSpeed.CombineWith(SummonAtkSpeed);
        }
        return MathF.Round(global.ApplyTo(useSpeed), 2);
    }
    public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
    {
        modifiers.SourceDamage = modifiers.SourceDamage.CombineWith(TakenDamage);
    }
    public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
    {
        modifiers.SourceDamage = modifiers.SourceDamage.CombineWith(TakenDamage);
    }

    public int successfullyKillNPCcount = 0;
    public int request_ShootExtra { get; private set; } = 0;
    public int request_ShootSpreadExtra { get; private set; } = 0;
    public float request_AngleSpread { get; private set; } = 0;
    public float request_VelocityChange { get; private set; } = 0;
    public int ScatterShot = 0;
    public void Request_ShootExtra(int extra, float angle)
    {
        request_ShootExtra += extra;
        request_VelocityChange += angle;
    }
    public void Request_ShootSpreadExtra(int extra, float angle)
    {
        request_ShootSpreadExtra += extra;
        request_AngleSpread += angle;
    }
    public void Reset_ShootRequest()
    {
        request_AngleSpread = 0;
        request_VelocityChange = 0;
        request_ShootSpreadExtra = 0;
        request_ShootExtra = 0;
    }
    public bool Hide = false;
    public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
    {
        if (Hide)
        {
            Hide = false;
            drawInfo.hideEntirePlayer = true;
            drawInfo.stealth = 1f;
            drawInfo.colorDisplayDollSkin = drawInfo.legsGlowColor = drawInfo.armGlowColor = drawInfo.bodyGlowColor = drawInfo.headGlowColor = drawInfo.colorLegs = drawInfo.colorShoes = drawInfo.colorPants = drawInfo.colorUnderShirt = drawInfo.colorShirt = drawInfo.colorBodySkin = drawInfo.colorHead = drawInfo.colorHair = drawInfo.colorEyes = drawInfo.colorEyeWhites = drawInfo.colorArmorLegs = drawInfo.colorArmorBody = drawInfo.colorArmorHead = Color.Transparent;
            drawInfo.itemColor = Color.Transparent;
            Player.immuneAlpha = 255;
        }
    }
    public List<On_AddBuff_Type> list_AddBuff = new();
}
public class PlayerStatsHandle_GlobalNPC : GlobalNPC
{
    public override void OnKill(NPC npc)
    {
        int playerIndex = npc.lastInteraction;
        if (!Main.player[playerIndex].active || Main.player[playerIndex].dead)
        {
            playerIndex = npc.FindClosestPlayer();
        }
        var player = Main.player[playerIndex];
        StatModifier modifier = player.ModPlayerStats().OnKillHealing;
        float healamount = modifier.ApplyTo(1);
        if (modifier.ApplyTo(1) > 0)
        {
            player.Heal((int)healamount);
        }
    }
}
public class PlayerStatsHandleSystem : ModSystem
{
    public override void Load()
    {
        On_NPC.AddBuff += HookBuffTimeModify;
        On_Player.AddBuff += IncreasesPlayerBuffTime;
        On_Player.Heal += On_Player_Heal;
        On_Player.AddImmuneTime += On_Player_AddImmuneTime;
        On_Projectile.NewProjectile_IEntitySource_Vector2_Vector2_int_int_float_int_float_float_float += On_Projectile_NewProjectile_IEntitySource_Vector2_Vector2_int_int_float_int_float_float_float;
        On_Projectile.NewProjectile_IEntitySource_float_float_float_float_int_int_float_int_float_float_float += On_Projectile_NewProjectile_IEntitySource_float_float_float_float_int_int_float_int_float_float_float;
        On_Projectile.NewProjectileDirect += On_Projectile_NewProjectileDirect;
        On_Player.GiveImmuneTimeForCollisionAttack += On_Player_GiveImmuneTimeForCollisionAttack;
        On_Player.SetImmuneTimeForAllTypes += On_Player_SetImmuneTimeForAllTypes;
        On_Player.GetItemGrabRange += On_Player_GetItemGrabRange;
        On_NPC.HitModifiers.GetDamage += HitModifiers_GetDamage;
        On_Player.GetWingStats += On_Player_GetWingStats;
        On_Player.StrikeNPCDirect += On_Player_StrikeNPCDirect;
    }
    private void On_Player_StrikeNPCDirect(On_Player.orig_StrikeNPCDirect orig, Player self, NPC npc, NPC.HitInfo hit)
    {
        if (npc.boss)
        {
            hit.Knockback = 0;
        }
        orig(self, npc, hit);
    }

    private WingStats On_Player_GetWingStats(On_Player.orig_GetWingStats orig, Player self, int wingID)
    {
        if (self.TryGetModPlayer(out PlayerStatsHandle modplayer))
        {
            WingStats statsSimulated = orig(self, wingID);
            statsSimulated.FlyTime = (int)modplayer.WingUpTime.ApplyTo(statsSimulated.FlyTime);
            return statsSimulated;
        }
        return orig(self, wingID);
    }

    private int HitModifiers_GetDamage(On_NPC.HitModifiers.orig_GetDamage orig, ref NPC.HitModifiers self, float baseDamage, bool crit, bool damageVariation, float luck)
    {
        int fixedDamage = 0;
        int damage = orig(ref self, baseDamage, crit, damageVariation, luck) + fixedDamage;
        return damage;
    }

    private int On_Player_GetItemGrabRange(On_Player.orig_GetItemGrabRange orig, Player self, Item item)
    {
        int itemRange = orig(self, item);
        if (self.TryGetModPlayer(out PlayerStatsHandle modplayer))
        {
            return (int)(itemRange * modplayer.ItemRangeMultiplier);
        }
        else
        {
            return itemRange;
        }
    }

    private void On_Player_SetImmuneTimeForAllTypes(On_Player.orig_SetImmuneTimeForAllTypes orig, Player self, int time)
    {
        if (self.TryGetModPlayer(out PlayerStatsHandle modplayer))
        {
            orig(self, (int)(modplayer.Iframe - 1).ApplyTo(time) + time);
        }
        else
        {
            orig(self, time);
        }
    }

    private void On_Player_GiveImmuneTimeForCollisionAttack(On_Player.orig_GiveImmuneTimeForCollisionAttack orig, Player self, int time)
    {
        if (self.TryGetModPlayer(out PlayerStatsHandle modplayer))
        {
            orig(self, (int)(modplayer.Iframe - 1).ApplyTo(time) + time);
        }
        else
        {
            orig(self, time);
        }
    }

    private void On_Player_AddImmuneTime(On_Player.orig_AddImmuneTime orig, Player self, int cooldownCounterId, int immuneTime)
    {
        if (self.TryGetModPlayer(out PlayerStatsHandle modplayer))
        {
            orig(self, cooldownCounterId, (int)(modplayer.Iframe - 1).ApplyTo(immuneTime) + immuneTime);
        }
        else
        {
            orig(self, cooldownCounterId, immuneTime);
        }
    }
    // Do not uses this, the information is discard right after used !
    private On_Projectile.orig_NewProjectileDirect origDirect = null;
    private On_Projectile.orig_NewProjectile_IEntitySource_float_float_float_float_int_int_float_int_float_float_float origOld = null;
    private On_Projectile.orig_NewProjectile_IEntitySource_Vector2_Vector2_int_int_float_int_float_float_float origNew = null;
    private Projectile On_Projectile_NewProjectileDirect(On_Projectile.orig_NewProjectileDirect orig, IEntitySource spawnSource, Vector2 position, Vector2 velocity, int type, int damage, float knockback, int owner, float ai0, float ai1, float ai2)
    {
        if (owner < 0 || owner > 255)
        {
            return orig(spawnSource, position, velocity, type, damage, knockback, owner, ai0, ai1, ai2);
        }
        var player = Main.player[owner];
        origDirect = orig;
        var projectile = orig(spawnSource, position, velocity, type, damage, knockback, owner, ai0, ai1, ai2);
        Extra_SpecialMechanic(player, projectile);
        origDirect = null;
        return projectile;
    }

    private int On_Projectile_NewProjectile_IEntitySource_float_float_float_float_int_int_float_int_float_float_float(On_Projectile.orig_NewProjectile_IEntitySource_float_float_float_float_int_int_float_int_float_float_float orig, IEntitySource spawnSource, float X, float Y, float SpeedX, float SpeedY, int Type, int Damage, float KnockBack, int Owner, float ai0, float ai1, float ai2)
    {
        if (Owner < 0 || Owner > 255)
        {
            return orig(spawnSource, X, Y, SpeedX, SpeedY, Type, Damage, KnockBack, Owner, ai0, ai1, ai2);
        }
        var player = Main.player[Owner];
        origOld = orig;
        int proj = orig(spawnSource, X, Y, SpeedX, SpeedY, Type, Damage, KnockBack, Owner, ai0, ai1, ai2);
        var projectile = Main.projectile[proj];
        Extra_SpecialMechanic(player, projectile);
        origOld = null;
        return proj;
    }

    private int On_Projectile_NewProjectile_IEntitySource_Vector2_Vector2_int_int_float_int_float_float_float(On_Projectile.orig_NewProjectile_IEntitySource_Vector2_Vector2_int_int_float_int_float_float_float orig,
        IEntitySource spawnSource, Vector2 position, Vector2 velocity, int Type, int Damage, float KnockBack, int Owner, float ai0, float ai1, float ai2)
    {
        if (Owner < 0 || Owner > 255)
        {
            return orig(spawnSource, position, velocity, Type, Damage, KnockBack, Owner, ai0, ai1, ai2);
        }
        var player = Main.player[Owner];
        origNew = orig;
        int proj = orig(spawnSource, position, velocity, Type, Damage, KnockBack, Owner, ai0, ai1, ai2);
        var projectile = Main.projectile[proj];
        Extra_SpecialMechanic(player, projectile);
        origNew = null;
        return proj;
    }
    private Projectile Copy_NewProjectile(Projectile projectile, string extraContext)
    {
        if (origDirect != null)
        {
            return origDirect(projectile.GetSource_FromThis(extraContext), projectile.position, projectile.velocity, projectile.type, projectile.damage, projectile.knockBack, projectile.owner, projectile.ai[0], projectile.ai[1], projectile.ai[2]);
        }
        else if (origNew != null)
        {
            return Main.projectile[origNew(projectile.GetSource_FromThis(extraContext), projectile.position, projectile.velocity, projectile.type, projectile.damage, projectile.knockBack, projectile.owner, projectile.ai[0], projectile.ai[1], projectile.ai[2])];
        }
        else if (origOld != null)
        {
            return Main.projectile[origOld(projectile.GetSource_FromThis(extraContext), projectile.position.X, projectile.position.Y, projectile.velocity.X, projectile.velocity.Y, projectile.type, projectile.damage, projectile.knockBack, projectile.owner, projectile.ai[0], projectile.ai[1], projectile.ai[2])];
        }
        else
        {
            return null;
        }
    }

    private void Extra_SpecialMechanic(Player player, Projectile projectile)
    {
        RoguelikeGlobalProjectile globalhandle;
        if (projectile.TryGetGlobalProjectile(out RoguelikeGlobalProjectile global))
        {
            globalhandle = global;
        }
        else
        {
            return;
        }
        if (globalhandle.IsASubProjectile)
        {
            return;
        }
        PlayerStatsHandle handle;
        if (player.TryGetModPlayer(out PlayerStatsHandle hand))
        {
            handle = hand;
        }
        else
        {
            return;
        }
        globalhandle.OnKill_ScatterShot += handle.ScatterShot;
        int shootExtra = handle.request_ShootExtra;
        int shootSpread = handle.request_ShootSpreadExtra;
        float angleSpread = handle.request_AngleSpread;
        float angleChange = handle.request_VelocityChange;
        if (!projectile.Check_ItemTypeSource(player.HeldItem.type))
        {
            return;
        }
        if (shootExtra > 0)
        {
            for (int i = 0; i < shootExtra; i++)
            {
                var proj = Copy_NewProjectile(projectile, "subProj");
                if (proj == null)
                {
                    break;
                }
                proj.velocity = proj.velocity.Vector2RotateByRandom(angleChange);
                proj.GetGlobalProjectile<RoguelikeGlobalProjectile>().OnKill_ScatterShot += handle.ScatterShot;
            }
        }
        if (shootSpread > 1)
        {
            for (int i = 0; i < shootSpread; i++)
            {
                var proj = Copy_NewProjectile(projectile, "subProj");
                if (proj == null)
                {
                    break;
                }
                proj.velocity = proj.velocity.Vector2DistributeEvenlyPlus(shootSpread, angleSpread, i);
                proj.GetGlobalProjectile<RoguelikeGlobalProjectile>().OnKill_ScatterShot += handle.ScatterShot;
            }
        }
    }
    private void On_Player_Heal(On_Player.orig_Heal orig, Player self, int amount)
    {
        if (self.TryGetModPlayer(out PlayerStatsHandle modplayer))
        {
            modplayer.Healed = true;
            modplayer.Healed_timeSinceLastHeal = 60;
            orig(self, (int)modplayer.HealEffectiveness.ApplyTo(amount));
        }
        else
        {
            orig(self, amount);
        }
    }

    private void IncreasesPlayerBuffTime(On_Player.orig_AddBuff orig, Player self, int type, int timeToAdd, bool quiet, bool foodHack)
    {
        if (self.TryGetModPlayer(out PlayerStatsHandle modplayer))
        {
            bool CanBuffBeAdded = true;
            foreach (var addbuff in modplayer.list_AddBuff)
            {
                addbuff.Modify_OnAdded(self, ref type, ref timeToAdd);
                if (addbuff.DenyAdding(self, type, timeToAdd))
                {
                    CanBuffBeAdded = false;
                }
            }
            if (CanBuffBeAdded)
            {
                if (!Main.debuff[type])
                {
                    orig(self, type, (int)modplayer.BuffTime.ApplyTo(timeToAdd), quiet, foodHack);
                }
                else
                {
                    orig(self, type, timeToAdd, quiet, foodHack);
                }
            }
        }
        else
        {
            orig(self, type, timeToAdd, quiet, foodHack);
        }
    }

    private void HookBuffTimeModify(On_NPC.orig_AddBuff orig, NPC self, int type, int time, bool quiet)
    {
        var player = Main.player[self.lastInteraction];
        if (player.TryGetModPlayer(out PlayerStatsHandle modplayer))
        {
            bool CanBuffBeAdded = true;
            foreach (var addbuff in modplayer.list_AddBuff)
            {
                addbuff.Modify_OnAdded(self, ref type, ref time);
                if (addbuff.DenyAdding(self, type, time))
                {
                    CanBuffBeAdded = false;
                }
            }
            if (CanBuffBeAdded)
            {
                orig(self, type, (int)modplayer.DebuffTime.ApplyTo(time), quiet);
            }
        }
        else
        {
            orig(self, type, time, quiet);
        }
    }
}
public class PlayerAddBuff_System : ModSystem
{
    private static List<On_AddBuff_Type> _modify = new();
    public static int TotalCount => _modify.Count;
    public static short Register(On_AddBuff_Type skill)
    {
        if (_modify == null)
        {
            _modify = new();
        }
        ModTypeLookup<On_AddBuff_Type>.Register(skill);
        _modify.Add(skill);
        return (short)(_modify.Count - 1);
    }
    public static On_AddBuff_Type Get_Modify(int type)
    {
        return type >= 0 && type < _modify.Count ? _modify[type] : null;
    }
    public override void Unload()
    {
        _modify = null;
    }
}
//Developer should handler the below code in their own modplayer.
public abstract class On_AddBuff_Type : ModType
{
    short Type = 0;
    public static short Get_ModifyType<T>() where T : On_AddBuff_Type => ModContent.GetInstance<T>().Type;
    #region sealing basic hook 
    protected sealed override void Register()
    {
        Type = PlayerAddBuff_System.Register(this);
    }
    public override sealed void SetupContent()
    {
        base.SetupContent();
    }
    public override sealed void Load() { }
    public override sealed bool Equals(object obj)
    {
        return base.Equals(obj);
    }
    public override sealed void SetStaticDefaults()
    {
        base.SetStaticDefaults();
    }
    public override sealed bool IsLoadingEnabled(Mod mod)
    {
        return base.IsLoadingEnabled(mod);
    }
    public override sealed int GetHashCode()
    {
        return base.GetHashCode();
    }
    public override sealed void Unload()
    {
        base.Unload();
    }
    public override sealed string ToString()
    {
        return base.ToString();
    }
    public override sealed string Name => base.Name;
    #endregion
    public virtual void Modify_OnAdded(Player player, ref int type, ref int Time)
    {

    }
    public virtual bool DenyAdding(Player player, int type, int Time)
    {
        return false;
    }
    public virtual void Modify_OnAdded(NPC player, ref int type, ref int Time)
    {

    }
    public virtual bool DenyAdding(NPC player, int type, int Time)
    {
        return false;
    }
}