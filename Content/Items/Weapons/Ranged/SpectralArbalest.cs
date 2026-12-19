using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Bow. Arrows ignore tiles and home gently.</summary>
	public class SpectralArbalest : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(94, 20, AmmoID.Arrow, 12f, ItemRarityID.Cyan, Item.sellPrice(gold: 6), SoundID.Item102, 50, 28);

		public void AmmoAI(Projectile p) {
			p.tileCollide = false;
			if (p.timeLeft > 300) {
				p.timeLeft = 300;
			}
			p.alpha = 100;
			NPC t = TargetingHelper.ClosestTarget(p.Center, 360f);
			if (t != null) {
				float speed = p.velocity.Length();
				p.velocity = Vector2.Lerp(p.velocity, (t.Center - p.Center).SafeNormalize(Vector2.Zero) * speed, 0.05f);
			}
			if (Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(p.Center, DustID.DungeonSpirit, Vector2.Zero, 100, default, 0.9f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EldritchSigil>(4).AddIngredient(ItemID.Ectoplasm, 12).AddIngredient(ItemID.SoulofFright, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
