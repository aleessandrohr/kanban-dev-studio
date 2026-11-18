# ADR-0070: Bloqueio claro durante o projeto

- **Status:** Aceito; implementado em 18/11/2026 (beta.39)
- **Data:** 2026-11-18
- **Origem:** usuário ([ajustes, parte 4](../plans/ajustes-parte-4.md), parte Y). Não estava claro que, com o projeto ativo, não dá para melhorar a empresa.
- **Relacionado a:** ADR-0053 (a stack não muda durante o contrato), ADR-0051 (RH entre projetos)

## Contexto
Desde a beta.22, melhorias, contratações, promoções, empréstimos e investidores só mudam entre projetos. Os botões apenas ficavam apagados, e a explicação aparecia num rodapé pequeno.

## Decisão
- Cada painel que trava alguma coisa mostra, ao lado do título, a faixa amarela "CONTRATO EM ANDAMENTO", com o que fica travado e o que continua liberado:
  - Melhorias: melhorias e plano de IA;
  - Perfil: promover, demitir e mudar a equipe;
  - Vaga: abrir vaga e contratar (entrevistar continua liberado);
  - Finanças: empréstimos e investidores (caixa, dívidas e fluxo de caixa dá para consultar).
- Os botões travados dizem "SÓ ENTRE PROJETOS" em vez de só ficarem apagados.
- O bloco de Melhorias na parede diz "travado no projeto". O aviso do escritório com contrato ativo lista o que fica travado até o fim do projeto.

## Consequências
- Nenhuma regra mudou: só a explicação. Golden master igual.
