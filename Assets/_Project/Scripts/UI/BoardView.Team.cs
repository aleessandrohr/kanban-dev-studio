using System;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.UI
{
    // Modo com equipe (ADR-0062, ADR-0068): clicar numa pessoa abre o perfil dela, onde se escolhe o cartão na escala
    // manual; o botão da coluna troca a escala entre manual e automática.
    public partial class BoardView
    {
        /// <summary>Mensagem para a barra de baixo: etiqueta, cor, título e texto.</summary>
        public event Action<string, Color, string, string> Feedback;

        /// <summary>Clicaram numa pessoa da equipe: a tela abre o menu dela.</summary>
        public event Action<Developer> DeveloperClicked;

        void OnDeveloperClicked(Developer dev)
        {
            if (State.CanAct) DeveloperClicked?.Invoke(dev);
        }

        /// <summary>Botão "ESCALA" da coluna: troca entre manual e automática; sem a melhoria, explica onde ela fica.</summary>
        void OnStaffToggle(Column col)
        {
            if (!State.CanAct || !State.HasTeam) return;

            var role = TeamState.RoleOf(col);
            bool on = !State.Team.IsAuto(role);
            if (State.SetAutoStaffing(col.Index, on))
            {
                audioService.Play(Sfx.Click);
                Feedback?.Invoke("ESCALA", Theme.Steel, col.Title.ToUpperInvariant() + ": ESCALA " + (on ? "AUTOMÁTICA" : "MANUAL"),
                    on ? "Ao encerrar o dia, o jogo põe cada pessoa livre no cartão que mais precisa, como antes."
                       : "Você escolhe quem pega cada cartão: clique na pessoa e escolha o cartão. Cartão sem ninguém não anda.");
                return;
            }
            audioService.Play(Sfx.Error);
            Feedback?.Invoke("ESCALA", Theme.Partial, "ESCALA AUTOMÁTICA BLOQUEADA",
                "A escala automática de " + RoleName(role) + " é uma melhoria da empresa: Melhorias → Fluxo e métricas → Automação da escala.");
        }

        static string RoleName(StaffRole r) => r == StaffRole.Dev ? "Dev" : r == StaffRole.Qa ? "QA" : "Code Review";
    }
}
