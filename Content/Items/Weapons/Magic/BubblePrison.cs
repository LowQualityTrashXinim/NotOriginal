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
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class BubblePrison : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(66, 12, 28, ModContent.ProjectileType<PrisonBubble>(), 6f, ItemRarityID.Yellow, Item.sellPrice(gold: 3), SoundID.Item85);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TempestFin>(6).AddIngredient<SirenScale>(12).AddIngredient(ItemID.BottledWater, 3).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Bubble Prison: non-boss enemies float helplessly upward.</summary>
	public class Bubbled : NPCDebuff { }

	/// <summary>Bubble Prison shot. Traps non-boss enemies (the Bubbled debuff) and pops when it ends.</summary>
	public class PrisonBubble : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.alpha = 60;
		}

		public override void AI() {
			Projectile.velocity *= 0.985f;
			Projectile.velocity.Y -= 0.02f;
			Projectile.scale = 0.9f + (float)Math.Sin(Projectile.timeLeft * 0.2f) * 0.05f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			bool trappable = !target.boss && target.knockBackResist > 0f && !NPCID.Sets.ShouldBeCountedAsBoss[target.type];
			// A second bubble on a trapped enemy pops it at once, three times as hard.
			int bubbled = target.FindBuffIndex(ModContent.BuffType<Bubbled>());
			if (bubbled >= 0) {
				target.GetGlobalNPC<Wave5NPC>().bubblePopDamage = 0;
				target.DelBuff(bubbled);
				W5.Burst(Projectile.GetSource_FromThis(), target.Center, 110f, Projectile.damage * 3, 4f, Projectile.owner, W5Style.Water, DamageClass.Magic);
				SoundEngine.PlaySound(SoundID.Item96, target.Center);
				return;
			}
			if (trappable) {
				target.AddBuff(ModContent.BuffType<Bubbled>(), 120);
				target.GetGlobalNPC<Wave5NPC>().bubblePopDamage = Projectile.damage;
			}
			else {
				W5.Burst(Projectile.GetSource_FromThis(), target.Center, 70f, Projectile.damage, 2f, Projectile.owner, W5Style.Water, DamageClass.Magic);
			}
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item54 with { Volume = 0.5f }, Projectile.Center);
			for (int i = 0; i < 8; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.BubbleBurst_Blue).noGravity = true;
			}
		}
	}
}
