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

namespace NotOriginal.Common.GlobalNPCs
{
	/// <summary>
	/// Every boss in the mod has a home. Leave it mid-fight and the boss enrages: its projectiles and contact hits deal 50% more,
	/// and it glows red until you return. Arenas are registered in <see cref="ArenaRegistry"/>.
	/// </summary>
	public class BossArena : GlobalNPC
	{
		public static readonly Dictionary<int, Func<Player, bool>> Arenas = new Dictionary<int, Func<Player, bool>>();

		public override bool InstancePerEntity => true;

		public bool enraged;

		public override void PostAI(NPC npc) {
			if (!npc.boss || !Arenas.TryGetValue(npc.type, out Func<Player, bool> inArena) || npc.target < 0 || npc.target >= Main.maxPlayers) {
				return;
			}
			Player player = Main.player[npc.target];
			if (!player.active || player.dead) {
				return;
			}
			// A dimension is made for its boss.
			bool now = !inArena(player) && !Dimensions.Dimension.AnyActive;
			if (now && !enraged && Main.netMode != NetmodeID.Server && player.whoAmI == Main.myPlayer) {
				Main.NewText(Language.GetTextValue("Mods.NotOriginal.Misc.Enraged", npc.GivenOrTypeName), 255, 90, 70);
			}
			enraged = now;
		}

		public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
			if (enraged) {
				modifiers.SourceDamage *= 1.5f;
			}
		}

		public override void DrawEffects(NPC npc, ref Color drawColor) {
			if (enraged) {
				drawColor = Color.Lerp(drawColor, new Color(255, 70, 50), 0.35f + 0.15f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 8f));
				if (Main.rand.NextBool(4)) {
					Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.LifeDrain, 0, -2f, 100, default, 1.1f).noGravity = true;
				}
			}
		}
	}
}
