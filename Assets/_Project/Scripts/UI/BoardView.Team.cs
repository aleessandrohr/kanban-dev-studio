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
                Feedback?.Invoke(GameText.Get("quadro.board_view_team.escala"), Theme.Steel, col.Title.ToUpperInvariant() + (GameText.Get("quadro.board_view_team.escala_2") + " ") + (on ? GameText.Get("quadro.board_view_team.automatica") : GameText.Get("quadro.board_view_team.manual")),
                    on ? GameText.Get("quadro.board_view_team.ao_encerrar_o_dia_o")
                       : GameText.Get("quadro.board_view_team.voce_escolhe_quem_pega_cada"));
                return;
            }
            audioService.Play(Sfx.Error);
            Feedback?.Invoke(GameText.Get("quadro.board_view_team.escala"), Theme.Partial, GameText.Get("quadro.board_view_team.escala_automatica_bloqueada"),
                (GameText.Get("quadro.board_view_team.a_escala_automatica_de") + " ") + RoleName(role) + (" " + GameText.Get("quadro.board_view_team.e_uma_melhoria_da_empresa")));
        }

        static string RoleName(StaffRole r) => r == StaffRole.Dev ? "Dev" : r == StaffRole.Qa ? GameText.Get("quadro.board_view_team.qa") : GameText.Get("quadro.board_view_team.code_review");
    }
}
