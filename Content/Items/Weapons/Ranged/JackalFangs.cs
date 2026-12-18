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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Dropped by Mirage Jackals. Throws three fangs that lodge in enemies. Right-click rips every lodged fang out.</summary>
	public class JackalFangs : W5Gun
	{
		public override void SetDefaults() {
			Gun(14, 20, AmmoID.None, 11f, ItemRarityID.Green, Item.sellPrice(silver: 80), SoundID.Item1, 24, 24);
			Item.useAmmo = AmmoID.None;
			Item.noUseGraphic = true;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.shoot = ModContent.ProjectileType<JackalFang>();
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2) {
				bool any = false;
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == type && p.owner == player.whoAmI && p.ai[0] > 0 && p.ModProjectile is JackalFang f) {
						f.Rip();
						any = true;
					}
				}
				if (any) {
					SoundEngine.PlaySound(SoundID.NPCDeath1, player.Center);
				}
				return false;
			}
			for (int i = -1; i <= 1; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.12f), type, damage, knockback, player.whoAmI);
			}
			return false;
		}
	}

	/// <summary>Jackal Fangs: a fang that lodges in its target. Right-click rips every lodged fang out for bonus damage.</summary>
	public class JackalFang : StickingProjectile
	{
		protected override int StuckTime => 480;

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 120;
		}

		protected override void FlyAI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.12f, 14f);
			base.FlyAI();
		}

		/// <summary>Rip the fang out: a hit for its stored damage plus a little bleed. Owner client only.</summary>
		public void Rip() {
			if (Stuck) {
				NPC npc = Main.npc[StuckTo];
				if (npc.active && npc.CanBeChasedBy()) {
					Player owner = Main.player[Projectile.owner];
					owner.ApplyDamageToNPC(npc, (int)(Projectile.damage * 1.5f), 0f, 0, false, DamageClass.Ranged);
					npc.AddBuff(BuffID.Bleeding, 240);
					for (int i = 0; i < 6; i++) {
						Dust.NewDustPerfect(Projectile.Center, DustID.Blood, (Projectile.Center - npc.Center).SafeNormalize(Vector2.UnitY) * 3f + Main.rand.NextVector2Circular(2f, 2f));
					}
				}
			}
			Projectile.Kill();
		}
	}
}
