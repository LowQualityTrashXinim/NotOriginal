using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Common.GlobalProjectiles
{
	/// <summary>
	/// Applies the worn <see cref="Glyph"/> to weapon shots and keeps the per-shot state the glyph modifiers need
	/// (the modifiers themselves are shared <see cref="ProjectileAIModify"/> instances, so state lives here).
	/// </summary>
	public class InscribedShot : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		/// <summary>Item type of the glyph on this shot (0 = none).</summary>
		public int glyph;
		/// <summary>Made by a glyph (split, echo): never splits or echoes again.</summary>
		public bool child;
		public int timer;
		public int bounces;
		public bool done;
		public bool returning;
		public float speed;
		public Vector2 origin;
		public Vector2 direction;
		public int cooldown;

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (source is EntitySource_ItemUse use && use.Entity is Player player && player.whoAmI == projectile.owner) {
				Glyph g = player.GetModPlayer<GlyphPlayer>().glyph;
				if (g != null && GlyphPlayer.Eligible(use.Item) && CanInscribe(projectile, player)) {
					Inscribe(projectile, g);
				}
			}
			else if (source is EntitySource_Parent parent && parent.Context == "subProj" && parent.Entity is Projectile from
				&& from.TryGetGlobalProjectile(out InscribedShot other) && other.glyph > 0 && ItemLoader.GetItem(other.glyph) is Glyph g2) {
				// Extra shots from a splitter carry the same glyph.
				Inscribe(projectile, g2);
			}
		}

		void Inscribe(Projectile projectile, Glyph g) {
			glyph = g.Type;
			origin = projectile.Center;
			speed = projectile.velocity.Length();
			direction = projectile.velocity.SafeNormalize(Vector2.UnitX);
			g.Inscribe(projectile);
		}

		/// <summary>Shots a glyph can safely steer: moving, friendly, not held, not a minion.</summary>
		static bool CanInscribe(Projectile p, Player player) {
			if (!p.friendly || p.hostile || p.minion || p.sentry || p.npcProj || p.velocity.LengthSquared() < 4f) return false;
			if (Main.projPet[p.type] || ProjectileID.Sets.IsAWhip[p.type] || ProjectileID.Sets.SingleGrappleHook[p.type]) return false;
			switch (p.aiStyle) {
				case ProjAIStyleID.Vilethorn:
				case ProjAIStyleID.Spear:
				case ProjAIStyleID.HeldProjectile:
				case ProjAIStyleID.Yoyo:
				case ProjAIStyleID.Hook:
				case ProjAIStyleID.Flail:
				case ProjAIStyleID.ShortSword:
				case ProjAIStyleID.MechanicalPiranha:
				case ProjAIStyleID.Rainbow:
				case ProjAIStyleID.HorizontalRay:
				case ProjAIStyleID.Boomerang:
					return false;
			}
			return true;
		}

		public override void PostAI(Projectile projectile) {
			if (glyph > 0) {
				timer++;
				if (cooldown > 0) cooldown--;
			}
		}

		public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity) {
			if (glyph != ModContent.ItemType<Content.Items.Accessories.Glyphs.RicochetGlyph>() || bounces >= 3) {
				return true;
			}
			bounces++;
			if (projectile.velocity.X != oldVelocity.X) projectile.velocity.X = -oldVelocity.X;
			if (projectile.velocity.Y != oldVelocity.Y) projectile.velocity.Y = -oldVelocity.Y;
			Terraria.Audio.SoundEngine.PlaySound(SoundID.Item10 with { Volume = 0.4f, Pitch = 0.3f }, projectile.Center);
			return false;
		}
	}
}
