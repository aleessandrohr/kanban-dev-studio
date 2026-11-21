namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Economia da campanha em reais de verdade (ADR-0079). Os salários seguem as faixas de mercado de 2025 para dev
    /// no Brasil, e um mês tem <see cref="WorkDaysPerMonth"/> dias úteis: o dia de projeto paga um vinte e um avos do
    /// salário. Os valores fixos da campanha (caixa, crédito, empréstimos, investidores, metas e preços) subiram na
    /// mesma proporção da folha inicial, <see cref="ScalePercent"/>; o valor das propostas sai da folha e acompanha
    /// sozinho. Os custos dentro do projeto (eventos, retrabalho) continuam os da fase, porque o texto do evento
    /// cita o valor.
    /// </summary>
    public static class Economy
    {
        public const int WorkDaysPerMonth = 21;

        public static int WeeklySalary(Seniority level, Skill area, int percent = 100)
        {
            int salary = area == Skill.Testing
                ? level == Seniority.Junior ? 1200 : level == Seniority.Pleno ? 2075 : level == Seniority.Senior ? 3600 : 5225
                : level == Seniority.Junior ? 1275 : level == Seniority.Pleno ? 2125 : level == Seniority.Senior ? 3650 : 5150;
            return salary * percent / 100;
        }

        public static int WeeklySalary(DeveloperDef person, int percent)
            => WeeklySalary(person.seniority, person.skill, percent) * person.PayPercent / 100;

        /// <summary>Quanto os valores fixos da campanha subiram na beta.48, em %: a folha inicial foi de R$ 240 para R$ 600 por dia.</summary>
        public const int ScalePercent = 250;

        /// <summary>Versão da economia gravada na empresa; saves anteriores são convertidos ao abrir.</summary>
        public const int Version = 1;

        /// <summary>Salário mensal no Normal, por nível. Júnior perto da média de mercado, sênior entre a média e a mediana.</summary>
        public static int MonthlySalary(Seniority s)
        {
            switch (s)
            {
                case Seniority.Junior: return 4200;
                case Seniority.Pleno: return 7980;
                case Seniority.Senior: return 13650;
                default: return 17850;
            }
        }

        /// <summary>Salário do dia de projeto no Normal: o mensal dividido pelos dias úteis.</summary>
        public static int DailySalary(Seniority s) => MonthlySalary(s) / WorkDaysPerMonth;

        /// <summary>O mês de um salário por dia.</summary>
        public static int Monthly(int perDay) => perDay * WorkDaysPerMonth;

        /// <summary>Valor antigo da campanha na escala nova, arredondado a R$ 50.</summary>
        public static int Scale(int value) => (int)((value * (long)ScalePercent / 100 + 25) / 50 * 50);
    }
}
