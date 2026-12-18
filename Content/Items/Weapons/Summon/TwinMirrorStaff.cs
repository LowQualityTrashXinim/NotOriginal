using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	/// <summary>Summons a pair of mirror halves that share one minion slot.</summary>
	public class TwinMirrorStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(180, ModContent.BuffType<TwinMirrorBuff>(), ModContent.ProjectileType<MirrorHalf>(), ItemRarityID.Purple, Item.sellPrice(gold: 25));

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			player.AddBuff(Item.buffType, 2);
			for (int i = 0; i < 2; i++) {
				Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI, i).originalDamage = Item.damage;
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirrorEssence>(14).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class TwinMirrorBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<MirrorHalf>();
	}

	/// <summary>Twin Mirror half. ai[0] = side (0 or 1). Two halves share one minion slot and strike from opposite sides at once.</summary>
	public class MirrorHalf : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<TwinMirrorBuff>();

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 20;
			Projectile.height = 30;
			Projectile.minionSlots = 0.5f;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			float side = Projectile.ai[0] == 0f ? 1f : -1f;
			Vector2 idle = owner.Center + new Vector2(side * (30f + Projectile.minionPos * 6f), -40f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 650f);
			// Every half's timing comes from the game clock, so a pair always moves together.
			float phase = Main.GameUpdateCount % 60;
			if (target == null) {
				MoveTowards(idle, 10f, 12f);
			}
			else if (phase < 40) {
				MoveTowards(target.Center + new Vector2(side * 140f, 0f), 14f, 8f); // line up on opposite sides
			}
			else {
				MoveTowards(target.Center - new Vector2(side * 140f, 0f), 26f, 3f); // cross through together
			}
			Projectile.rotation = Projectile.velocity.X * 0.03f;
			Projectile.spriteDirection = (int)side;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.45f, 0.6f);
		}
	}
}
