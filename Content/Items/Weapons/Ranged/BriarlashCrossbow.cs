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
	/// <summary>Bow. If a solid tile lies within 3 tiles behind the target (along the arrow's path), a non-boss is pinned and the hit deals +50%.</summary>
	public class BriarlashCrossbow : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(32, 30, AmmoID.Arrow, 12f, ItemRarityID.Orange, Item.sellPrice(gold: 2), SoundID.Item102, 46, 26);

		private static bool WallBehind(Projectile p, NPC target) {
			Vector2 dir = p.velocity.SafeNormalize(Vector2.UnitX);
			for (int i = 1; i <= 3; i++) {
				Point t = (target.Center + dir * (target.width / 2f + i * 16f)).ToTileCoordinates();
				if (WorldGen.SolidTile(t.X, t.Y)) {
					return true;
				}
			}
			return false;
		}

		public void AmmoModifyHit(Projectile p, NPC target, ref NPC.HitModifiers modifiers) {
			if (WallBehind(p, target)) {
				modifiers.SourceDamage *= 1.5f;
				if (!target.boss) {
					Wave7NPC.Of(target).frozen = 60;
				}
				for (int i = 0; i < 8; i++) {
					Dust.NewDustDirect(target.position, target.width, target.height, DustID.JungleGrass, 0, 0, 0, default, 1.2f);
				}
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(12).AddTile(TileID.Anvils).Register();
		}
	}
}
