using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.Core
{
    /// <summary>
    /// Configuração de uma fase: colunas, limites de WIP, cartões, eventos, dias, orçamento e metas de estrelas.
    /// Uma fase nova é um asset novo (Create → Kanban Factory → Phase Config).
    /// </summary>
    [CreateAssetMenu(fileName = "PhaseConfig", menuName = "Kanban Factory/Phase Config")]
    public class PhaseConfig : ScriptableObject
    {
        public PhaseDefinition definition = new PhaseDefinition();

        /// <summary>Cópia profunda: a partida pode alterar o estado sem tocar no asset.</summary>
        public PhaseDefinition CreateDefinition() =>
            JsonUtility.FromJson<PhaseDefinition>(JsonUtility.ToJson(definition));
    }
}
