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

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Dropped by Glowcap Shamblers. Hits plant glowing spores; the fourth spore in one enemy bursts them all.</summary>
	public class ShamblersClub : W5Sword
	{
		public override void SetDefaults() => Sword(21, 30, 6f, ItemRarityID.Green, Item.sellPrice(silver: 80), 40);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI != Main.myPlayer) {
				return;
			}
			int spore = ModContent.ProjectileType<StickySpore>();
			if (StickingProjectile.CountIn(target, spore, player.whoAmI) >= 3) {
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == spore && p.owner == player.whoAmI && (int)p.ai[0] - 1 == target.whoAmI && p.ModProjectile is StickySpore s) {
						s.Pop();
					}
				}
				SoundEngine.PlaySound(SoundID.NPCDeath1 with { Pitch = 0.6f }, target.Center);
				return;
			}
			Vector2 spot = target.Center + Main.rand.NextVector2Circular(target.width * 0.4f, target.height * 0.4f);
			Projectile.NewProjectile(player.GetSource_ItemUse(Item), spot, Vector2.Zero, spore, damageDone / 2 + 1, 0f, player.whoAmI, target.whoAmI + 1);
		}
	}

	/// <summary>Shambler's Club: a glowing spore planted in an enemy. Enough spores in one enemy burst together.</summary>
	public class StickySpore : StickingProjectile
	{
		protected override int StuckTime => 300;

		public override void OnSpawn(IEntitySource source) {
			if (Stuck) {
				offset = Projectile.Center - Main.npc[StuckTo].Center;
			}
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
		}

		protected override void StuckAI(NPC npc) {
			Projectile.rotation += 0.05f;
			Lighting.AddLight(Projectile.Center, 0.1f, 0.25f, 0.6f);
			if (Main.rand.NextBool(12)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.GlowingMushroom, new Vector2(0, -0.6f), 100, default, 0.8f).noGravity = true;
			}
		}

		/// <summary>Pops this spore: a small burst at its position. Owner client only.</summary>
		public void Pop() {
			if (Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 56f, Projectile.damage, 2f, Projectile.owner, W5Style.Spore, DamageClass.Melee);
			}
			Projectile.Kill();
		}
	}
}
