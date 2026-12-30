using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Empowerments;
using NotOriginal.Content.Items.SpellCards;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.GlobalNPCs
{
	[Flags]
	public enum EliteAffix : byte
	{
		None = 0,
		Warded = 1,
		Bulwark = 2,
		Hasted = 4,
		Evasive = 8,
		Regenerating = 16,
		Shepherd = 32,
		Brutal = 64,
		Volatile = 128,
	}

	/// <summary>
	/// Elite enemies (opt-in with the Omen of Trials). Only while a player in the world has trials on, a normal enemy has a
	/// chance to spawn with one or two affixes. The affixes are built on <see cref="RoguelikeGlobalNPC"/>'s stats.
	/// Elites have 60% more life, 15% more damage, drop three times the money and sometimes an Empowerment or packet.
	/// </summary>
	public class EliteNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public EliteAffix affixes;
		/// <summary>whoAmI of the elite this ghost guards, or -1.</summary>
		public int ghostOf = -1;
		bool applied;
		int sinceHit;

		static readonly EliteAffix[] All = {
			EliteAffix.Warded, EliteAffix.Bulwark, EliteAffix.Hasted, EliteAffix.Evasive,
			EliteAffix.Regenerating, EliteAffix.Shepherd, EliteAffix.Brutal, EliteAffix.Volatile,
		};

		public static Color ColorOf(EliteAffix a) => a switch {
			EliteAffix.Warded => new Color(130, 200, 255),
			EliteAffix.Bulwark => new Color(170, 170, 185),
			EliteAffix.Hasted => new Color(255, 230, 90),
			EliteAffix.Evasive => new Color(190, 120, 255),
			EliteAffix.Regenerating => new Color(110, 240, 120),
			EliteAffix.Shepherd => new Color(120, 255, 240),
			EliteAffix.Brutal => new Color(255, 80, 70),
			EliteAffix.Volatile => new Color(255, 150, 50),
			_ => Color.White,
		};

		public bool IsElite => affixes != EliteAffix.None;
		bool Has(EliteAffix a) => (affixes & a) != 0;

		static bool CanBeElite(NPC npc) {
			if (npc.boss || npc.townNPC || npc.friendly || npc.CountsAsACritter || npc.lifeMax < 10 || npc.realLife >= 0
				|| npc.SpawnedFromStatue || npc.immortal || npc.dontTakeDamage || npc.dontCountMe
				|| NPCID.Sets.ProjectileNPC[npc.type] || NPCID.Sets.ShouldBeCountedAsBoss[npc.type] || npc.aiStyle == NPCAIStyleID.Worm) {
				return false;
			}
			return npc.ModNPC is not MiniBoss;
		}

		public override void OnSpawn(NPC npc, IEntitySource source) {
			if (Main.netMode == NetmodeID.MultiplayerClient || !TrialsPlayer.AnyoneOn && !Edge.EdgeSystem.Active || source?.Context == "EliteGhost" || !CanBeElite(npc)) {
				return;
			}
			float chance = Main.hardMode ? 0.12f : 0.08f;
			if (Edge.EdgeSystem.Active) chance *= 1.5f; // always on there, and more of them
			if (Main.rand.NextFloat() >= chance) return;

			affixes = All[Main.rand.Next(All.Length)];
			if (Main.hardMode && Main.rand.NextFloat() < 0.3f) {
				affixes |= All[Main.rand.Next(All.Length)];
			}
			npc.lifeMax = (int)(npc.lifeMax * 1.6f);
			npc.life = npc.lifeMax;
			npc.damage = (int)(npc.damage * 1.15f);
			npc.value *= 3f;
			Apply(npc);

			if (Has(EliteAffix.Shepherd)) {
				int n = NPC.NewNPC(npc.GetSource_FromThis("EliteGhost"), (int)npc.Center.X + Main.rand.Next(-40, 41), (int)npc.Bottom.Y, npc.type);
				if (n < Main.maxNPCs) {
					NPC ghost = Main.npc[n];
					ghost.damage /= 2;
					ghost.value = 0f;
					ghost.npcSlots = 0f;
					ghost.GetGlobalNPC<EliteNPC>().ghostOf = npc.whoAmI;
					ghost.GetGlobalNPC<EliteNPC>().Apply(ghost);
					ghost.netUpdate = true;
				}
			}
			npc.netUpdate = true;
		}

		/// <summary>Sets the permanent stats. Runs once, on the server at spawn and on clients when the affixes arrive.</summary>
		void Apply(NPC npc) {
			if (applied) return;
			applied = true;
			RoguelikeGlobalNPC g = npc.GetGlobalNPC<RoguelikeGlobalNPC>();
			if (ghostOf >= 0) {
				g.IsAGhostEnemy = true;
				g.BelongToWho = ghostOf;
				g.Deny_YouFromLoot = true;
				return;
			}
			if (Has(EliteAffix.Hasted)) g.static_velocityMultiplier = 1.4f;
			if (Has(EliteAffix.Regenerating)) g.Static_PositiveLifeRegen = Math.Max(1, npc.lifeMax / 50);
			if (Has(EliteAffix.Brutal)) g.Static_DamageIncrease += 0.35f;
			if (Has(EliteAffix.Warded)) g.ResistHitCount = 6;
		}

		public override bool PreAI(NPC npc) {
			if (!IsElite) return true;
			RoguelikeGlobalNPC g = npc.GetGlobalNPC<RoguelikeGlobalNPC>();
			if (Has(EliteAffix.Bulwark)) {
				g.MaxDamageTaken = Math.Min(g.MaxDamageTaken, 0.1f);
				g.Endurance += 0.1f;
			}
			if (Has(EliteAffix.Warded)) {
				sinceHit++;
				if (sinceHit > 600 && g.ResistHitCount <= 1) {
					g.ResistHitCount = 4;
					Burst(npc, DustID.IceTorch, 14);
				}
			}
			return true;
		}

		void WasHit(NPC npc) {
			sinceHit = 0;
			if (!Has(EliteAffix.Evasive) || Main.netMode == NetmodeID.MultiplayerClient || npc.life <= 0) return;
			RoguelikeGlobalNPC g = npc.GetGlobalNPC<RoguelikeGlobalNPC>();
			if (g.InvincibilityFrame > 0 || Main.rand.NextFloat() >= 0.25f) return;
			for (int tries = 0; tries < 10; tries++) {
				Vector2 to = npc.position + Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(80f, 160f);
				if (Collision.SolidCollision(to, npc.width, npc.height)) continue;
				Burst(npc, DustID.PurpleTorch, 12);
				npc.position = to;
				Burst(npc, DustID.PurpleTorch, 12);
				g.InvincibilityFrame = 24;
				npc.netUpdate = true;
				break;
			}
		}

		public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) => WasHit(npc);

		public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) => WasHit(npc);

		public override void OnKill(NPC npc) {
			if (!IsElite || Main.netMode == NetmodeID.MultiplayerClient) return;
			if (Has(EliteAffix.Volatile)) {
				float off = Main.rand.NextFloat(MathHelper.TwoPi);
				for (int i = 0; i < 8; i++) {
					int p = Projectile.NewProjectile(npc.GetSource_Death(), npc.Center, (off + MathHelper.TwoPi * i / 8).ToRotationVector2() * 6f,
						ModContent.ProjectileType<HOrb>(), Math.Max(1, npc.damage / (3 * W6Enemy.WorldDamage)), 0f, Main.myPlayer, HColor.Blood);
					Main.projectile[p].tileCollide = true;
				}
			}
			if (Main.rand.NextBool(8)) {
				Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, ModContent.ItemType<SpellCardPacket>());
			}
			if (Main.rand.NextBool(30)) {
				List<int> tier1 = new List<int>();
				foreach (Empowerment e in ModContent.GetContent<Empowerment>()) {
					if (e.Cost == 1) tier1.Add(e.Type);
				}
				if (tier1.Count > 0) Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, Main.rand.Next(tier1));
			}
		}

		public override void ModifyTypeName(NPC npc, ref string typeName) {
			if (ghostOf >= 0) {
				typeName = Language.GetTextValue("Mods.NotOriginal.Elite.Ghost", typeName);
				return;
			}
			if (!IsElite) return;
			string prefix = "";
			foreach (EliteAffix a in All) {
				if (Has(a)) prefix += Language.GetTextValue("Mods.NotOriginal.Elite." + a) + " ";
			}
			typeName = prefix + typeName;
		}

		public override void DrawEffects(NPC npc, ref Color drawColor) {
			if (!IsElite) return;
			EliteAffix first = EliteAffix.None;
			foreach (EliteAffix a in All) {
				if (Has(a)) {
					first = a;
					break;
				}
			}
			Color c = ColorOf(first);
			drawColor = Color.Lerp(drawColor, c, 0.3f);
			if (Main.rand.NextBool(10)) {
				Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.TintableDustLighted, 0f, -1f, 100, c, 0.9f);
				d.noGravity = true;
			}
			Lighting.AddLight(npc.Center, c.ToVector3() * 0.25f);
		}

		static void Burst(NPC npc, int dust, int count) {
			for (int i = 0; i < count; i++) {
				Dust d = Dust.NewDustPerfect(npc.Center, dust, Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.2f);
				d.noGravity = true;
			}
		}

		public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) {
			binaryWriter.Write((byte)affixes);
			binaryWriter.Write((short)ghostOf);
		}

		public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) {
			affixes = (EliteAffix)binaryReader.ReadByte();
			ghostOf = binaryReader.ReadInt16();
			if (IsElite || ghostOf >= 0) Apply(npc);
		}
	}
}
