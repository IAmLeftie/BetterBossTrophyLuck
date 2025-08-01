using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace BetterTrophyChance.NPCs
{
    public class MartianSaucer : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            if (entity.type == NPCID.MartianSaucer || entity.type == NPCID.MartianSaucerCore)
            {
                return true;
            }
            else return false;
        }

        public override void OnKill(NPC npc)
        {
            //If in Expert mode or higher, don't increment on the destruction of the first phase
            if ((npc.type == NPCID.MartianSaucer && Main.expertMode)) return;
            //Increment kills counter
            DownedBossSystem.MartianSaucerKills += 1;

            //If it matches 3 kills exactly, drop a guaranteed trophy
            if (DownedBossSystem.MartianSaucerKills == ModContent.GetInstance<Config>().KillsBeforeGuaranteedDrop)
            {
                Item.NewItem(npc.GetSource_Death(), npc.position, ItemID.MartianSaucerTrophy);
            }
        }
    }
}