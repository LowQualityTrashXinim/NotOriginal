using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Common.Templates
{
	/// <summary>A combat potion: drinks like a vanilla buff potion and gives its <see cref="CombatPotionBuff"/>.</summary>
	public abstract class CombatPotion : ModItem
	{
		/// <summary>The buff type, ModContent.BuffType&lt;...&gt;().</summary>
		protected abstract int Buff { get; }
		protected abstract int Minutes { get; }
		protected virtual int Rarity => ItemRarityID.Blue;

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 20;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 28;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.useTurn = true;
			Item.UseSound = SoundID.Item3;
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.rare = Rarity;
			Item.value = Item.sellPrice(silver: Rarity switch { <= 1 => 2, <= 3 => 4, <= 6 => 10, _ => 25 });
			Item.buffType = Buff;
			Item.buffTime = Minutes * 3600;
		}
	}

	/// <summary>The buff of a <see cref="CombatPotion"/>. Effects go through the stat system and <see cref="CombatPotionPlayer"/>.</summary>
	public abstract class CombatPotionBuff : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = false;
			Main.buffNoSave[Type] = false;
		}

		public override void Update(Player player, ref int buffIndex) => Apply(player, player.ModPlayerStats(), player.GetModPlayer<CombatPotionPlayer>());

		protected abstract void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp);
	}
}

namespace NotOriginal.Common.Players
{
	/// <summary>The potion effects the stat system has no field for: debuffs on hit and bonus damage to weakened enemies.</summary>
	public class CombatPotionPlayer : ModPlayer
	{
		public readonly List<(int buff, int time)> onHit = new();
		/// <summary>Extra damage against enemies below 30% life.</summary>
		public float lowLifeBonus;

		public override void ResetEffects() {
			onHit.Clear();
			lowLifeBonus = 0f;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			if (lowLifeBonus > 0f && target.life < target.lifeMax * 0.3f) modifiers.SourceDamage += lowLifeBonus;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			foreach (var (buff, time) in onHit) target.AddBuff(buff, time);
		}
	}
}
