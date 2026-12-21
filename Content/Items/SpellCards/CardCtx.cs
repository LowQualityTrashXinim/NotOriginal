using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.SpellCards
{
	/// <summary>
	/// What a card effect can do. Distances are in tiles, times in seconds, damage multipliers apply to the card's
	/// scaled damage (<see cref="Dmg"/>). Runs only for the card's user.
	/// </summary>
	public sealed class CardCtx
	{
		public readonly Player P;
		public readonly CardDef Card;
		public readonly Vector2 Cursor;
		public readonly Vector2 Dir;
		public readonly IEntitySource Src;
		public readonly int Dmg;
		public CardPlayer C => P.GetModPlayer<CardPlayer>();

		/// <summary>True for attacks made by spell card accessories rather than a card.</summary>
		public readonly bool Gear;
		SpellGearPlayer G => P.GetModPlayer<SpellGearPlayer>();

		public CardCtx(Player p, CardDef card, bool gear = false) {
			P = p;
			Card = card;
			Gear = gear;
			Cursor = Main.MouseWorld;
			Dir = (Cursor - p.Center).SafeNormalize(Vector2.UnitX * p.direction);
			Src = p.GetSource_ItemUse(p.HeldItem, "SpellCard");
			Dmg = SpellCardLoader.Scaled(card.BaseDamage);
			if (!gear) {
				Dmg = (int)(Dmg * (p.GetModPlayer<CardPlayer>().amplify ? 2 : 1) * p.GetModPlayer<SpellGearPlayer>().castMult);
			}
		}

		/// <summary>Radius multiplier from the Expanding Lens (cards only).</summary>
		float A => Gear ? 1f : G.Area;

		/// <summary>The cursor, pulled in to at most this many tiles from the player.</summary>
		public Vector2 Within(float tiles) {
			Vector2 off = Cursor - P.Center;
			float max = tiles * 16f;
			return off.Length() > max ? P.Center + off.SafeNormalize(Vector2.Zero) * max : Cursor;
		}

		public int D(float mult) => Math.Max(1, (int)(Dmg * mult));

		// ------------------------------------------------------------------ attacks

		/// <summary>Shoots bolts toward the cursor: count in a fan of spread radians.</summary>
		public System.Collections.Generic.List<Projectile> Bolt(W5Style style, float speed, int behaviour = 0, float burstTiles = 0f, int pierce = 1, int count = 1, float spread = 0f, float mult = 1f, Vector2? from = null, Vector2? toward = null) {
			var list = new System.Collections.Generic.List<Projectile>();
			Vector2 start = from ?? P.Center;
			Vector2 aim = ((toward ?? Cursor) - start).SafeNormalize(Dir);
			for (int i = 0; i < count; i++) {
				float a = count == 1 ? 0f : -spread / 2f + spread * i / (count - 1);
				Projectile p = Projectile.NewProjectileDirect(Src, start, aim.RotatedBy(a) * speed, ModContent.ProjectileType<CardBolt>(), D(mult), 3f, P.whoAmI, (int)style, behaviour, burstTiles * 16f * A);
				p.penetrate = pierce;
				if (pierce != 1) {
					p.usesLocalNPCImmunity = true;
					p.localNPCHitCooldown = -1;
				}
				list.Add(p);
			}
			return list;
		}

		/// <summary>Spawns one of the card projectile types with ai values; damage is the card's damage times mult.</summary>
		public Projectile Spawn<T>(Vector2 at, Vector2 velocity, float mult, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f, float seconds = 0f) where T : ModProjectile {
			Projectile p = Projectile.NewProjectileDirect(Src, at, velocity, ModContent.ProjectileType<T>(), mult <= 0f ? 0 : D(mult), 2f, P.whoAmI, ai0, ai1, ai2);
			if (seconds > 0f) {
				p.timeLeft = (int)(seconds * 60f);
			}
			return p;
		}

		public void Later(float seconds, System.Action act) => C.Delay((int)(seconds * 60f), act);

		public Common.Systems.CardNPC Status(NPC n) => n.GetGlobalNPC<Common.Systems.CardNPC>();

		/// <summary>Every enemy that can be targeted within range of a point.</summary>
		public System.Collections.Generic.List<NPC> Enemies(float rangeTiles, Vector2? at = null) {
			Vector2 c = at ?? P.Center;
			var list = new System.Collections.Generic.List<NPC>();
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.CanBeChasedBy() && n.Distance(c) < rangeTiles * 16f) {
					list.Add(n);
				}
			}
			return list;
		}

		/// <summary>Deals the card's damage (times mult) straight to one enemy, as the player.</summary>
		public void Hit(NPC n, float mult = 1f, float knockback = 0f) => SpellGearPlayer.DirectHit(P, n, D(mult), knockback, Gear);

		/// <summary>Bolts that fall from above onto the area around a point.</summary>
		public void Rain(W5Style style, int count, float spreadTiles, float burstTiles = 0f, float mult = 1f, Vector2? at = null) {
			Vector2 c = at ?? Cursor;
			for (int i = 0; i < count; i++) {
				Vector2 target = c + new Vector2(Main.rand.NextFloat(-spreadTiles, spreadTiles) * 16f, 0f);
				Vector2 from = target + new Vector2(Main.rand.NextFloat(-60f, 60f), -560f - i * 30f);
				Projectile p = Projectile.NewProjectileDirect(Src, from, (target - from).SafeNormalize(Vector2.UnitY) * 16f, ModContent.ProjectileType<CardBolt>(), D(mult), 2f, P.whoAmI, (int)style, 0, burstTiles * 16f * A);
				p.tileCollide = false;
				p.timeLeft = (int)(Vector2.Distance(from, target) / 16f) + 1; // dies (and bursts) where it lands
			}
		}

		/// <summary>A ring of bolts flying outward from a point.</summary>
		public void Ring(W5Style style, int count, float speed, int behaviour = 0, float mult = 1f, Vector2? at = null) {
			for (int i = 0; i < count; i++) {
				Vector2 v = (MathHelper.TwoPi * i / count).ToRotationVector2() * speed;
				Projectile.NewProjectileDirect(Src, at ?? P.Center, v, ModContent.ProjectileType<CardBolt>(), D(mult), 2f, P.whoAmI, (int)style, behaviour, 0f);
			}
		}

		public void Burst(Vector2 at, float tiles, W5Style style, float mult = 1f, float knockback = 4f) {
			W5.Burst(Src, at, tiles * 16f * A, D(mult), knockback, P.whoAmI, style, DamageClass.Generic);
			if (!Gear && G.On(Content.Items.SpellCards.Gear.Gear.SmolderingLens)) {
				Projectile f = Projectile.NewProjectileDirect(Src, at, Vector2.Zero, ModContent.ProjectileType<CardField>(), 0, 0f, P.whoAmI, (int)CardField.Kind.Damage, tiles * 16f * A, Math.Max(1, D(mult) / 6));
				f.timeLeft = 180;
			}
		}

		public void Beam(Vector2 from, Vector2 to, W5Style style, float mult = 1f) =>
			W5.Beam(Src, from, to, D(mult), P.whoAmI, style, DamageClass.Generic, 18);

		/// <summary>A beam toward the cursor, cut short at the first solid tile (max length in tiles).</summary>
		public void Ray(W5Style style, float maxTiles, float mult = 1f) {
			Vector2 end = P.Center + Dir * maxTiles * 16f;
			for (float d = 16f; d < maxTiles * 16f; d += 8f) {
				Vector2 at = P.Center + Dir * d;
				if (Collision.SolidCollision(at - new Vector2(4f), 8, 8)) {
					end = at;
					break;
				}
			}
			Beam(P.Center, end, style, mult);
		}

		/// <summary>Lightning that jumps between enemies, each jump at <paramref name="falloff"/> of the last.</summary>
		public void Chain(W5Style style, int jumps, float rangeTiles, float falloff = 0.85f, Vector2? start = null) {
			Vector2 from = start ?? P.Center;
			int last = -1;
			float mult = 1f;
			bool[] hit = new bool[Main.maxNPCs];
			for (int j = 0; j < jumps; j++) {
				NPC next = null;
				float best = rangeTiles * 16f;
				foreach (NPC n in Main.ActiveNPCs) {
					if (!n.CanBeChasedBy() || hit[n.whoAmI]) {
						continue;
					}
					float d = n.Distance(from);
					if (d < best) {
						best = d;
						next = n;
					}
				}
				if (next == null) {
					break;
				}
				hit[next.whoAmI] = true;
				Beam(from, next.Center, style, mult);
				from = next.Center;
				last = next.whoAmI;
				mult *= falloff;
			}
		}

		public void Field(CardField.Kind kind, Vector2 at, float tiles, float seconds, int power) {
			Projectile p = Projectile.NewProjectileDirect(Src, at, Vector2.Zero, ModContent.ProjectileType<CardField>(), 0, 0f, P.whoAmI, (int)kind, tiles * 16f * A, power);
			p.timeLeft = (int)(seconds * 60f);
		}

		public void Orbit(W5Style style, int count, float seconds, float tiles, float mult = 1f) {
			for (int i = 0; i < count; i++) {
				Projectile p = Projectile.NewProjectileDirect(Src, P.Center, Vector2.Zero, ModContent.ProjectileType<CardOrbiter>(), D(mult), 2f, P.whoAmI, (int)style, MathHelper.TwoPi * i / count, tiles * 16f);
				p.timeLeft = (int)(seconds * 60f);
			}
		}

		/// <summary>Adds a debuff to every enemy within range of a point (the player by default).</summary>
		public void Debuff(int buff, float seconds, float rangeTiles, Vector2? at = null) {
			Vector2 c = at ?? P.Center;
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.CanBeChasedBy() && n.Distance(c) < rangeTiles * 16f) {
					n.AddBuff(buff, (int)(seconds * 60f));
				}
			}
		}

		/// <summary>Pushes non-boss enemies within range away from a point.</summary>
		public void Push(float rangeTiles, float strength, Vector2? at = null) {
			Vector2 c = at ?? P.Center;
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.CanBeChasedBy() && !n.boss && n.knockBackResist > 0f && n.Distance(c) < rangeTiles * 16f) {
					n.velocity = (n.Center - c).SafeNormalize(Vector2.UnitY) * strength;
					n.netUpdate = true;
				}
			}
		}

		public NPC Nearest(float rangeTiles, Vector2? at = null) => W5.ClosestExcept(at ?? P.Center, rangeTiles * 16f, -1);

		// ------------------------------------------------------------------ self

		public void Fx(CardFx fx, float seconds, int power = 0) => C.Give(fx, (int)(seconds * 60f * (Gear ? 1f : G.FxDuration)), power);

		public void Buff(int buff, float seconds) => P.AddBuff(buff, (int)(seconds * 60f));

		public void HealPct(float fraction) => G.CardHeal(Math.Max(1, (int)(P.statLifeMax2 * fraction)));

		public void ManaPct(float fraction) {
			int amount = (int)(P.statManaMax2 * fraction);
			P.statMana = Math.Min(P.statManaMax2, P.statMana + amount);
			P.ManaEffect(amount);
		}

		public void Cleanse() {
			for (int i = 0; i < Player.MaxBuffs; i++) {
				int t = P.buffType[i];
				if (t > 0 && Main.debuff[t] && !BuffID.Sets.NurseCannotRemoveDebuff[t]) {
					P.DelBuff(i);
					i--;
				}
			}
		}

		/// <summary>Teleports the player to a point if there is room; tries a few spots nearer the player. Returns success.</summary>
		public bool Teleport(Vector2 center) {
			for (int k = 0; k < 8; k++) {
				Vector2 c = Vector2.Lerp(center, P.Center, k / 8f);
				Vector2 topLeft = c - new Vector2(P.width / 2f, P.height / 2f);
				Point tile = c.ToTileCoordinates();
				if (!WorldGen.InWorld(tile.X, tile.Y, 10) || Collision.SolidCollision(topLeft, P.width, P.height)) {
					continue;
				}
				if (Main.tile[tile.X, tile.Y].WallType == WallID.LihzahrdBrickUnsafe && !NPC.downedPlantBoss) {
					continue;
				}
				P.Teleport(topLeft, TeleportationStyleID.RodOfDiscord);
				NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, P.whoAmI, topLeft.X, topLeft.Y, TeleportationStyleID.RodOfDiscord);
				return true;
			}
			return false;
		}

		/// <summary>Points within a radius, for effects that hit tiles or reveal the map.</summary>
		public void Tiles(Vector2 center, int radius, Action<int, int> each) {
			Point c = center.ToTileCoordinates();
			for (int x = c.X - radius; x <= c.X + radius; x++) {
				for (int y = c.Y - radius; y <= c.Y + radius; y++) {
					if (WorldGen.InWorld(x, y, 2) && (x - c.X) * (x - c.X) + (y - c.Y) * (y - c.Y) <= radius * radius) {
						each(x, y);
					}
				}
			}
		}

		public void Sound(SoundStyle s) => SoundEngine.PlaySound(s, P.Center);
	}
}
