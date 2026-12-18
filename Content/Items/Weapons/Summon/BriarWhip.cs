using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class BriarWhip : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<BriarWhipProjectile>(), 10, 1.5f, 4f, 30);
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 40);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(12).AddIngredient(ItemID.Vine).AddTile(TileID.WorkBenches).Register();
		}
	}

	/// <summary>Briar Whip tag: minions deal +3 damage to the enemy.</summary>
	public class BriarTag : ModBuff
	{
		public const int TagDamage = 3;

		public override void SetStaticDefaults() {
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	public class BriarWhipProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<BriarTag>();
		protected override Color LineColor => new Color(90, 140, 60);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 14;
			Projectile.WhipSettings.RangeMultiplier = 0.85f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			base.OnHitNPC(target, hit, damageDone);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			// The briar sheds two splinters at the nearest other enemies.
			for (int i = 0; i < 2; i++) {
				NPC next = W5.ClosestExcept(target.Center, 400f, target.whoAmI);
				Vector2 dir = next != null ? (next.Center - target.Center).SafeNormalize(Vector2.UnitY) : Main.rand.NextVector2CircularEdge(1f, 1f);
				Projectile s = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, dir.RotatedByRandom(0.3f) * 9f, ModContent.ProjectileType<Splinter>(),
					System.Math.Max(1, damageDone / 3), 0f, Projectile.owner);
				s.DamageType = DamageClass.Summon;
			}
		}
	}
}
