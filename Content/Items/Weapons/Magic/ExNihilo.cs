using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class ExNihilo : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(300, 40, 45, ModContent.ProjectileType<NihilVoid>(), 1f, ItemRarityID.Purple, Item.sellPrice(gold: 30), SoundID.Item119);

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 spot = Main.MouseWorld;
			player.LimitPointToPlayerReachableArea(ref spot);
			Projectile.NewProjectile(source, spot, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(16).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>
	/// Ex Nihilo void. Swallows enemy projectiles that come within range (removed on the server, counted on the owner's client),
	/// then explodes, harder for each one it ate.
	/// </summary>
	public class NihilVoid : ModProjectile
	{
		public const float EatRadius = 170f;
		private readonly HashSet<int> eaten = new HashSet<int>();

		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 150;
		}

		public override void AI() {
			Projectile.rotation += 0.08f;
			Projectile.scale = 1f + Math.Min(eaten.Count, 8) * 0.08f;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (!p.hostile || p.friendly || p.damage <= 0 || Vector2.Distance(p.Center, Projectile.Center) > EatRadius) {
					continue;
				}
				if (eaten.Add(p.identity)) {
					for (int i = 0; i < 6; i++) {
						Dust.NewDustPerfect(p.Center, DustID.PurpleTorch, (Projectile.Center - p.Center) * 0.05f, 100, default, 1.1f).noGravity = true;
					}
				}
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					p.Kill();
				}
			}
			if (Main.rand.NextBool(2)) {
				Vector2 off = Main.rand.NextVector2CircularEdge(EatRadius, EatRadius);
				Dust.NewDustPerfect(Projectile.Center + off, DustID.Shadowflame, -off * 0.04f, 100, default, 0.9f).noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer) {
				float mult = 1f + Math.Min(eaten.Count, 8) * 0.5f;
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 140f + eaten.Count * 10f, (int)(Projectile.damage * mult), 6f, Projectile.owner, W5Style.Void, DamageClass.Magic);
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
