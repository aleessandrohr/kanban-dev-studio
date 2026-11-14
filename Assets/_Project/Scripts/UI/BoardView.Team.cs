using System;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.UI
{
    // Realocação no modo com equipe: clicar numa pessoa e depois num cartão (ADR-0031).
    public partial class BoardView
    {
        string selectedDeveloper;

        /// <summary>Mensagem para a barra de baixo: etiqueta, cor, título e texto.</summary>
        public event Action<string, Color, string, string> Feedback;

        public bool HasSelectedDeveloper => selectedDeveloper != null;

        void SelectDeveloper(Developer dev)
        {
            if (!State.CanAct) return;

            selectedDeveloper = selectedDeveloper == dev.Id ? null : dev.Id;
            if (selectedDeveloper != null)
                Feedback?.Invoke("EQUIPE", Theme.Safety, dev.Name + " · ESCOLHA O CARTÃO", "Clique no cartão em trabalho para onde " + dev.Name + " vai. Para cancelar, clique de novo na pessoa.");
            SyncCards(animate: false);
        }

        /// <summary>Clique num cartão com alguém selecionado: tenta realocar e explica o resultado.</summary>
        public void AssignSelectedTo(CardView view)
        {
            var dev = State.Team.Find(selectedDeveloper);
            selectedDeveloper = null;
            var result = State.Assign(dev.Id, view.Card.Id);

            if (result == AssignResult.Assigned) ExplainAssignment(dev, view.Card);
            else Feedback?.Invoke("EQUIPE", Theme.Error, "NÃO DEU PARA REALOCAR", AssignMessage(result, dev, view.Card));
            SyncCards(animate: true);
        }

        void ExplainAssignment(Developer dev, Card card)
        {
            var col = State.Board.Columns[card.ColumnIndex];
            bool offSkill = !State.Team.IsHome(dev, col);
            string text = dev.Name + " foi para \"" + card.Title + "\".";
            if (offSkill) text += " Fora da especialidade a pessoa rende 60%. Mesmo assim, destravar o gargalo costuma entregar mais do que abrir outro cartão.";
            if (dev.SwitchedContext) text += " Como trocou no meio da etapa, amanhã rende metade (troca de contexto).";
            Feedback?.Invoke("EQUIPE", offSkill ? Theme.Partial : Theme.Ok, "REALOCAÇÃO", text);
        }

        static string AssignMessage(AssignResult r, Developer dev, Card card)
        {
            switch (r)
            {
                case AssignResult.AlreadyThere: return dev.Name + " já está em \"" + card.Title + "\".";
                case AssignResult.CardFull: return "\"" + card.Title + "\" já tem duas pessoas, o máximo por cartão.";
                case AssignResult.CardNotInWork: return "Só dá para trabalhar em cartões de Desenvolvimento ou Testes. Puxe o cartão para uma dessas colunas primeiro.";
                case AssignResult.StageDone: return "\"" + card.Title + "\" já terminou esta etapa. Puxe o cartão para a próxima coluna.";
                default: return "Não foi possível realocar agora.";
            }
        }
    }
}
