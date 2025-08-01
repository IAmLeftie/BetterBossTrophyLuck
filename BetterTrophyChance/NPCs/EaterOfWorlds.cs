using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace BetterTrophyChance.NPCs
{
    public class EaterOfWorlds : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            if (entity.type == NPCID.EaterofWorldsHead || entity.type == NPCID.EaterofWorldsBody || entity.type == NPCID.EaterofWorldsTail)
            {
                return true;
            }
            else return false;
        }

        public override void OnKill(NPC npc)
        {
            if (!NPC.AnyNPCs(NPCID.EaterofWorldsHead) || !NPC.AnyNPCs(NPCID.EaterofWorldsBody) || !NPC.AnyNPCs(NPCID.EaterofWorldsTail)) {
                //Increment kills counter
                DownedBossSystem.EaterOfWorldsKills += 1;

                //If it matches 3 kills exactly, drop a guaranteed trophy
                if (DownedBossSystem.EaterOfWorldsKills == ModContent.GetInstance<Config>().KillsBeforeGuaranteedDrop)
                {
                    Item.NewItem(npc.GetSource_Death(), npc.position, ItemID.EaterofWorldsTrophy);
                }
            }
        }
    }
}