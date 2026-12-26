using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace NotOriginal.Common.Elements
{
	/// <summary>
	/// The bonuses of an artifact set. Two runs every tick with 2 or more pieces on, everything else only with 4. Timers and stacks
	/// are kept per set by <see cref="ArtifactPlayer"/> (a.Time, a.Stacks, a.Rest).
	/// </summary>
	public abstract class ArtifactSet : ILoadable
	{
		public string Name => GetType().Name;
		/// <summary>When bosses start dropping it: 0 from the start, 1 evil boss, 2 Hardmode, 3 Plantera, 4 Lunatic Cultist.</summary>
		public abstract int Stage { get; }

		public virtual void Two(ArtifactPlayer a, ElementPlayer e, Player p) { }
		public virtual void Four(ArtifactPlayer a, ElementPlayer e, Player p) { }

		public virtual void ModifyHit(ArtifactPlayer a, NPC n, ElementShot s, ref NPC.HitModifiers m) { }
		public virtual void OnHit(ArtifactPlayer a, NPC n, ElementShot s, bool killed) { }
		public virtual void OnReaction(ArtifactPlayer a, Reaction r, Element with, NPC n) { }
		public virtual void OnSkill(ArtifactPlayer a) { }
		public virtual void OnBurst(ArtifactPlayer a) { }
		public virtual void OnShard(ArtifactPlayer a, Element e) { }

		public void Load(Mod mod) { }
		public void Unload() { }
	}
}
