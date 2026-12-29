using System;
using UnityEngine;

public enum NpcArchetype { Friendly, Haggler, Impatient, Shy, RegularCustomer }

[Serializable]
public class NpcMemory
{
    public int visits;
    public int deals;
    public int trust = 50;
}

public class NpcProfile : MonoBehaviour
{
    public string npcId = "npc_001";
    public string displayName = "Алексей";
    public NpcArchetype archetype = NpcArchetype.Friendly;
    [TextArea] public string biography = "Живёт неподалёку и часто пользуется техникой.";
    public AudioClip voiceClip;
    public NpcMemory memory = new NpcMemory();

    public string TalkLocally()
    {
        memory.visits++;
        switch (archetype)
        {
            case NpcArchetype.Haggler: return "Давай договоримся по цене. Может, уступишь?";
            case NpcArchetype.Impatient: return "Мне бы побыстрее, времени совсем нет.";
            case NpcArchetype.Shy: return "Привет... Не помешаю? Хотел немного поговорить.";
            case NpcArchetype.RegularCustomer:
                return memory.visits > 1 ? "Снова у тебя. Уже привык сюда заходить." : "Говорят, здесь хорошо ремонтируют.";
            default: return memory.visits > 1 ? "Рад снова тебя видеть!" : "Привет! У тебя тут уютно.";
        }
    }
}