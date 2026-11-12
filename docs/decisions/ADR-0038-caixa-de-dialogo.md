# ADR-0038: Caixa de diálogo estilo RPG

- **Status:** Aceito
- **Data:** 2026-11-12
- **Origem:** usuário (ideia 4: diálogo mais parecido com RPG e melhor visualização do evento)
- **Relacionado a:** [ADR-0028](ADR-0028-modos-tutorial-campanha-e-avulso.md), [personagens](../design/personagens.md), Fase 9

## Decisão
- Componente único `DialogueBox` na UI: retrato (32x32 px, técnica do `Crew.cs`), nome de quem fala, texto que aparece letra a letra e opções.
- Usado pelo **mentor** (Tutorial), pelos **eventos de decisão** (quem traz o problema: cliente, colega, gestor) e pela **daily**.
- Dados: `DialogueLine { speaker, text }`; `EventDef` ganha `speaker`. Os textos ficam fora do código ([ADR-0029](ADR-0029-idioma-e-validacao.md)).
- Acessibilidade: clique ou tecla mostra o texto inteiro na hora; nada depende de tempo para ler.
- A explicação da escolha (acerto, parcial, erro + conceito) continua aparecendo, agora como fala.

## Conceito de Kanban
Nenhum novo; melhora a clareza dos eventos e do tutorial (GameES Q3 e Q6).

## Consequências
- **Testes:** PlayMode de fumaça (abre, avança, escolhe); conteúdo de evento sem `speaker` usa um padrão.
- **Ações:** retratos novos entram na character bible e em [LICENSES.md](../LICENSES.md) se não forem gerados em código.
