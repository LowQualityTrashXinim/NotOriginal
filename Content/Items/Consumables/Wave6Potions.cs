using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Buffs
{
	public abstract class W6PotionBuff : ModBuff
	{
		public override void Update(Player player, ref int buffIndex) => Apply(player.GetModPlayer<Wave6Player>());

		protected abstract void Apply(Wave6Player p);
	}

	public class KindredBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.kindred = true;
	}

	public class StaticBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.staticCharge = true;
	}

	public class PinataBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.pinata = true;
	}

	public class LastBreathBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.lastBreath = true;
	}

	public class GamblerBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.gambler = true;
	}

	public class VampireBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.vampire = true;
	}

	public class ChillAuraBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.chillAura = true;
	}

	public class GuardBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.guard = true;
	}

	public class HomingBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.homing = true;
	}

	public class BloodlustBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.bloodlust = true;
	}

	public class ProspectorBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.prospector = true;
	}

	public class LuminaBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.lumina = true;
	}

	public class StormcallBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.stormcall = true;
	}

	public class AnglersLuckBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.anglersLuck = true;
	}

	public class ReboundBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.rebound = true;
	}

	public class EchoBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.echo = true;
	}

	public class QuickdrawBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.quickdraw = true;
	}

	public class SpiteBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.spite = true;
	}

	public class GaleBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.gale = true;
	}

	public class FuseBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.fuse = true;
	}
}

namespace NotOriginal.Content.Items.Consumables
{
	public class KindredPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<KindredBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Blue;
		protected override Color[] DrinkColors => new[] { new Color(120, 200, 120), new Color(90, 150, 90), new Color(60, 100, 60) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom).AddIngredient<Heartwood>().AddTile(TileID.Bottles).Register();
		}
	}

	public class StaticPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<StaticBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(140, 230, 255), new Color(105, 172, 191), new Color(70, 115, 127) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot).AddIngredient<GlowcapFiber>().AddTile(TileID.Bottles).Register();
		}
	}

	public class PinataPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<PinataBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Blue;
		protected override Color[] DrinkColors => new[] { new Color(255, 170, 60), new Color(191, 127, 45), new Color(127, 85, 30) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom).AddIngredient<Heartwood>().AddTile(TileID.Bottles).Register();
		}
	}

	public class LastBreathPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<LastBreathBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Orange;
		protected override Color[] DrinkColors => new[] { new Color(255, 90, 40), new Color(191, 67, 30), new Color(127, 45, 20) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom).AddIngredient<EmberBronze>().AddTile(TileID.Bottles).Register();
		}
	}

	public class GamblerPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<GamblerBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(230, 200, 90), new Color(172, 150, 67), new Color(115, 100, 45) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf).AddIngredient<MirageSilk>().AddTile(TileID.Bottles).Register();
		}
	}

	public class VampirePotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<VampireBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;
		protected override Color[] DrinkColors => new[] { new Color(180, 30, 50), new Color(135, 22, 37), new Color(90, 15, 25) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed).AddIngredient<SirenScale>().AddTile(TileID.Bottles).Register();
		}
	}

	public class ChillAuraPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<ChillAuraBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;
		protected override Color[] DrinkColors => new[] { new Color(160, 220, 255), new Color(120, 165, 191), new Color(80, 110, 127) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Shiverthorn).AddIngredient<RimeShard>().AddTile(TileID.Bottles).Register();
		}
	}

	public class GuardPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<GuardBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Orange;
		protected override Color[] DrinkColors => new[] { new Color(150, 160, 180), new Color(112, 120, 135), new Color(75, 80, 90) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom).AddIngredient<Thornhide>().AddTile(TileID.Bottles).Register();
		}
	}

	public class HomingPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<HomingBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;
		protected override Color[] DrinkColors => new[] { new Color(170, 140, 255), new Color(127, 105, 191), new Color(85, 70, 127) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow).AddIngredient<EchoCrystal>().AddTile(TileID.Bottles).Register();
		}
	}

	public class BloodlustPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<BloodlustBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Lime;
		protected override Color[] DrinkColors => new[] { new Color(200, 20, 40), new Color(150, 15, 30), new Color(100, 10, 20) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed).AddIngredient<BloomCore>().AddTile(TileID.Bottles).Register();
		}
	}

	public class ProspectorPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<ProspectorBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(200, 150, 80), new Color(150, 112, 60), new Color(100, 75, 40) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot).AddIngredient<Loamhide>().AddTile(TileID.Bottles).Register();
		}
	}

	public class LuminaPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<LuminaBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Blue;
		protected override Color[] DrinkColors => new[] { new Color(255, 250, 200), new Color(191, 187, 150), new Color(127, 125, 100) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom).AddIngredient<WispWax>().AddTile(TileID.Bottles).Register();
		}
	}

	public class StormcallPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<StormcallBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;
		protected override Color[] DrinkColors => new[] { new Color(120, 170, 255), new Color(90, 127, 191), new Color(60, 85, 127) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf).AddIngredient<SirenScale>().AddTile(TileID.Bottles).Register();
		}
	}

	public class AnglersLuckPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<AnglersLuckBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Blue;
		protected override Color[] DrinkColors => new[] { new Color(90, 200, 230), new Color(67, 150, 172), new Color(45, 100, 115) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf).AddIngredient<Heartwood>().AddTile(TileID.Bottles).Register();
		}
	}

	public class ReboundPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<ReboundBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(200, 200, 220), new Color(150, 150, 165), new Color(100, 100, 110) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Shiverthorn).AddIngredient<WispWax>().AddTile(TileID.Bottles).Register();
		}
	}

	public class EchoPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<EchoBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;
		protected override Color[] DrinkColors => new[] { new Color(190, 170, 255), new Color(142, 127, 191), new Color(95, 85, 127) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow).AddIngredient<CogAlloy>().AddTile(TileID.Bottles).Register();
		}
	}

	public class QuickdrawPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<QuickdrawBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;
		protected override Color[] DrinkColors => new[] { new Color(230, 230, 240), new Color(172, 172, 180), new Color(115, 115, 120) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot).AddIngredient<ValorShard>().AddTile(TileID.Bottles).Register();
		}
	}

	public class SpitePotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<SpiteBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Lime;
		protected override Color[] DrinkColors => new[] { new Color(120, 20, 60), new Color(90, 15, 45), new Color(60, 10, 30) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed).AddIngredient<BloomCore>().AddTile(TileID.Bottles).Register();
		}
	}

	public class GalePotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<GaleBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(200, 240, 255), new Color(150, 180, 191), new Color(100, 120, 127) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf).AddIngredient<MirageSilk>().AddTile(TileID.Bottles).Register();
		}
	}

	public class FusePotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<FuseBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override Color[] DrinkColors => new[] { new Color(255, 140, 40), new Color(191, 105, 30), new Color(127, 70, 20) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom).AddIngredient<PharaohsGilt>().AddTile(TileID.Bottles).Register();
		}
	}
}
