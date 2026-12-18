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
	/// <summary>Bow. Hits annotate (5 s). Hitting an already-annotated enemy also fires an ink bolt (70%) at the nearest other annotated enemy.</summary>
	public class MarginaliaCrossbow : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(62, 22, AmmoID.Arrow, 13f, ItemRarityID.Yellow, Item.sellPrice(gold: 6), SoundID.Item102, 46, 26);

		public void AmmoHit(Projectile p, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(target);
			bool was = m.annotated > 0;
			m.annotated = 300;
			if (!was || p.owner != Main.myPlayer) {
				return;
			}
			NPC best = null;
			float bestD = 700f;
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.whoAmI != target.whoAmI && n.CanBeChasedBy() && Wave7NPC.Of(n).annotated > 0 && n.Distance(target.Center) < bestD) {
					best = n;
					bestD = n.Distance(target.Center);
				}
			}
			if (best != null) {
				W6Shoot.Bolt(p.GetSource_FromThis(), target.Center, (best.Center - target.Center).SafeNormalize(Vector2.UnitX) * 14f, p.damage * 7 / 10, 0f, p.owner, 11, 1);
			}
		}

		public override void HoldItem(Player player) {
			if (Main.rand.NextBool(4)) {
				foreach (NPC n in Main.ActiveNPCs) {
					if (Wave7NPC.Of(n).annotated > 0) {
						Dust.NewDustDirect(n.position, n.width, n.height, DustID.Shadowflame, 0, -1f, 100, default, 0.7f).noGravity = true;
					}
				}
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
