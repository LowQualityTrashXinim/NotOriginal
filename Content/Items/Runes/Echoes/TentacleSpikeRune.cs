using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Runes.Echoes
{
	/// <summary>Echo of the Tentacle Spike: Hits have a 30% chance to inflict bleeding.</summary>
	public class TentacleSpikeRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.TentacleSpike;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			p.GetArmorPenetration(DamageClass.Generic) += 5;
		}

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Roll(0.3f)) target.AddBuff(BuffID.Bleeding, 240);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddRecipeGroup("NotOriginal:EvilChunk", 4).AddTile<RuneEtcher>().Register();
		}
	}
}
