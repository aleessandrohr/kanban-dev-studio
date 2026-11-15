using System;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.UI
{
    // Modo com equipe (ADR-0062): a equipe se escala sozinha; clicar numa pessoa abre o menu de ações dela.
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
    }
}
