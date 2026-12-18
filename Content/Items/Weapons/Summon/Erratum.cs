using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class Erratum : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<ErratumProjectile>(), 70, 3f, 4.5f, 30);
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 6);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Erratum tag: minions deal +12 damage to the enemy.</summary>
	public class ErratumTag : ModBuff
	{
		public const int TagDamage = 12;

		public override void SetStaticDefaults() {
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	public class ErratumProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<ErratumTag>();
		protected override Color LineColor => new Color(80, 50, 110);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 20;
			Projectile.WhipSettings.RangeMultiplier = 1.25f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			// The correction echoes: the struck enemy is hit again a moment later.
			if (Projectile.owner == Main.myPlayer) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<EchoStrike>(),
					(int)(hit.SourceDamage * 0.5f), 0f, Projectile.owner, target.whoAmI);
			}
			base.OnHitNPC(target, hit, damageDone);
		}
	}
}
