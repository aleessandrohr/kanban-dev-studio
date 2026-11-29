using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>O que as ferramentas da empresa renderam no projeto (ADR-0056), para o resultado mostrar.</summary>
    public class ToolReport
    {
        /// <summary>Bugs que a entrega teria gerado sem as ferramentas de qualidade.</summary>
        public int BugsPrevented;
        /// <summary>Ajustes que o cliente teria pedido sem Definição de Pronto e homologação.</summary>
        public int ReviewsPrevented;
        /// <summary>Etapas que teriam atrasado sem o pipeline de CI/CD.</summary>
        public int DelaysPrevented;
        /// <summary>Pontos de trabalho a mais por causa das ferramentas (testes automatizados, por exemplo).</summary>
        public int ExtraPoints;
        /// <summary>Pontos de trabalho a menos (o tempo gasto revisando Pull Requests, por exemplo).</summary>
        public int LostPoints;
        /// <summary>Bugs que chegaram diagnosticados pelo monitoramento.</summary>
        public int DiagnosedBugs;

        public bool IsEmpty => BugsPrevented + ReviewsPrevented + DelaysPrevented + ExtraPoints + LostPoints + DiagnosedBugs == 0;
    }

    // Ferramentas da empresa no quadro (ADR-0056): o mesmo sorteio decide com e sem a ferramenta, então o jogo
    // sabe quando ela evitou um problema, sem mudar a sequência de sorteios do golden master.
    public partial class GameState
    {
        static readonly ToolEffects NoTools = new ToolEffects();

        public ToolReport ToolStats { get; } = new ToolReport();

        /// <summary>Uma ferramenta acabou de evitar um problema; a UI mostra a frase junto do próximo retorno.</summary>
        public event Action<string> ToolHelped;

        /// <summary>Cartões por coluna no fim de cada dia, para o diagrama de fluxo cumulativo (CFD).</summary>
        public List<int[]> Flow { get; } = new List<int[]>();

        ToolEffects ActiveTools => Def.team?.tools ?? NoTools;

        /// <summary>
        /// O sorteio <paramref name="roll"/> cai abaixo de <paramref name="chance"/>? Se cairia sem a ferramenta
        /// (percentual <paramref name="percent"/>) mas não com ela, conta como evitado.
        /// </summary>
        static bool Hit(double roll, double chance, int percent, ref int prevented)
        {
            // Sem ferramenta, a chance original exata: multiplicar e dividir por 100 mudaria o último bit e um sorteio.
            if (roll < (percent == 100 ? chance : chance * percent / 100.0)) return true;
            if (percent < 100 && roll < chance) prevented++;
            return false;
        }

        void ToolLog(string cardId, string message)
        {
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Reward, CardId = cardId, Title = "ferramenta", Message = message });
            ToolHelped?.Invoke(message);
        }

        // Reutiliza o sorteio original e testa se o problema voltaria ao retirar cada melhoria.
        string PreventingTools(double roll, double chance, Func<ToolEffects, int> percent)
        {
            var decisive = new List<string>();
            foreach (var upgrade in Def.team.activeUpgrades)
            {
                if (percent(upgrade.Effects) >= 100) continue;
                int without = 100;
                foreach (var other in Def.team.activeUpgrades)
                    if (other != upgrade) without = without * percent(other.Effects) / 100;
                if (roll < chance * without / 100.0) decisive.Add(upgrade.Name);
            }
            return decisive.Count == 0 ? GameText.Get("quadro.tool_help.active") : string.Join(" + ", decisive);
        }

        /// <summary>Soma ao relatório os pontos que as ferramentas mudaram no trabalho de hoje.</summary>
        void CountToolPoints(int output, Column col)
        {
            int percent = Team.ToolPercent(col);
            if (percent == 100 || output == 0) return;

            int without = output * 100 / percent;
            if (output > without) ToolStats.ExtraPoints += output - without;
            else ToolStats.LostPoints += without - output;
        }

        void RecordFlow()
        {
            var counts = new int[Board.Columns.Count];
            for (int i = 0; i < counts.Length; i++) counts[i] = Board.Columns[i].Count;
            Flow.Add(counts);
        }
    }
}
