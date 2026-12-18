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
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Greatsword. Hits add bark (+2 defense, 4 s, max 5). At 5, the next swing sheds them as six shards.</summary>
	public class Barkbiter : W5Sword
	{
		public override void SetDefaults() => Sword(38, 32, 7f, ItemRarityID.Orange, Item.sellPrice(gold: 2), 54);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			w.bark = Math.Min(5, w.bark + 1);
			w.barkTime = 240;
		}

		public override bool? UseItem(Player player) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			if (player.ItemAnimationJustStarted && w.bark >= 5) {
				w.bark = 0;
				w.barkTime = 0;
				SoundEngine.PlaySound(SoundID.Item50, player.Center);
				if (player.whoAmI == Main.myPlayer) {
					Vector2 dir = (Main.MouseWorld - player.Center).SafeNormalize(Vector2.UnitX * player.direction);
					for (int i = 0; i < 6; i++) {
						Vector2 v = dir.RotatedBy(MathHelper.Lerp(-0.45f, 0.45f, i / 5f)) * Main.rand.NextFloat(10f, 13f);
						Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, v, ModContent.ProjectileType<BarkShard>(), player.GetWeaponDamage(Item) * 3 / 4, 3f, player.whoAmI);
					}
				}
			}
			return null;
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (player.GetModPlayer<Wave7Player>().bark >= 5 && Main.rand.NextBool(2)) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.WoodFurniture, 0, 0, 0, default, 1.1f);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(14).AddTile(TileID.Anvils).Register();
		}
	}

	public class BarkShard : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Splinter";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 50;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.15f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.WoodFurniture);
			}
		}
	}

	/// <summary>Barkbiter's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class BarkbiterSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Barkbiter>();

		protected override Color BackColor => new Color(70, 50, 20);
		protected override Color MiddleColor => new Color(120, 190, 70);
		protected override Color FrontColor => new Color(210, 250, 160);
		protected override float ScaleAdder => 0.9f;
		protected override float ScaleMulti => 0.45f;
		protected override int MaxHits => 3;
	}
}
