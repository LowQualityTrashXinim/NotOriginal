using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class MandrakeStaff : SentryStaff
	{
		public override void SetDefaults() {
			Item.width = 34;
			Item.height = 34;
			Item.damage = 70;
			Item.DamageType = DamageClass.Summon;
			Item.sentry = true;
			Item.mana = 15;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.knockBack = 4f;
			Item.value = Item.sellPrice(gold: 7);
			Item.rare = ItemRarityID.Lime;
			Item.UseSound = SoundID.Item83;
			Item.shoot = ModContent.ProjectileType<MandrakeSentry>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 10).AddIngredient<ArchiveFragment>(6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Tolling Charm: non-boss enemies move at half speed for a moment.</summary>
	public class Dazed : NPCDebuff { }

	/// <summary>Mandrake sentry: every 2 seconds, if enemies are near, it screams a shockwave that dazes non-bosses.</summary>
	public class MandrakeSentry : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 34;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
			Projectile.netImportant = true;
			Projectile.penetrate = -1;
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			fallThrough = false;
			return true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) => false;

		public override bool? CanDamage() => false;

		public override void AI() {
			Projectile.velocity.X = 0f;
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.4f, 10f);
			Projectile.ai[0]++;
			if (Projectile.ai[0] >= 120 && TargetingHelper.ClosestTarget(Projectile.Center, 280f) != null) {
				Projectile.ai[0] = 0;
				SoundEngine.PlaySound(SoundID.NPCHit30 with { Pitch = 0.6f }, Projectile.Center);
				if (Projectile.owner == Main.myPlayer) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
						ModContent.ProjectileType<ReverbShockwave>(), Projectile.damage, 3f, Projectile.owner);
					p.DamageType = DamageClass.Summon;
					foreach (NPC npc in Main.ActiveNPCs) {
						if (!npc.friendly && !npc.boss && Vector2.Distance(npc.Center, Projectile.Center) < 280f) {
							npc.AddBuff(ModContent.BuffType<Dazed>(), 90);
						}
					}
				}
			}
		}
	}
}
