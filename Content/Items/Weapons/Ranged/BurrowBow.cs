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
	/// <summary>Bow. An arrow that hits a tile vanishes and re-emerges under the nearest enemy within 30 tiles, flying straight up.</summary>
	public class BurrowBow : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(16, 24, AmmoID.Arrow, 8f, ItemRarityID.Blue, Item.sellPrice(silver: 70), SoundID.Item5, 22, 40);

		public bool AmmoTileCollide(Projectile p, Vector2 oldVelocity) {
			Wave7AmmoProjectile g = Wave7AmmoProjectile.Of(p);
			if (g.generation > 0) {
				return true;
			}
			NPC t = TargetingHelper.ClosestTarget(p.Center, 480f);
			if (t == null || !WorldHelper.TryFindGround(t.Center.X, t.Bottom.Y, out float gy)) {
				return true;
			}
			for (int i = 0; i < 10; i++) {
				Dust.NewDustDirect(p.position, p.width, p.height, DustID.Dirt, 0, -2f);
			}
			g.generation = 1;
			p.Center = new Vector2(t.Center.X, gy + 6f);
			p.velocity = new Vector2(0, -Math.Max(10f, oldVelocity.Length()));
			p.tileCollide = false;
			p.timeLeft = 40;
			p.netUpdate = true;
			for (int i = 0; i < 10; i++) {
				Dust.NewDustDirect(p.position, p.width, p.height, DustID.Dirt, 0, -4f);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(10).AddTile(TileID.Anvils).Register();
		}
	}
}
