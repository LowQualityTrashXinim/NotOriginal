using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Swings place points of light; every third swing joins them into a burning triangle.</summary>
	public class Genesis : W5Sword
	{
		public override void SetDefaults() {
			Sword(340, 18, 6f, ItemRarityID.Purple, Item.sellPrice(gold: 30), 64);
			Item.shoot = ModContent.ProjectileType<GenesisPoint>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 point = Main.MouseWorld;
			Vector2 off = point - player.Center;
			if (off.Length() > 600f) {
				point = player.Center + off.SafeNormalize(Vector2.UnitX) * 600f;
			}
			Projectile.NewProjectile(source, point, Vector2.Zero, type, damage / 3, 0f, player.whoAmI);
			Vector2[] tri = player.GetModPlayer<Wave5Player>().AddGenesisPoint(point);
			if (tri != null) {
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == type && p.owner == player.whoAmI) {
						p.Kill();
					}
				}
				for (int i = 0; i < 3; i++) {
					W5.Beam(source, tri[i], tri[(i + 1) % 3], damage * 2, player.whoAmI, W5Style.Light, DamageClass.Melee, 30);
				}
				SoundEngine.PlaySound(SoundID.Item122, (tri[0] + tri[1] + tri[2]) / 3f);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(16).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Genesis: a point of light left at the cursor. Fades after 6 s; deals light damage on contact.</summary>
	public class GenesisPoint : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 360;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override void AI() {
			Projectile.rotation += 0.05f;
			Projectile.scale = 1f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 6f) * 0.12f;
			Lighting.AddLight(Projectile.Center, 1f, 0.95f, 0.8f);
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 120);
	}

	/// <summary>Genesis's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class GenesisSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Genesis>();

		protected override Color BackColor => new Color(140, 140, 160);
		protected override Color MiddleColor => new Color(230, 230, 245);
		protected override Color FrontColor => new Color(255, 255, 255);
		protected override float ScaleAdder => 1.2f;
		protected override float ScaleMulti => 1f;
		protected override int MaxHits => -1;
	}
}
