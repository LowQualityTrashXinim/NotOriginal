using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class Aria : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(150, 12, 16, ModContent.ProjectileType<AriaNote>(), 13f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item26);
			Item.width = 30;
			Item.height = 34;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 14).AddIngredient(ItemID.FragmentNebula, 12).AddIngredient<PrismShard>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Aria note: adds a verse to the enemy; the fourth verse detonates.</summary>
	public class AriaNote : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/SonicNote";
		public const int VersesToDetonate = 4;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.rotation = (float)System.Math.Sin(Projectile.timeLeft * 0.3f) * 0.3f;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.4f, 0.6f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			var verses = target.GetGlobalNPC<Wave4NPC>();
			verses.ariaVerses++;
			CombatText.NewText(target.getRect(), new Color(255, 190, 240), new string('♪', verses.ariaVerses), false, true);
			if (verses.ariaVerses >= VersesToDetonate) {
				verses.ariaVerses = 0;
				SoundEngine.PlaySound(SoundID.Item62 with { Pitch = 0.4f }, target.Center);
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<ReverbShockwave>(),
					Projectile.damage * 3, 4f, Projectile.owner);
				p.DamageType = DamageClass.Magic;
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 190, 240);
	}
}
